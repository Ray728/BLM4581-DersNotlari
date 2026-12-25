using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BLM4581DersNotlari.Models
{
    public class Not
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150, ErrorMessage = "En fazla 150 karakter olmalıdır.")]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = string.Empty;

        [Url(ErrorMessage = "Geçerli bir bağlantı (URL) giriniz.")]
        [Display(Name = "Kaynak Linki")]
        public string? KaynakLinki { get; set; }

        [Required(ErrorMessage = "Ders seçiniz.")]
        [Display(Name = "Ders")]
        public int DersId { get; set; }
        public Ders? Ders { get; set; }

        public string? KullaniciId { get; set; }
        public IdentityUser? Kullanici { get; set; }

        public List<Yorum> Yorumlar { get; set; } = new();
    }
}