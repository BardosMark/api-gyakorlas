using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace api_gyakorlas.Models
{
    public class Foglalas
    {
        [Key]
        public int fsorsz { get; set; }       

        public int vendeg { get; set; }         
        [ForeignKey(nameof(vendeg))]
        public Vendeg? Vendeg { get; set; }

        public int szoba { get; set; }          
        [ForeignKey(nameof(szoba))]
        public Szoba? Szoba { get; set; }

        public DateTime erk { get; set; }       
        public DateTime tav { get; set; }       

        public int fo { get; set; }             
    }
}