using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ihub.Models
{
    public class ValeursNutritives
    {
        public int Id { get; set; }

        // Relation avec Plat
        [ForeignKey("Plat")]
        public int PlatId { get; set; }
        public Plat Plat { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Calories { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Lipides { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Satures { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Trans { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? SaturesEtTrans { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Glucides { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Fibres { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Sucres { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Proteines { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Cholesterol { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Sodium { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Potassium { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Calcium { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Fer { get; set; }
    }
}
