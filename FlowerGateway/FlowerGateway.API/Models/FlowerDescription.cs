using System.ComponentModel.DataAnnotations;

namespace FlowerGateway.API.Models
{
    public class FlowerDescription
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = default!;

        [Required]
        [StringLength(400)]
        public string Description { get; set; } = default!;
        public int TimesIdentified { get; set; }

    }
}
