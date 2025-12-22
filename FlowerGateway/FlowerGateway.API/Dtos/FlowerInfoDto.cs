namespace FlowerGateway.API.Dtos
{
    public class FlowerInfoDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int TimesIdentified { get; set; }
    }
}
