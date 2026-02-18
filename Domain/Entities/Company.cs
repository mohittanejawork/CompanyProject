namespace Domain.Entities;

public class Company
{
    public int CompanyId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string GSTIN { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;
}
