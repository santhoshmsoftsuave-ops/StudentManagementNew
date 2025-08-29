using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace StudentManagement.Cqrs.Api.Models
{
    [Table("Students")] // Cosmos container name
    public class Student
    {
        [Key] // Primary Key
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [JsonProperty("firstName")]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [JsonProperty("lastName")]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [JsonProperty("className")]
        [MaxLength(50)]
        public string ClassName { get; set; } = string.Empty;
    }
}
