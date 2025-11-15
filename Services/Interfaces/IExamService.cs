using SpringExam.Dtos;

namespace SpringExam.Services.Interfaces
{
    /// <summary>
    /// Interface for Exam service operations
    /// </summary>
    public interface IExamService
    {
        /// <summary>
        /// Get all exams sorted by number
        /// </summary>
        /// <returns>Collection of exam DTOs</returns>
        Task<IEnumerable<ExamDto>> GetAllExamsAsync();

        /// <summary>
        /// Get exam by id
        /// </summary>
        /// <param name="id">Exam id</param>
        /// <returns>Exam DTO if found, null otherwise</returns>
        Task<ExamDto?> GetExamByIdAsync(string id);

        /// <summary>
        /// Get exam by number
        /// </summary>
        /// <param name="number">Exam number</param>
        /// <returns>Exam DTO if found, null otherwise</returns>
        Task<ExamDto?> GetExamByNumberAsync(int number);

        /// <summary>
        /// Create a new exam
        /// </summary>
        /// <param name="createExamDto">Exam creation data</param>
        /// <returns>Created exam DTO</returns>
        Task<ExamDto> CreateExamAsync(CreateExamDto createExamDto);

        /// <summary>
        /// Update an existing exam
        /// </summary>
        /// <param name="id">Exam id</param>
        /// <param name="updateExamDto">Updated exam data</param>
        /// <returns>Updated exam DTO if found, null otherwise</returns>
        Task<ExamDto?> UpdateExamAsync(string id, UpdateExamDto updateExamDto);

        /// <summary>
        /// Delete exam by id
        /// </summary>
        /// <param name="id">Exam id</param>
        /// <returns>True if deleted successfully</returns>
        Task<bool> DeleteExamAsync(string id);

        /// <summary>
        /// Delete exam by number and reorder remaining exams
        /// </summary>
        /// <param name="number">Exam number</param>
        /// <returns>True if deleted successfully</returns>
        Task<bool> DeleteExamByNumberAsync(int number);

        /// <summary>
        /// Get total count of exams
        /// </summary>
        /// <returns>Total count of exams</returns>
        Task<int> GetExamCountAsync();
    }
}
