using System.ComponentModel.DataAnnotations;
using System.Timers;

namespace CRUDNet8MVC.Models
{
    public class Contacto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage =  "El campo nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo telefono es obligatorio")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El campo email es obligatorio")]
        public string Email { get; set; }

        public DateTime FechaCreacion { get; set; }


    }
}
