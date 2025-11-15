using System.ComponentModel.DataAnnotations;

namespace SpringExam.Dtos
{
    /// <summary>
    /// Exam DTO for read operations
    /// </summary>
    public class ExamDto
    {
        /// <summary>
        /// Exam unique identifier
        /// </summary>
        public string? Id { get; set; }

        /// <summary>
        /// Running number for the exam question
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Exam question title/description
        /// </summary>
        public string Question { get; set; } = string.Empty;

        /// <summary>
        /// Option 1
        /// </summary>
        public string Option1 { get; set; } = string.Empty;

        /// <summary>
        /// Option 2
        /// </summary>
        public string Option2 { get; set; } = string.Empty;

        /// <summary>
        /// Option 3
        /// </summary>
        public string Option3 { get; set; } = string.Empty;

        /// <summary>
        /// Option 4
        /// </summary>
        public string Option4 { get; set; } = string.Empty;

        /// <summary>
        /// Exam creation date
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Exam last update date
        /// </summary>
        public DateTime UpdatedAt { get; set; }
    }

    /// <summary>
    /// Exam DTO for create operations
    /// </summary>
    public class CreateExamDto
    {
        /// <summary>
        /// Exam question title/description
        /// </summary>
        [Required(ErrorMessage = "Question is required")]
        [StringLength(500, ErrorMessage = "Question must not exceed 500 characters")]
        public string Question { get; set; } = string.Empty;

        /// <summary>
        /// Option 1
        /// </summary>
        [Required(ErrorMessage = "Option 1 is required")]
        [StringLength(200, ErrorMessage = "Option 1 must not exceed 200 characters")]
        public string Option1 { get; set; } = string.Empty;

        /// <summary>
        /// Option 2
        /// </summary>
        [Required(ErrorMessage = "Option 2 is required")]
        [StringLength(200, ErrorMessage = "Option 2 must not exceed 200 characters")]
        public string Option2 { get; set; } = string.Empty;

        /// <summary>
        /// Option 3
        /// </summary>
        [Required(ErrorMessage = "Option 3 is required")]
        [StringLength(200, ErrorMessage = "Option 3 must not exceed 200 characters")]
        public string Option3 { get; set; } = string.Empty;

        /// <summary>
        /// Option 4
        /// </summary>
        [Required(ErrorMessage = "Option 4 is required")]
        [StringLength(200, ErrorMessage = "Option 4 must not exceed 200 characters")]
        public string Option4 { get; set; } = string.Empty;
    }

    /// <summary>
    /// Exam DTO for update operations
    /// </summary>
    public class UpdateExamDto
    {
        /// <summary>
        /// Exam question title/description
        /// </summary>
        [Required(ErrorMessage = "Question is required")]
        [StringLength(500, ErrorMessage = "Question must not exceed 500 characters")]
        public string Question { get; set; } = string.Empty;

        /// <summary>
        /// Option 1
        /// </summary>
        [Required(ErrorMessage = "Option 1 is required")]
        [StringLength(200, ErrorMessage = "Option 1 must not exceed 200 characters")]
        public string Option1 { get; set; } = string.Empty;

        /// <summary>
        /// Option 2
        /// </summary>
        [Required(ErrorMessage = "Option 2 is required")]
        [StringLength(200, ErrorMessage = "Option 2 must not exceed 200 characters")]
        public string Option2 { get; set; } = string.Empty;

        /// <summary>
        /// Option 3
        /// </summary>
        [Required(ErrorMessage = "Option 3 is required")]
        [StringLength(200, ErrorMessage = "Option 3 must not exceed 200 characters")]
        public string Option3 { get; set; } = string.Empty;

        /// <summary>
        /// Option 4
        /// </summary>
        [Required(ErrorMessage = "Option 4 is required")]
        [StringLength(200, ErrorMessage = "Option 4 must not exceed 200 characters")]
        public string Option4 { get; set; } = string.Empty;
    }
}
