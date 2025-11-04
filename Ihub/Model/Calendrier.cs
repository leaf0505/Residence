using System.ComponentModel.DataAnnotations;

namespace Ihub.Models
{
    public class Calendrier
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string JourDeSemaine { get; set; }

        [Required]
        public string NomActivite { get; set; }
    }
}
