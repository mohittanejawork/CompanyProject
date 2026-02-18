namespace Domain.DTOs;

public class AccountDto
{
    public int AccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;
    public string AccountGroup { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public int UserId { get; set; }
    public int CompanyId { get; set; }
}
