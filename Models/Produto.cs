using System.ComponentModel.DataAnnotations;

namespace SistemaMercado.Models
{
    public class Produto
    {
        [Required]
        [Display(Name = "ID do Produto")]
        public int Id { get; set; }
        [MaxLength(100)]
        [Required]
        [Display(Name = "Nome do Produto")]
        public string Name { get; set; }
        [Required]
        [Display(Name = "Preço do Produto")]
        [Range(0.1, double.MaxValue)]
        public double Price { get; set; }
        [Required]
        [Display(Name = "Quantidade em Estoque")]
        [Range(0, int.MaxValue)]
        public int InStock { get; set; }
        [Required]
        [Display(Name = "ID da Categoria")]
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        [Required]
        [Display(Name = "ID do Fornecedor")]
        public int FornecedorId { get; set; }
        public Fornecedor? Fornecedor { get; set; }
    }
}
