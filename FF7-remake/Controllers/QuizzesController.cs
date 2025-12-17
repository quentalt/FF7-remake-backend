using FF7_remake.DTOs;
using FF7_remake.Services;
using Microsoft.AspNetCore.Mvc;

namespace FF7_remake.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuizzesController : ControllerBase
{
    private readonly IQuizService _quizService;

    public QuizzesController(IQuizService quizService)
    {
        _quizService = quizService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<QuizDto>>>> GetQuizzes()
    {
        try
        {
            var quizzes = await _quizService.GetAllQuizzes();
            return Ok(new ApiResponse<List<QuizDto>>
            {
                Success = true,
                Message = "Quizzes retrieved successfully",
                Data = quizzes
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<List<QuizDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving quizzes",
                Errors = [ex.Message]
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<QuizDto>>> GetQuiz(int id)
    {
        try
        {
            var quiz = await _quizService.GetQuizByIdAsync(id);
            if (quiz == null)
            {
                return NotFound(new ApiResponse<QuizDto>
                {
                    Success = false,
                    Message = "Quiz not found"
                });
            }

            return Ok(new ApiResponse<QuizDto>
            {
                Success = true,
                Message = "Quiz retrieved successfully",
                Data = quiz
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<QuizDto>
            {
                Success = false,
                Message = "An error occurred while retrieving the quiz",
                Errors = [ex.Message]
            });
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<QuizDto>>> CreateQuiz(CreateQuizDto createQuizDto)
    {
        try
        {
            var quiz = await _quizService.CreateQuizDtoAsync(createQuizDto);
            return CreatedAtAction(nameof(GetQuiz), new { id = quiz.QuizId }, new ApiResponse<QuizDto>
            {
                Success = true,
                Message = "Quiz created successfully",
                Data = quiz
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<QuizDto>
            {
                Success = false,
                Message = "An error occurred while creating the quiz",
                Errors = [ex.Message]
            });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<QuizDto>>> UpdateQuiz(int id, CreateQuizDto updateQuizDto)
    {
        try
        {
            var quiz = await _quizService.UpdateQuizDtoAsync(id, updateQuizDto);
            if (quiz == null)
            {
                return NotFound(new ApiResponse<QuizDto>
                {
                    Success = false,
                    Message = "Quiz not found"
                });
            }

            return Ok(new ApiResponse<QuizDto>
            {
                Success = true,
                Message = "Quiz updated successfully",
                Data = quiz
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<QuizDto>
            {
                Success = false,
                Message = "An error occurred while updating the quiz",
                Errors = [ex.Message]
            });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteQuiz(int id)
    {
        try
        {
            var quiz = await _quizService.DeleteQuizByIdAsync(id);
            if (!quiz)
            {
                return NotFound(new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Quiz not found",
                    Data = false
                });
            }

            return Ok(new ApiResponse<bool>
            {
                Success = true,
                Message = "Quiz deleted successfully",
                Data = true
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred while deleting the quiz",
                Errors = [ex.Message]
            });
        }
    }

    [HttpPost("answer/{chapterId}")]
    public async Task<ActionResult<ApiResponse<List<QuizDto>>>> AnswerQuiz(int chapterId, [FromBody] Dictionary<int, string> userAnswers)
    {
        try
        {
            var answer = await _quizService.CheckAnswersAsync(chapterId, userAnswers);

            return Ok(new ApiResponse<List<QuizDto>>
            {
                Success = true,
                Message = "Answer retrieved successfully",
                Data = answer
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse<List<QuizDto>>
            {
                Success = false,
                Message = "An error occurred while retrieving the quiz",
                Errors = [ex.Message]
            });
        }
    }
}