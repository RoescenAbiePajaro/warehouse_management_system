using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Dashboard.Model
{
    public class Cooperative
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name must be provided.")]
        [Column(TypeName = "VARCHAR(100)")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Abbreviation must be provided.")]
        [Column(TypeName = "VARCHAR(20)")]
        [StringLength(20)]
        public string Abbr { get; set; }

        [Required(ErrorMessage = "Province must be provided.")]
        [Column(TypeName = "VARCHAR(20)")]
        [StringLength(20)]
        public string Province { get; set; }

        public bool IsDeleted { get; set; }
    }
}
