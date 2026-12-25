using System.ComponentModel.DataAnnotations;

namespace BLM4581DersNotlari.Models
{
    public class Ders
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ders kodu zorunludur.")]
        [StringLength(20, ErrorMessage = "En fazla 20 karakter olmalıdır.")]
        [Display(Name = "Ders Kodu")]
        public string DersKodu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ders adı zorunludur.")]
        [StringLength(100, ErrorMessage = "En fazla 100 karakter olmalıdır.")]
        [Display(Name = "Ders Adı")]
        public string DersAdi { get; set; } = string.Empty;

        public List<Not> Notlar { get; set; } = new();
    }
}