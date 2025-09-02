namespace ECommerce.Core.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Category { get; set; } = string.Empty;

        // Adicionei IsActive para suportar a regra extra (ativo no catálogo)
        public bool IsActive { get; set; } = true;
    }
}