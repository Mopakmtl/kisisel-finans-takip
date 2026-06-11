using System.ComponentModel.DataAnnotations;

namespace FinansTakip.Models
{
    public class Kullanici
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur")]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "Email zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
        public string Sifre { get; set; }

        [Required]
        public decimal Bakiye { get; set; } = 0;

        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        public ICollection<Islem> Islemler { get; set; } = new List<Islem>();
    }
}
