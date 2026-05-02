using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YachtLapozgato
{
    internal class Yacht
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Date { get; set; } = "";
        public string Category { get; set; } = "";
        public string Amount { get; set; } = "";
        public string Note { get; set; } = "";

        public Yacht(string id, string name, string date, string category, string amount, string note)
        {
            Id = id;
            Name = name;
            Date = date;
            Category = category;
            Amount = amount;
            Note = note;
        }

        public Yacht()
        {
        }
    }
}
