using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtelOtomasyon
{
    [Table("Rezervasyonlar")]
    internal class Rezervasyon
    {
        [Key]
        public int RezID { get; set; }

     
        [ForeignKey("Musteriler")]
        public int MusteriID { get; set; }

        
        [ForeignKey("Oda")]
        public int OdaID { get; set; }

        
        [ForeignKey("Personel")]
        public int PersonelID { get; set; }

        [Required]
        public DateTime GirisTarihi { get; set; }

      
        public virtual Musteriler Musteriler { get; set; }
        public virtual Oda Oda { get; set; }
        public virtual Personel Personel { get; set; }
    }
}