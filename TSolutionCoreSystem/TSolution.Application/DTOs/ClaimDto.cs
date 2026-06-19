namespace TSolution.Application.DTOs;

public class ClaimDto
{
    public long PolicyId { get; set; }
    public decimal ClaimAmount { get; set; }
    public string Description { get; set; } = string.Empty;
}