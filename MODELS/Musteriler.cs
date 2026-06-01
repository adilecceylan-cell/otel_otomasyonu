using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtelOtomasyon
{
    [Table("Musteriler")]
    public class Musteriler
    {
        [Key]
        public int MusteriID { get; set; }

        [StringLength(50)]
        public string Ad { get; set; }

        [StringLength(50)]
        public string Soyad { get; set; }

        [StringLength(11)]
        public string TC { get; set; }

        [StringLength(15)]
        public string Telefon { get; set; }
    }
}


