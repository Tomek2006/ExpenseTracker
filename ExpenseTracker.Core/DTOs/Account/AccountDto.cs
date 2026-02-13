using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Core.DTOs.Account
{
    public class AccountDto
    {
        public int AccountId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }  
        public decimal OpeningBalance { get; set; }   
        public string CurrencyCode { get; set; }   
        public string CurrencySymbol { get; set; }   
        public bool IsArchived { get; set; }
        public DateTime CreatedAtUtc { get; set; }   
    }
}
