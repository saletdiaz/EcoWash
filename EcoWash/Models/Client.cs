using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// EXAMEN

namespace EcoWash.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }


        [Required, MaxLength(200)]
        public string FullName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public int Saldo { get; set; }
        
        [Required] 
        public int TiendaId { get; set; }

        [ForeignKey("TiendaId")]
        public virtual Tienda TiendaAsociada { get; set; }
    }
}
// EXAMEN