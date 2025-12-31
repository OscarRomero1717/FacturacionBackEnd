using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.Dominio._03.Dto
{
  

    public class DtoFacturaCreacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de factura es requerido")]
        [StringLength(50, ErrorMessage = "El número de factura no puede exceder 50 caracteres")]
        [Display(Name = "Número de Factura")]
        public string NumeroFactura { get; set; } = string.Empty;

        [Required(ErrorMessage = "El cliente es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un cliente válido")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "La fecha de emisión es requerida")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de Emisión")]
        public DateTime FechaEmision { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Vencimiento")]
        public DateTime? FechaVencimiento { get; set; }

        [Required(ErrorMessage = "El subtotal es requerido")]
        [Range(0, double.MaxValue, ErrorMessage = "El subtotal debe ser mayor o igual a 0")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "SubTotal")]
        
        public decimal SubTotal { get; set; }

        [Required(ErrorMessage = "El impuesto es requerido")]
        [Range(0, double.MaxValue, ErrorMessage = "El impuesto debe ser mayor o igual a 0")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Impuesto")]
       
        public decimal Impuesto { get; set; }

        [Required(ErrorMessage = "El total es requerido")]
        [Range(0, double.MaxValue, ErrorMessage = "El total debe ser mayor o igual a 0")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total")]
       
        public decimal Total { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        [StringLength(1, MinimumLength = 1, ErrorMessage = "El estado debe tener 1 caracter")]
        [RegularExpression(@"^[ACN]$", ErrorMessage = "El estado debe ser 'A' (Activa), 'C' (Cancelada) o 'N' (Anulada)")]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "A";

        [Required(ErrorMessage = "El usuario de creación es requerido")]
        [StringLength(100, ErrorMessage = "El usuario no puede exceder 100 caracteres")]
        [Display(Name = "Usuario Creación")]
        public string UsuarioCreacion { get; set; } = string.Empty;

      

    }
}
