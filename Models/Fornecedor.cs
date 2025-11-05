using System.ComponentModel.DataAnnotations;

namespace SistemaMercado.Models
{
    public class Fornecedor
    {
        [Required]
        [Display(Name = "ID do Fornecedor")]
        public int Id { get; set; }
        [MaxLength(100)]
        [Required]
        [Display(Name = "Nome do Fornecedor")]
        public string Name { get; set; }
        [MaxLength(11)]
        [Required]
        [Display(Name = "Contato do Fornecedor")]
        public string Phone { get; set; }
    }
}
