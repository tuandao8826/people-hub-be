using Application.Common.Definitions.AclPermissions;
using Application.Common.Definitions.Constants;
using Application.Common.Extensions;
using Application.Common.Helpers;
using Application.Common.Interfaces.Persistence;
using Application.Common.Seeders;
using Application.Modules.Roles.Entities;
using Application.Modules.Users.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Application.Modules.Users.Seeders;

public class AdminUserSeeding(IUnitOfWork unitOfWork, IMapper mapper) : IDataSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
	{
		ConsoleHelper.WriteLine("[Seeding][User]", "Start seeding ...");

		try
		{
			await unitOfWork.BeginTransactionAsync(cancellationToken);

			await SeedPermission(cancellationToken);
			await SeedDefaultUser(cancellationToken);

			await unitOfWork.CommitTransactionAsync(cancellationToken);
		}
		catch (Exception ex)
		{
			ConsoleHelper.WriteLine("[Seeding][User]", $"Seeding failed: {ex}");
			await unitOfWork.RollbackTransactionAsync(cancellationToken);
			throw;
		}

		ConsoleHelper.WriteLine("[Seeding][User]", "Seeding success.");
	}

	private async Task SeedPermission(CancellationToken cancellationToken = default)
	{
		ConsoleHelper.WriteLine("[Seeding][User]", "Seeding permission ...");
		Guid roleId = Guid.Parse(RoleEntityConstants.Id);

		// Seeding permissions
		Permission[] permissions = mapper.Map<Permission[]>(AclPermissions.GetAll());
		Permission[] dbPermissions = await unitOfWork.Repository<Permission>().Find().AsNoTracking().ToArrayAsync(cancellationToken);

		Permission[] newPermissions = [.. permissions.ExceptBy(dbPermissions.Select(x => x.Code), x => x.Code)];
		Permission[] deletePermissions = [.. dbPermissions.ExceptBy(permissions.Select(x => x.Code), x => x.Code)];
		var rolePermissions = unitOfWork.Repository<RolePermission>();

		if (newPermissions.Length > 0)
			await unitOfWork.Repository<Permission>().AddRangeAsync(newPermissions, cancellationToken);

		var removedCodes = deletePermissions.Select(permission => permission.Code!).ToArray();
		if (removedCodes.Length > 0)
		{
			var oldGrants = await rolePermissions.Find(grant => removedCodes.Contains(grant.PermissionCode))
				.AsNoTracking()
				.Select(grant => new { grant.RoleId, grant.PermissionCode })
				.ToArrayAsync(cancellationToken);
			var oldTrainingCreateRoles = oldGrants
				.Where(grant => grant.PermissionCode.Equals(AclResource.TrainingRecord + AclAction.Create,
					StringComparison.OrdinalIgnoreCase))
				.Select(grant => grant.RoleId)
				.Distinct()
				.ToArray();
			Guid[] importRoles = oldTrainingCreateRoles.Length == 0
				? []
				: await rolePermissions.Find(grant => oldTrainingCreateRoles.Contains(grant.RoleId)
						&& grant.PermissionCode == AclResource.TrainingRecord + AclAction.Update)
					.AsNoTracking()
					.Select(grant => grant.RoleId)
					.ToArrayAsync(cancellationToken);
			var replacements = oldGrants
				.SelectMany(grant => ReplacementCodes(grant.PermissionCode)
					.Select(code => new RolePermission(grant.RoleId, code)))
				.Concat(importRoles.Select(id => new RolePermission(id,
					AclResource.TrainingRecord + AclAction.Import)))
				.ToArray();
			if (replacements.Length > 0)
			{
				var roleIds = replacements.Select(grant => grant.RoleId).Distinct().ToArray();
				var replacementCodes = replacements.Select(grant => grant.PermissionCode).Distinct().ToArray();
				var assigned = await rolePermissions.Find(grant => roleIds.Contains(grant.RoleId)
						&& replacementCodes.Contains(grant.PermissionCode))
					.AsNoTracking()
					.Select(grant => new { grant.RoleId, grant.PermissionCode })
					.ToArrayAsync(cancellationToken);
				var existing = assigned.Select(grant => $"{grant.RoleId}:{grant.PermissionCode}")
					.ToHashSet(StringComparer.OrdinalIgnoreCase);
				var missing = replacements.Where(grant => existing.Add($"{grant.RoleId}:{grant.PermissionCode}"))
					.ToArray();
				if (missing.Length > 0)
					await rolePermissions.AddRangeAsync(missing, cancellationToken);
			}

			await unitOfWork.Repository<Permission>().DeleteRangeAsync(deletePermissions, cancellationToken);
		}

		// Seeding default role
		Role? role = await unitOfWork.Repository<Role>().GetByIdAsync(roleId, cancellationToken);

		if (role is null)
		{
			role = new()
			{
				Id = roleId,
				Code = RoleEntityConstants.Code,
				Name = RoleEntityConstants.Name,
				Description = RoleEntityConstants.Description,
			};

			await unitOfWork.Repository<Role>().AddAsync(role, cancellationToken);
		}

		var assignedAdminCodes = await rolePermissions.Find(grant => grant.RoleId == roleId)
			.AsNoTracking()
			.Select(grant => grant.PermissionCode)
			.ToArrayAsync(cancellationToken);
		var missingAdminPermissions = permissions
			.ExceptBy(assignedAdminCodes, permission => permission.Code)
			.Select(permission => new RolePermission(roleId, permission.Code!))
			.ToArray();
		if (missingAdminPermissions.Length > 0)
			await rolePermissions.AddRangeAsync(missingAdminPermissions, cancellationToken);
	}

	private static string[] ReplacementCodes(string oldCode)
	{
		if (oldCode.Equals(AclResource.TrainingRecord + AclAction.Create, StringComparison.OrdinalIgnoreCase)
			|| oldCode.Equals(AclResource.TrainingRecord + AclAction.Delete, StringComparison.OrdinalIgnoreCase)
			|| oldCode.Equals(AclResource.TrainingRecord + AclAction.Detail, StringComparison.OrdinalIgnoreCase))
			return [AclResource.TrainingRecord + AclAction.Search];
		if (oldCode.Equals(AclResource.TrainingRecord + "Export", StringComparison.OrdinalIgnoreCase))
			return [AclResource.TrainingRecord + AclAction.Search];
		if (oldCode.Equals(AclResource.FlightSchedule + "Import", StringComparison.OrdinalIgnoreCase))
			return [AclResource.FlightSchedule + AclAction.Create, AclResource.FlightSchedule + AclAction.Update];
		if (!oldCode.EndsWith("View", StringComparison.OrdinalIgnoreCase)) return [];

		var resource = oldCode[..^"View".Length];
		var replacement = resource + (resource.Equals(AclResource.Dashboard, StringComparison.OrdinalIgnoreCase)
			|| resource.Equals(AclResource.TrainingRecord, StringComparison.OrdinalIgnoreCase)
			? AclAction.Search : AclAction.Detail);
		return AclPermissions.IsDefined(replacement) ? [replacement] : [];
	}

	private async Task SeedDefaultUser(CancellationToken cancellationToken = default)
	{
		ConsoleHelper.WriteLine("[Seeding][User]", "Seeding default user ...");

		Guid userId = Guid.Parse(AdminEntityConstants.Id);
		Guid roleId = Guid.Parse(RoleEntityConstants.Id);

		User? user = await unitOfWork.Repository<User>().GetByIdAsync(userId, cancellationToken);
		
		if (user is null)
		{
			user = new User
			{
				Id = Guid.Parse(AdminEntityConstants.Id),
				Username = AdminEntityConstants.Username,
				Password = PasswordExtension.Hash(AdminEntityConstants.Password),
				Name = AdminEntityConstants.Name,
				RoleId = roleId,
			};

			await unitOfWork.Repository<User>().AddAsync(user, cancellationToken);
		}
	}
}
