using System.ComponentModel.DataAnnotations;

namespace TP03_EFCore_Relations_SeedData.Models
{
    public class MembershipType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public decimal SignUpFee { get; set; }

        public int DurationInMonth { get; set; }

        public double DiscountRate { get; set; }

        // Navigation property
        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}
