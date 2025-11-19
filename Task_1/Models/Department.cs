using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; 
using Task_1.Models;
using WebAPI_Assignment.Models;
namespace Task_1.Models
{
    public class Department
    {
        [Key]
        public int ID { get; set; }

        public string Name { get; set; }

        [JsonIgnore]
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}