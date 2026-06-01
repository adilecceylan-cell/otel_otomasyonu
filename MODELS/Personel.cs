using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtelOtomasyon
{
    [Table("Personeller")]
    internal class Personel
    {
        [Key]
        public int PersonelID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Ad { get; set; }

        [Required]
        [MaxLength(50)]
        public string Soyad { get; set; }

        [MaxLength(50)]
        public string Gorev { get; set; }
    }
}