using System;
using System.ComponentModel.DataAnnotations;

namespace api_gyakorlas.DTOs
{
    public class FoglalasDto
    {
        public int fsorsz { get; set; }
        [Required]
        public int vendeg { get; set; }
        [Required]
        public int szoba { get; set; }
        [Required]
        public DateTime erk { get; set; }
        [Required]
        public DateTime tav { get; set; }
        public int fo { get; set; }
    }
}