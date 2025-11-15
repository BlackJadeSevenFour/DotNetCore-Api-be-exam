using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SpringExam.Models
{
    /// <summary>
    /// Exam/Question entity model for MongoDB
    /// </summary>
    public class Exam
    {
        /// <summary>
        /// Exam unique identifier (MongoDB ObjectId)
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        /// <summary>
        /// Running number for the exam question
        /// </summary>
        [Required]
        [BsonElement("number")]
        public int Number { get; set; }

        /// <summary>
        /// Exam question title/description
        /// </summary>
        [Required]
        [StringLength(500)]
        [BsonElement("question")]
        public string Question { get; set; } = string.Empty;

        /// <summary>
        /// Option 1
        /// </summary>
        [Required]
        [StringLength(200)]
        [BsonElement("option1")]
        public string Option1 { get; set; } = string.Empty;

        /// <summary>
        /// Option 2
        /// </summary>
        [Required]
        [StringLength(200)]
        [BsonElement("option2")]
        public string Option2 { get; set; } = string.Empty;

        /// <summary>
        /// Option 3
        /// </summary>
        [Required]
        [StringLength(200)]
        [BsonElement("option3")]
        public string Option3 { get; set; } = string.Empty;

        /// <summary>
        /// Option 4
        /// </summary>
        [Required]
        [StringLength(200)]
        [BsonElement("option4")]
        public string Option4 { get; set; } = string.Empty;

        /// <summary>
        /// Exam creation date
        /// </summary>
        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Exam last update date
        /// </summary>
        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
