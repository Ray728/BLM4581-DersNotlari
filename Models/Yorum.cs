using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BLM4581DersNotlari.Models
{
    public class Yorum
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Yorum içeriği zorunludur.")]
        [StringLength(500, ErrorMessage = "En fazla 500 karakter olmalıdır.")]
        [Display(Name = "Yorum")]
        public string Icerik { get; set; } = string.Empty;

        public int NotId { get; set; }
        public Not? Not { get; set; }

        public string? KullaniciId { get; set; }
        public IdentityUser? Kullanici { get; set; }
    }
}