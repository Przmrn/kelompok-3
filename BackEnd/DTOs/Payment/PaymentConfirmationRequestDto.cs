using System.ComponentModel.DataAnnotations;

namespace BackEnd.DTOs.Payment
{
    public class PaymentConfirmationRequestDto
    {
        [Range(0.01, double.MaxValue, ErrorMessage = "PaidAmount harus lebih dari 0.")]
        public decimal? PaidAmount { get; set; }
    }
}
