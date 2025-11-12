using System.ComponentModel.DataAnnotations;

namespace api_gyakorlas.DTOs
{
    public class SzobaDto
    {
        public int szazon { get; set; }

        [Required]
        public string sznev { get; set; } = null!;
        public int agy { get; set; }
        public int potagy { get; set; }
    }
}