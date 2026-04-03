using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace FinalProject
{
    public class Game
    {
        public int GameID { get; set; }
        public string GameName { get; set; }
        public string GameDescription { get; set; }
        public string ReleaseDate { get; set; }
        public string PublisherName { get; set; }
        public decimal Price { get; set; }

        // Navigation properties
        public Owner Owner { get; set; }
        public Console Console { get; set; }
    }
}
