namespace SMS.App.Models;

public class Campus
{
    public int CampusId { get; set; }
    public string CampusName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}