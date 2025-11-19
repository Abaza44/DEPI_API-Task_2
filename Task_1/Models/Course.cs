using System.ComponentModel.DataAnnotations;


namespace WebAPI_Assignment.Models
{
    public class Course
    {
        [Key]
        public int ID { get; set; }

        [StringLength(50)]
        public string? Crs_name { get; set; } 

        [StringLength(150)]
        public string? crs_desc { get; set; } 

        public int? Duration { get; set; }

        public int? DepartmentID { get; set; }
    }
}