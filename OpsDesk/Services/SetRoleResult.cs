namespace OpsDesk.Services
{
    public enum SetRoleResult
    {
        Success,
        UserNotFound,
        InvalidRole,
        CannotChangeOwnRole,
        CannotRemoveLastAdmin
    }
}
