using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcCrudLogin.Models
{
    public class Producto
    {
        public int Id { get; set; }
        [Required, StringLength(120)]
        public string Nombre { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999999)]
        public decimal Precio { get; set; }
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
    }
}
