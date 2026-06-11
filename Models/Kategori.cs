using System.ComponentModel.DataAnnotations;

namespace FinansTakip.Models
{
    public class Kategori
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur")]
        public string Ad { get; set; }

        [Required(ErrorMessage = "Tip zorunludur")]
        public string Tip { get; set; }

        public ICollection<Islem> Islemler { get; set; } = new List<Islem>();
    }
}
