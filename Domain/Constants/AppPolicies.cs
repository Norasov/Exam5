namespace Domain.Constants;

public static class AppPolicies
{
    // Доступ только тем, у кого claim Department = Registry
    public const string RegistryDepartment = "RegistryDepartment";
}
