namespace TSolution.Application.DTOs;

public class CustomerDto
{
    public long Id { get; set; }
    public string CustomerNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}