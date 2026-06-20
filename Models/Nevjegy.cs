using System;
using System.Collections.Generic;
using System.Text;

namespace nevjegykezelo.Models
{
    public class Nevjegy
    {
        public string Nev { get; set; }
        public string Email { get; set; }

        public override string ToString()
        {
            return $"{Nev} - {Email}";
        }
    }
}
