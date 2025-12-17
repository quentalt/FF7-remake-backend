using FF7_remake.DBContext;
using FF7_remake.DTOs;
using FF7_remake.Models;
using Microsoft.EntityFrameworkCore;

namespace FF7_remake.Services;

public interface IQuizService
{
    Task<List<QuizDto>> GetAllQuizzes();
    Task<QuizDto?> GetQuizByIdAsync(int id);
    Task<QuizDto> CreateQuizDtoAsync(CreateQuizDto createQuizDto);
    Task<QuizDto?> UpdateQuizDtoAsync(int id, CreateQuizDto updateQuizDto);
    Task<bool> DeleteQuizByIdAsync(int id);
    Task<List<QuizDto>> CheckAnswersAsync(int chapterId, Dictionary<int, string> userAnswers);
}

public class QuizService : IQuizService
{
    private readonly Ff7DbContext _context;

    public QuizService(Ff7DbContext context)
    {
        _context = context;
    }

    public async Task<List<QuizDto>> GetAllQuizzes()
    {
        return await _context.Quizzes
            .Include(q => q.Chapter)
            .Select(q => new QuizDto
            {
                QuizId = q.QuizId,
                Questions = q.Question,
                CorrectAnswers = q.CorrectAnswer,
                ChapterTitle = q.Chapter.Title,
                ChapterId = q.ChapterId,
                Badges = q.Badges
            })
            .ToListAsync();
    }
    
    public async Task<QuizDto?> GetQuizByIdAsync(int id)
    {
        var quiz = await _context.Quizzes
            .Include(q => q.Chapter)
            .FirstOrDefaultAsync(q => q.QuizId == id);

        if (quiz == null)
        {
            return null;
        }

        return new QuizDto
        {
            QuizId = quiz.QuizId,
            ChapterId = quiz.ChapterId,
            ChapterTitle = quiz.Chapter.Title,
            Questions = quiz.Question,
            CorrectAnswers = quiz.CorrectAnswer,
            Badges = quiz.Badges
        };
    }

    public async Task<QuizDto> CreateQuizDtoAsync(CreateQuizDto createQuizDto)
    {
        // Validate that the chapter exists
        var chapterExists = await _context.Chapters.AnyAsync(c => c.ChapterId == createQuizDto.ChapterId);
        if (!chapterExists)
        {
            throw new ArgumentException($"Chapter with ID {createQuizDto.ChapterId} does not exist.");
        }

        var quiz = new Quiz
        {
            ChapterId = createQuizDto.ChapterId,
            Question = createQuizDto.Questions,
            CorrectAnswer = createQuizDto.CorrectAnswers,
            Badges = createQuizDto.Badges
        };

        _context.Quizzes.Add(quiz);
        await _context.SaveChangesAsync();

        // Reload with chapter to get ChapterTitle
        await _context.Entry(quiz)
            .Reference(q => q.Chapter)
            .LoadAsync();

        return new QuizDto
        {
            QuizId = quiz.QuizId,
            ChapterId = quiz.ChapterId,
            ChapterTitle = quiz.Chapter.Title,
            Questions = quiz.Question,
            CorrectAnswers = quiz.CorrectAnswer,
            Badges = quiz.Badges
        };
    }

    public async Task<QuizDto?> UpdateQuizDtoAsync(int id, CreateQuizDto updateQuizDto)
    {
        var quiz = await _context.Quizzes
            .Include(q => q.Chapter)
            .FirstOrDefaultAsync(q => q.QuizId == id);

        if (quiz == null)
        {
            return null;
        }

        // Validate that the new chapter exists if ChapterId is being changed
        if (quiz.ChapterId != updateQuizDto.ChapterId)
        {
            var chapterExists = await _context.Chapters.AnyAsync(c => c.ChapterId == updateQuizDto.ChapterId);
            if (!chapterExists)
            {
                throw new ArgumentException($"Chapter with ID {updateQuizDto.ChapterId} does not exist.");
            }
            quiz.ChapterId = updateQuizDto.ChapterId;
        }

        quiz.Question = updateQuizDto.Questions;
        quiz.CorrectAnswer = updateQuizDto.CorrectAnswers;
        quiz.Badges = updateQuizDto.Badges;

        await _context.SaveChangesAsync();

        // Reload chapter if it was changed
        if (quiz.ChapterId != updateQuizDto.ChapterId)
        {
            await _context.Entry(quiz)
                .Reference(q => q.Chapter)
                .LoadAsync();
        }

        return new QuizDto
        {
            QuizId = quiz.QuizId,
            ChapterId = quiz.ChapterId,
            ChapterTitle = quiz.Chapter.Title,
            Questions = quiz.Question,
            CorrectAnswers = quiz.CorrectAnswer,
            Badges = quiz.Badges
        };
    }

    public async Task<bool> DeleteQuizByIdAsync(int id)
    {
        var quiz = await _context.Quizzes.FindAsync(id);

        if (quiz == null)
        {
            return false;
        }
        
        _context.Quizzes.Remove(quiz);
        await _context.SaveChangesAsync();
        
        return true;
    }

    public async Task<List<QuizDto>> CheckAnswersAsync(int chapterId, Dictionary<int, string> userAnswers)
    {
        var quizzes = await _context.Quizzes
            .Include(q => q.Chapter)
            .Where(q => q.ChapterId == chapterId)
            .ToListAsync();

        if (!quizzes.Any())
        {
            return new List<QuizDto>();
        }

        var results = new List<QuizDto>();

        foreach (var quiz in quizzes)
        {
            userAnswers.TryGetValue(quiz.QuizId, out string? userAnswer);
            bool isCorrect = string.Equals(quiz.CorrectAnswer, userAnswer, StringComparison.OrdinalIgnoreCase);

            results.Add(new QuizDto
            {
                QuizId = quiz.QuizId,
                ChapterId = quiz.ChapterId,
                ChapterTitle = quiz.Chapter.Title,
                Questions = quiz.Question,
                CorrectAnswers = isCorrect ? userAnswer ?? "" : quiz.CorrectAnswer,
                Badges = isCorrect ? quiz.Badges : null
            });
        }

        return results;
    }
}