using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrbanStep.Domain.Entity.ECustomer
{
    public enum CustomerRank
    {
        Standard = 0, 
        Silver = 1,   
        Gold = 2, 
        Diamond = 3 
    }
    public class CustomerProperty
    {
        // 1. [Key]: Định nghĩa đây là khóa chính
        // 2. [ForeignKey]: Định nghĩa đây cũng là khóa ngoại trỏ tới property "Customer"
        // 3. DatabaseGeneratedOption.None: QUAN TRỌNG - Ngăn SQL tự động tăng (Identity), vì nó phải lấy ID từ Customer
        [Key]
        [ForeignKey(nameof(Customer))]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CustomerId { get; set; }
        public CustomerRank Rank { get; set; } = CustomerRank.Standard;
        public Customer? Customer { get; set; }
    }
}