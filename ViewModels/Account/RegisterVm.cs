using System.ComponentModel.DataAnnotations;

namespace Simulationticket17.ViewModels.Account
{
    public class RegisterVm
    {
        [MinLength(3, ErrorMessage = "qisadir")]
        [MaxLength(20, ErrorMessage = "uzundur")]
        public string Name { get; set; }
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }

    }
}
