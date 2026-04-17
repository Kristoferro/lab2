using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2;

public class VatResponse
{
    public bool isValid { get; set; }
    public string name { get; set; } = string.Empty;
    public string address { get; set; } = string.Empty;
    public string vatNumber { get; set; } = string.Empty;
}
