using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TP03_EFCore_Relations_SeedData.Models
{
    public class Customer
    {
        [Key]
        public Guid CustomerId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        // Foreign Key to MembershipType
        [Required(ErrorMessage = "Membership type is required.")]
        [Display(Name = "Membership Name")]
        public int MembershiptypeID { get; set; }

        [ForeignKey("MembershiptypeID")]
        public MembershipType? Membershiptype { get; set; }

        // Optional: Movies rented by this customer
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
