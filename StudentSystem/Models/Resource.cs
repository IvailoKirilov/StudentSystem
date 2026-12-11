using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace StudentSystem.Models
{
    public class Resource
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Unicode]
        public string Name { get; set; }

        [Required]
        [MaxLength(80)]
        [Unicode(false)]
        public string Url { get; set; }

        public enum ResourceType 
        {
            Video = 1,
            Presentation = 2,
            Document = 3,
            Other = 4
        }

        [Required]
        [ForeignKey(nameof(Course))]

        public int CourseId { get; set; }

        public Course Course { get; set; }
    }
}
