namespace Domain.Entities;

public class Account
{
    public int AccountId { get; set; }

    public string AccountName { get; set; } = string.Empty;

    public string AccountGroup { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public int UserId { get; set; }

    public int CompanyId { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;
}
