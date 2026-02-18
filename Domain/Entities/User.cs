namespace Domain.Entities;

public class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
