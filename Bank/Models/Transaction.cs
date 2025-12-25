using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank.Models
{
    internal class Transaction
    {
        [Key]
        public int TransactionId { get; set; }

        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public decimal TransactionValue { get; set; }
        public DateTime Time { get; set; }

        public User Sender { get; set; }
        public User Receiver { get; set; }
    }
}
