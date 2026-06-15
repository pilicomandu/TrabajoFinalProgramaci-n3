using System.ComponentModel.DataAnnotations;

namespace TrabajoFinalProgramacion3.DTOs
{
    public class CreateTransactionDTO
    {
        [Required]
        public string CryptoCode { get; set; }
        [Required]
        public string Action { get; set; }
        [Required]
        public decimal CryptoAmount { get; set; }
        [Required]
        public DateTime DateTime { get; set; }

    }
}
