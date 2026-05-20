namespace PP1b2.Models;

public class Cabinet
{
    public int CabinetId { get; set; }

    public int AddressId { get; set; }

    public string CabinetNumber { get; set; } 
    public string CabinetName { get; set; } = string.Empty;
    public Address? Address { get; set; }

}
