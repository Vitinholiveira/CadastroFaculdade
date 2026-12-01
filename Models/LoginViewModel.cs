using System.ComponentModel.DataAnnotations;

namespace CadastroFaculdade.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Informe o usuário.")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a senha.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }
}
