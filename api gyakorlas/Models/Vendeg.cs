using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace api_gyakorlas.Models
{
    public class Vendeg
    {
        [Key]
        public int vsorsz { get; set; }        

        [Required]
        public string vnev { get; set; } = null!; 

        public int irsz { get; set; }            

        public ICollection<Foglalas> Foglalasok { get; set; } = new List<Foglalas>();
    }
}
