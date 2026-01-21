using System.ComponentModel.DataAnnotations;

namespace Umbraco_13_Practice.Models
{
	public class ContactFormModel
	{
		[Required(ErrorMessage = "Name is required")]
		[StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
		public string? Name { get; set; }

		[Required(ErrorMessage = "Email is required")]
		[EmailAddress(ErrorMessage = "Please enter a valid email address")]
		public string? Email { get; set; }

		[Required(ErrorMessage = "Message is required")]
		[StringLength(1000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 1000 characters")]
		public string? Message { get; set; }
	}
}
