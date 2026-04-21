using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Practica_parcial1.Models
{
    public class Mascota
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        [Display(Name = "Especie")]
        [Required(ErrorMessage = "La especie es obligatoria.")]
        public int? EspecieId { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "La edad debe ser al menos 0.")]
        public int Edad { get; set; }
        [Display(Name = "Nombre del Dueño")]
        public string NombreDueño { get; set; } = string.Empty;

        public Especie? Especie { get; set; } 
    }
}
    