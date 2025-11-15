using Microsoft.AspNetCore.Mvc;
using SpringExam.Dtos;
using SpringExam.Services.Interfaces;

namespace SpringExam.Controllers
{
    /// <summary>
    /// Exams API controller
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ExamsController : ControllerBase
    {
        private readonly IExamService _examService;

        public ExamsController(IExamService examService)
        {
            _examService = examService;
        }

        /// <summary>
        /// Get all exams
        /// </summary>
        /// <returns>Collection of exams</returns>
        /// <response code="200">Returns the list of exams</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ExamDto>>> GetExams()
        {
            var exams = await _examService.GetAllExamsAsync();
            return Ok(exams);
        }

        /// <summary>
        /// Get exam by id
        /// </summary>
        /// <param name="id">Exam id</param>
        /// <returns>Exam details</returns>
        /// <response code="200">Returns the requested exam</response>
        /// <response code="404">Exam not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExamDto>> GetExam(string id)
        {
            var exam = await _examService.GetExamByIdAsync(id);
            
            if (exam == null)
            {
                return NotFound(new { message = $"Exam with id {id} not found" });
            }

            return Ok(exam);
        }

        /// <summary>
        /// Get exam by number
        /// </summary>
        /// <param name="number">Exam number</param>
        /// <returns>Exam details</returns>
        /// <response code="200">Returns the requested exam</response>
        /// <response code="404">Exam not found</response>
        [HttpGet("number/{number}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExamDto>> GetExamByNumber(int number)
        {
            var exam = await _examService.GetExamByNumberAsync(number);
            
            if (exam == null)
            {
                return NotFound(new { message = $"Exam with number {number} not found" });
            }

            return Ok(exam);
        }

        /// <summary>
        /// Create a new exam
        /// </summary>
        /// <param name="createExamDto">Exam data</param>
        /// <returns>Created exam</returns>
        /// <response code="201">Exam created successfully</response>
        /// <response code="400">Invalid exam data</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ExamDto>> CreateExam(CreateExamDto createExamDto)
        {
            try
            {
                var exam = await _examService.CreateExamAsync(createExamDto);
                return CreatedAtAction(nameof(GetExam), new { id = exam.Id }, exam);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing exam
        /// </summary>
        /// <param name="id">Exam id</param>
        /// <param name="updateExamDto">Updated exam data</param>
        /// <returns>Updated exam</returns>
        /// <response code="200">Exam updated successfully</response>
        /// <response code="400">Invalid exam data</response>
        /// <response code="404">Exam not found</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ExamDto>> UpdateExam(string id, UpdateExamDto updateExamDto)
        {
            try
            {
                var exam = await _examService.UpdateExamAsync(id, updateExamDto);
                
                if (exam == null)
                {
                    return NotFound(new { message = $"Exam with id {id} not found" });
                }

                return Ok(exam);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Delete exam by id
        /// </summary>
        /// <param name="id">Exam id</param>
        /// <returns>No content</returns>
        /// <response code="204">Exam deleted successfully</response>
        /// <response code="404">Exam not found</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteExam(string id)
        {
            var result = await _examService.DeleteExamAsync(id);
            
            if (!result)
            {
                return NotFound(new { message = $"Exam with id {id} not found" });
            }

            return NoContent();
        }

        /// <summary>
        /// Delete exam by number
        /// </summary>
        /// <param name="number">Exam number</param>
        /// <returns>No content</returns>
        /// <response code="204">Exam deleted successfully</response>
        /// <response code="404">Exam not found</response>
        [HttpDelete("number/{number}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteExamByNumber(int number)
        {
            var result = await _examService.DeleteExamByNumberAsync(number);
            
            if (!result)
            {
                return NotFound(new { message = $"Exam with number {number} not found" });
            }

            return NoContent();
        }

        /// <summary>
        /// Get exam count
        /// </summary>
        /// <returns>Total count of exams</returns>
        /// <response code="200">Returns the count</response>
        [HttpGet("count/total")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<int>> GetExamCount()
        {
            var count = await _examService.GetExamCountAsync();
            return Ok(count);
        }
    }
}
