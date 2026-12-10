using Aino.Domain.Enums;

namespace Aino.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = default!;
    public string Username { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public int MyProperty { get; set; }
    public Role Role { get; set; } = Role.User;
}