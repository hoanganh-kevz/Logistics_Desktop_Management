namespace LogisticsDesktop.DTO.Models;

public sealed record AuthenticationResult(
    AuthenticationStatus Status,
    UserAccount? User = null)
{
    public bool Succeeded => Status == AuthenticationStatus.Succeeded;
}

public enum AuthenticationStatus
{
    Succeeded,
    InvalidCredentials,
    AccountInactive,
    AccountLocked
}
