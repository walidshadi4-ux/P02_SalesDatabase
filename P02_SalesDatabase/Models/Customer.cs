using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.Models
{
    internal class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        [MaxLength (100)]
        [Unicode (false)]
        public string Email { get; set; }
        [MaxLength (80)]
        public string CreaditCardNumber { get; set; }
        public List<Sale> Sales { get; set; }
    }
}
