using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BabyCareBox.Models;

public class VaccineEvent
{
    public string Key { get; set; } = "";
    public string Title { get; set; } = "";
    public DateTime DueDate { get; set; }
    public string AgeLabel { get; set; } = "";
}
