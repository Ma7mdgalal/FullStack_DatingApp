namespace Domain.Exceptions
{
    // Core/Domain/Exceptions/UnauthorizedException.cs
    public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message = "Unauthorized access.")
        : base(message) { }
}
}