using System.ComponentModel.DataAnnotations;

namespace api_gyakorlas.DTOs
{
    public class VendegDto
    {
        public int vsorsz { get; set; }

        [Required]
        public string vnev { get; set; } = null!;
        public int irsz { get; set; }
    }
}