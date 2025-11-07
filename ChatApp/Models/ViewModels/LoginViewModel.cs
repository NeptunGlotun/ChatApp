using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        public string Username { get; set; } = string.Empty; // ініціалізація за замовчуванням

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty; // ініціалізація за замовчуванням

        public bool RememberMe { get; set; }
    }
}
