using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api_gyakorlas.Models
{
    public class Szoba
    {
        [Key]
        public int szazon { get; set; }          

        [Required]
        public string sznev { get; set; } = null!; 

        public int agy { get; set; }             
        public int potagy { get; set; }          

        
        public ICollection<Foglalas> Foglalasok { get; set; } = new List<Foglalas>();
    }
}