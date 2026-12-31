using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourtGame.Models
{
    public class Case
    {
        public List<string> Images { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public string Date { get; set; }
        public List<Character> Characters { get; set; }
        public string SuspectName { get; set; }
        public string SuspectDescription { get; set; }
        public string LawyerName { get; set; }
        public string LawyerDescription { get; set; }
    }
}
