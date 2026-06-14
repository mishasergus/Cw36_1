using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Cw36_1
{
    internal class Product
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(150)]
        public string Name { get; set; }
        public Category CategoryId { get; set; }
        [Precision(10,2)]
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
