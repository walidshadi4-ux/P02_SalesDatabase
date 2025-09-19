using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.Models
{
    internal class Product
    {
        [MaxLength(250)]
        public string Description { get; set; }
        
        public int ProductId { get; set; }
        public string Name { get; set; }
        [MaxLength(50)]
        [Unicode(false)]
        public string Quantity { get; set; }
        [MaxLength(50)]
        public decimal Price { get; set; }

        public List<Sale> Sales { get; set; }
    }
}
