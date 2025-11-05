using System.ComponentModel.DataAnnotations;

namespace SistemaMercado.Models
{
    public class Categoria
    {
        [Required]
        [Display(Name = "ID da Categoria")]
        public int Id { get; set; }
        [MaxLength(100)]
        [Required]
        [Display(Name = "Nome da Categoria")]
        public string Name { get; set; }
    }
}
