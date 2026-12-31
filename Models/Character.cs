using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourtGame.Models
{
    public class Character
    {
        public Image Image { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public List<string> Dialogs { get; set; }
    }
}
