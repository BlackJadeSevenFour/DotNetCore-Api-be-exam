using MongoDB.Driver;
using MongoDB.Bson;
using SpringExam.Data;
using SpringExam.Models;
using SpringExam.Repositories.Interfaces;
using System.Linq.Expressions;

namespace SpringExam.Repositories
{
    /// <summary>
    /// MongoDB implementation of Exam repository
    /// </summary>
    public class MongoExamRepository : IExamRepository
    {
        private readonly IMongoCollection<Exam> _examsCollection;

        public MongoExamRepository(MongoDbContext context)
        {
            _examsCollection = context.Exams;
        }

        /// <summary>
        /// Get all exams
        /// </summary>
        public async Task<IEnumerable<Exam>> GetAllAsync()
        {
            return await _examsCollection.Find(_ => true).ToListAsync();
        }

        /// <summary>
        /// Get all exams sorted by number
        /// </summary>
        public async Task<IEnumerable<Exam>> GetAllExamsSortedAsync()
        {
            return await _examsCollection
                .Find(_ => true)
                .SortBy(e => e.Number)
                .ToListAsync();
        }

        /// <summary>
        /// Get exam by id
        /// </summary>
        public async Task<Exam?> GetByIdAsync(string id)
        {
            return await _examsCollection.Find(e => e.Id == id).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Get exam by number
        /// </summary>
        public async Task<Exam?> GetByNumberAsync(int number)
        {
            return await _examsCollection.Find(e => e.Number == number).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Find exams matching predicate
        /// </summary>
        public async Task<IEnumerable<Exam>> FindAsync(Expression<Func<Exam, bool>> predicate)
        {
            return await _examsCollection.Find(predicate).ToListAsync();
        }

        /// <summary>
        /// Create a new exam
        /// </summary>
        public async Task<Exam> CreateAsync(Exam exam)
        {
            exam.CreatedAt = DateTime.UtcNow;
            exam.UpdatedAt = DateTime.UtcNow;
            await _examsCollection.InsertOneAsync(exam);
            return exam;
        }

        /// <summary>
        /// Update an existing exam
        /// </summary>
        public async Task<Exam?> UpdateAsync(string id, Exam exam)
        {
            exam.UpdatedAt = DateTime.UtcNow;
            var result = await _examsCollection.ReplaceOneAsync(e => e.Id == id, exam);
            return result.ModifiedCount > 0 ? exam : null;
        }

        /// <summary>
        /// Delete exam by id
        /// </summary>
        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _examsCollection.DeleteOneAsync(e => e.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }

        /// <summary>
        /// Get the next available exam number
        /// </summary>
        public async Task<int> GetNextExamNumberAsync()
        {
            var maxNumberExam = await _examsCollection
                .Find(_ => true)
                .SortByDescending(e => e.Number)
                .FirstOrDefaultAsync();

            return maxNumberExam == null ? 1 : maxNumberExam.Number + 1;
        }

        /// <summary>
        /// Reorder exam numbers after deletion
        /// </summary>
        public async Task ReorderExamNumbersAsync(int startNumber)
        {
            var examsToReorder = await _examsCollection
                .Find(e => e.Number >= startNumber)
                .SortBy(e => e.Number)
                .ToListAsync();

            int newNumber = startNumber;
            foreach (var exam in examsToReorder)
            {
                exam.Number = newNumber;
                exam.UpdatedAt = DateTime.UtcNow;
                await _examsCollection.ReplaceOneAsync(e => e.Id == exam.Id, exam);
                newNumber++;
            }
        }

        /// <summary>
        /// Delete exam by number and reorder remaining exams
        /// </summary>
        public async Task<bool> DeleteExamByNumberAsync(int number)
        {
            var exam = await GetByNumberAsync(number);
            if (exam == null)
                return false;

            var result = await _examsCollection.DeleteOneAsync(e => e.Id == exam.Id);
            if (result.DeletedCount > 0)
            {
                await ReorderExamNumbersAsync(number);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Check if exam exists by id
        /// </summary>
        public async Task<bool> ExistsAsync(string id)
        {
            var exam = await _examsCollection.Find(e => e.Id == id).FirstOrDefaultAsync();
            return exam != null;
        }

        /// <summary>
        /// Count exams
        /// </summary>
        public async Task<int> CountAsync()
        {
            return (int)await _examsCollection.CountDocumentsAsync(_ => true);
        }
    }
}
