namespace EmployeeHierarchy.Domain.Events
{
    public record UserRegistered(
      Guid Id,
      string Username,
      string Email,
      string PasswordHash,
      string Role
    );
}