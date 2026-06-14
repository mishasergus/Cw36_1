using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Cw36_1
{
    internal class Student
    {
        private string _email { get; set; }
        [Key]
        [Column("StudentId")]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        [Required]
        [Precision(3,1)]
        [Range(0, 12)]
        public decimal Grade { get; set; }// 0-12 scale
        [Required]

        public DateTime EnrollmentDate { get; set; }
        [Required]
        public string Email
        {
            get { return _email; }
            set
            {
                if (value.Contains("@"))
                {
                    _email = value;
                }
                else
                {
                    throw new ArgumentException("Invalid email address");
                }
            }
        }
        public Student(string name) { 
            Name = name;
        }
    }
}
