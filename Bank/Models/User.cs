using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank.Models
{
    internal class User
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public string NationalId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public ICollection<Transaction> SentTransactions { get; set; } = new HashSet<Transaction>();
        public ICollection<Transaction> ReceivedTransactions { get; set; } = new HashSet<Transaction>();

    }
}
