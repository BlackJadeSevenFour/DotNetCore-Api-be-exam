using SpringExam.Models;
using System.Linq.Expressions;

namespace SpringExam.Repositories.Interfaces
{
    /// <summary>
    /// Interface for Exam repository operations
    /// </summary>
    public interface IExamRepository
    {
        /// <summary>
        /// Get all exams
        /// </summary>
        Task<IEnumerable<Exam>> GetAllAsync();

        /// <summary>
        /// Get all exams sorted by number
        /// </summary>
        /// <returns>Collection of exams</returns>
        Task<IEnumerable<Exam>> GetAllExamsSortedAsync();

        /// <summary>
        /// Get exam by id
        /// </summary>
        Task<Exam?> GetByIdAsync(string id);

        /// <summary>
        /// Get exam by number
        /// </summary>
        Task<Exam?> GetByNumberAsync(int number);

        /// <summary>
        /// Find exams matching predicate
        /// </summary>
        Task<IEnumerable<Exam>> FindAsync(Expression<Func<Exam, bool>> predicate);

        /// <summary>
        /// Create a new exam
        /// </summary>
        Task<Exam> CreateAsync(Exam exam);

        /// <summary>
        /// Update an existing exam
        /// </summary>
        Task<Exam?> UpdateAsync(string id, Exam exam);

        /// <summary>
        /// Delete exam by id
        /// </summary>
        Task<bool> DeleteAsync(string id);

        /// <summary>
        /// Get the next available exam number
        /// </summary>
        /// <returns>Next exam number</returns>
        Task<int> GetNextExamNumberAsync();

        /// <summary>
        /// Reorder exam numbers after deletion
        /// </summary>
        /// <param name="startNumber">Number to start reordering from</param>
        /// <returns>Task</returns>
        Task ReorderExamNumbersAsync(int startNumber);

        /// <summary>
        /// Delete exam by number and reorder remaining exams
        /// </summary>
        /// <param name="number">Exam number to delete</param>
        /// <returns>True if deleted successfully</returns>
        Task<bool> DeleteExamByNumberAsync(int number);

        /// <summary>
        /// Check if exam exists by id
        /// </summary>
        Task<bool> ExistsAsync(string id);

        /// <summary>
        /// Count exams
        /// </summary>
        Task<int> CountAsync();
    }
}
