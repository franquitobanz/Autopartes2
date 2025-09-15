using System.ComponentModel.DataAnnotations;

namespace Back_Repuestos.Modelos
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }
        public string Nombre_apellido { get; set; } = null!;
        public int DNI { get; set; } 
        public string? Direccion { get; set; }

        public string Correo { get; set; } = null!;
        public string user { get;set; } = null!;
        public string Contrasenia { get; set; } = null!;
        public string rol { get; set; } = null!;

       

        public ICollection<Venta> Venta { get; set; }

    }
}
