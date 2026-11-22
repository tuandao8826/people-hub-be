namespace Application.Common.Definitions.AclPermissions;

public record class AclPermission(string Resource, string Action, List<AclUserType> AllowedUserTypes, params string[] ImpliedPermissions)
{
    public string Code => Resource + Action;

    public string Name => $"{Resource} {Action}";
}

public static class AclPermissions
{
    private static readonly Lazy<IReadOnlyDictionary<string, AclPermission>> Catalog = new(() =>
        GetAll().ToDictionary(permission => permission.Code, StringComparer.OrdinalIgnoreCase));

    public static AclPermission[] GetAll() =>
    [
        .. Users,
        .. Roles,
        .. StaffMembers,
        .. FlightSchedules,
        .. TrainingRecords,
        .. Subjects,
        .. Dashboard
    ];

    public static bool IsDefined(string code) => Catalog.Value.ContainsKey(code);

    /// <summary>Expands all direct and transitive permissions implied by the assigned permissions.</summary>
    public static IReadOnlySet<string> Expand(IEnumerable<string> grantedCodes)
    {
        var effective = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var pending = new Stack<string>(grantedCodes);
        while (pending.TryPop(out var code))
        {
            if (!Catalog.Value.TryGetValue(code, out var permission) || !effective.Add(permission.Code)) continue;
            foreach (var impliedCode in permission.ImpliedPermissions)
                pending.Push(impliedCode);
        }
        return effective;
    }

    private static List<AclUserType> Allowed(params AclUserType[] userTypes) => [.. userTypes];

    private static readonly AclPermission[] Users =
    [
        new(AclResource.User, AclAction.Create, Allowed(AclUserType.Admin),
            AclResource.User + AclAction.Search,
            AclResource.User + AclAction.Detail),
        new(AclResource.User, AclAction.Update, Allowed(AclUserType.Admin),
            AclResource.User + AclAction.Search,
            AclResource.User + AclAction.Detail),
        new(AclResource.User, AclAction.Delete, Allowed(AclUserType.Admin),
            AclResource.User + AclAction.Search),
        new(AclResource.User, AclAction.Detail, Allowed(AclUserType.Admin),
            AclResource.User + AclAction.Search),
        new(AclResource.User, AclAction.Search, Allowed(AclUserType.Admin))
    ];

    private static readonly AclPermission[] Roles =
    [
        new(AclResource.Role, AclAction.Create, Allowed(AclUserType.Admin),
            AclResource.Role + AclAction.Search,
            AclResource.Role + AclAction.Detail),
        new(AclResource.Role, AclAction.Update, Allowed(AclUserType.Admin),
            AclResource.Role + AclAction.Search,
            AclResource.Role + AclAction.Detail),
        new(AclResource.Role, AclAction.Delete, Allowed(AclUserType.Admin),
            AclResource.Role + AclAction.Search),
        new(AclResource.Role, AclAction.Detail, Allowed(AclUserType.Admin),
            AclResource.Role + AclAction.Search),
        new(AclResource.Role, AclAction.Search, Allowed(AclUserType.Admin))
    ];

    private static readonly AclPermission[] StaffMembers =
    [
        new(AclResource.Staff, AclAction.Create, Allowed(AclUserType.Admin),
            AclResource.Staff + AclAction.Search,
            AclResource.Staff + AclAction.Detail),
        new(AclResource.Staff, AclAction.Update, Allowed(AclUserType.Admin),
            AclResource.Staff + AclAction.Search,
            AclResource.Staff + AclAction.Detail),
        new(AclResource.Staff, AclAction.Delete, Allowed(AclUserType.Admin),
            AclResource.Staff + AclAction.Search),
        new(AclResource.Staff, AclAction.Detail, Allowed(AclUserType.Admin),
            AclResource.Staff + AclAction.Search),
        new(AclResource.Staff, AclAction.Search, Allowed(AclUserType.Admin))
    ];

    private static readonly AclPermission[] FlightSchedules =
    [
        new(AclResource.FlightSchedule, AclAction.Create, Allowed(AclUserType.Admin),
            AclResource.FlightSchedule + AclAction.Search,
            AclResource.FlightSchedule + AclAction.Detail),
        new(AclResource.FlightSchedule, AclAction.Update, Allowed(AclUserType.Admin),
            AclResource.FlightSchedule + AclAction.Search,
            AclResource.FlightSchedule + AclAction.Detail),
        new(AclResource.FlightSchedule, AclAction.Delete, Allowed(AclUserType.Admin),
            AclResource.FlightSchedule + AclAction.Search),
        new(AclResource.FlightSchedule, AclAction.Detail, Allowed(AclUserType.Admin),
            AclResource.FlightSchedule + AclAction.Search),
        new(AclResource.FlightSchedule, AclAction.Search, Allowed(AclUserType.Admin))
    ];

    private static readonly AclPermission[] TrainingRecords =
    [
        new(AclResource.TrainingRecord, AclAction.Import, Allowed(AclUserType.Admin),
            AclResource.TrainingRecord + AclAction.Search),
        new(AclResource.TrainingRecord, AclAction.Update, Allowed(AclUserType.Admin),
            AclResource.TrainingRecord + AclAction.Search),
        new(AclResource.TrainingRecord, AclAction.Search, Allowed(AclUserType.Admin))
    ];

    private static readonly AclPermission[] Subjects =
    [
        new(AclResource.Subject, AclAction.Create, Allowed(AclUserType.Admin),
            AclResource.Subject + AclAction.Search,
            AclResource.Subject + AclAction.Detail),
        new(AclResource.Subject, AclAction.Update, Allowed(AclUserType.Admin),
            AclResource.Subject + AclAction.Search,
            AclResource.Subject + AclAction.Detail),
        new(AclResource.Subject, AclAction.Delete, Allowed(AclUserType.Admin),
            AclResource.Subject + AclAction.Search),
        new(AclResource.Subject, AclAction.Detail, Allowed(AclUserType.Admin),
            AclResource.Subject + AclAction.Search),
        new(AclResource.Subject, AclAction.Search, Allowed(AclUserType.Admin))
    ];

    private static readonly AclPermission[] Dashboard =
    [
        new(AclResource.Dashboard, AclAction.Search, Allowed(AclUserType.Admin))
    ];
}
