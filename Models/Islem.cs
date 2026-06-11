using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinansTakip.Models
{
    public class Islem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur")]
        public string Baslik { get; set; }

        [Required(ErrorMessage = "Tutar zorunludur")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Tutar pozitif olmalıdır")]
        public decimal Tutar { get; set; }

        [Required]
        public DateTime Tarih { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Tip zorunludur")]
        public string Tip { get; set; }

        [Required]
        public int KategoriId { get; set; }

        [Required]
        public int KullaniciId { get; set; }

        public string? Aciklama { get; set; }

        [ForeignKey("KategoriId")]
        public Kategori Kategori { get; set; }

        [ForeignKey("KullaniciId")]
        public Kullanici Kullanici { get; set; }
    }
}
