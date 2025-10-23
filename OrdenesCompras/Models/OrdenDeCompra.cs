using System.ComponentModel.DataAnnotations;

namespace OrdenesCompras.Models
{
    public class OrdenDeCompra
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de orden es requerido")]
        [StringLength(50)]
        [Display(Name = "Número de Orden")]
        public string NumeroDeOrden { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha es requerida")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El proveedor es requerido")]
        [StringLength(100)]
        public string Proveedor { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto total es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        [Display(Name = "Monto Total")]
        public decimal MontoTotal { get; set; }
    }
}
