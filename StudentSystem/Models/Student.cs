using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace StudentSystem.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Unicode]
        public string Name { get; set; }

        [MaxLength(10)]
        [Unicode(false)]
        public string PhoneNumber { get; set; }

        [Required]
        public DateTime RegisteredOn { get; set; }

        public DateTime Birthday { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<Homework> Homeworks { get; set; } = new List<Homework>();
    }

}
