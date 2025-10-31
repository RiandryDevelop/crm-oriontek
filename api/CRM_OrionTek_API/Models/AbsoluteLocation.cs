using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CRM_OrionTek_API.Models
{
    [Table("AbsoluteLocation")]
    public class AbsoluteLocation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AbsoluteLocationId { get; set; }

        [Column("AbsoluteLocationPoint")]
        public required Point AbsoluteLocationPoint { get; set; }
    }
}
