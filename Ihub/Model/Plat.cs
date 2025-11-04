using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ihub.Models
{
    public class Plat
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string Nom { get; set; }

        [Required]
        public string Ingredients { get; set; }

        // Relation avec ValeursNutritives
        public ICollection<ValeursNutritives> Valeurs { get; set; }
    }
}
