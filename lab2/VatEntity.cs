using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2;

public class VatEntity
{
    public int Id { get; set; } 
    public required string Name { get; set; }
    public string? Address { get; set; }
    public required string VatNumber { get; set; }
    public DateTime SavedAt { get; set; } 

    public override string ToString()
    {
        return $"[{VatNumber}] {Name} - {Address}";
    }
}
