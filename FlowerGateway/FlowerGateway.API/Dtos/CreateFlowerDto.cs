using System.ComponentModel.DataAnnotations;

namespace FlowerGateway.API.Dtos
{
    public class CreateFlowerDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = default!;

        [Required]
        [StringLength(400)]
        public string Description { get; set; } = default!;
    }
}
