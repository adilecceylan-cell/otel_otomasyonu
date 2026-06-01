using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtelOtomasyon
{
    [Table("Odalar")] 
    internal class Oda
    {
        [Key] 
        public int OdaID { get; set; }

        [Required]
        [MaxLength(10)]
        public string OdaNo { get; set; }

        [Required]
        [MaxLength(20)]
        public string Kat { get; set; }

        [Required]
        public decimal Fiyat { get; set; }

        [Required]
        public bool Durum { get; set; } 
    }
}
