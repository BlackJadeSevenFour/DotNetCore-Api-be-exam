using AutoMapper;
using SpringExam.Dtos;
using SpringExam.Models;
using SpringExam.Repositories.Interfaces;
using SpringExam.Services.Interfaces;

namespace SpringExam.Services
{
    /// <summary>
    /// MongoDB implementation of Exam service
    /// </summary>
    public class MongoExamService : IExamService
    {
        private readonly IExamRepository _examRepository;
        private readonly IMapper _mapper;

        public MongoExamService(IExamRepository examRepository, IMapper mapper)
        {
            _examRepository = examRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all exams sorted by number
        /// </summary>
        public async Task<IEnumerable<ExamDto>> GetAllExamsAsync()
        {
            var exams = await _examRepository.GetAllExamsSortedAsync();
            return _mapper.Map<IEnumerable<ExamDto>>(exams);
        }

        /// <summary>
        /// Get exam by id
        /// </summary>
        public async Task<ExamDto?> GetExamByIdAsync(string id)
        {
            var exam = await _examRepository.GetByIdAsync(id);
            if (exam == null)
                return null;

            return _mapper.Map<ExamDto>(exam);
        }

        /// <summary>
        /// Get exam by number
        /// </summary>
        public async Task<ExamDto?> GetExamByNumberAsync(int number)
        {
            var exam = await _examRepository.GetByNumberAsync(number);
            if (exam == null)
                return null;

            return _mapper.Map<ExamDto>(exam);
        }

        /// <summary>
        /// Create a new exam
        /// </summary>
        public async Task<ExamDto> CreateExamAsync(CreateExamDto createExamDto)
        {
            // Get the next exam number
            var nextNumber = await _examRepository.GetNextExamNumberAsync();

            var exam = new Exam
            {
                Number = nextNumber,
                Question = createExamDto.Question,
                Option1 = createExamDto.Option1,
                Option2 = createExamDto.Option2,
                Option3 = createExamDto.Option3,
                Option4 = createExamDto.Option4,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdExam = await _examRepository.CreateAsync(exam);
            return _mapper.Map<ExamDto>(createdExam);
        }

        /// <summary>
        /// Update an existing exam
        /// </summary>
        public async Task<ExamDto?> UpdateExamAsync(string id, UpdateExamDto updateExamDto)
        {
            var existingExam = await _examRepository.GetByIdAsync(id);
            if (existingExam == null)
                return null;

            existingExam.Question = updateExamDto.Question;
            existingExam.Option1 = updateExamDto.Option1;
            existingExam.Option2 = updateExamDto.Option2;
            existingExam.Option3 = updateExamDto.Option3;
            existingExam.Option4 = updateExamDto.Option4;
            existingExam.UpdatedAt = DateTime.UtcNow;

            var updatedExam = await _examRepository.UpdateAsync(id, existingExam);
            return updatedExam == null ? null : _mapper.Map<ExamDto>(updatedExam);
        }

        /// <summary>
        /// Delete exam by id
        /// </summary>
        public async Task<bool> DeleteExamAsync(string id)
        {
            var exam = await _examRepository.GetByIdAsync(id);
            if (exam == null)
                return false;

            return await _examRepository.DeleteExamByNumberAsync(exam.Number);
        }

        /// <summary>
        /// Delete exam by number and reorder remaining exams
        /// </summary>
        public async Task<bool> DeleteExamByNumberAsync(int number)
        {
            return await _examRepository.DeleteExamByNumberAsync(number);
        }

        /// <summary>
        /// Get total count of exams
        /// </summary>
        public async Task<int> GetExamCountAsync()
        {
            return await _examRepository.CountAsync();
        }
    }
}
