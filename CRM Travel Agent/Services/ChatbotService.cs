using CRM_Travel_Agent.Models;
using CRM_Travel_Agent.Data;
using Microsoft.EntityFrameworkCore;

namespace CRM_Travel_Agent.Services
{
    public interface IChatbotService
    {
        Task<string> GetSuggestedResponseAsync(string query, int? departmentId = null);
        Task<ChatbotKnowledgeBase> AddKnowledgeAsync(ChatbotKnowledgeBase knowledge);
        Task<List<ChatbotKnowledgeBase>> GetKnowledgeBaseAsync(int? departmentId = null);
        Task<bool> UpdateKnowledgeAsync(ChatbotKnowledgeBase knowledge);
        Task<bool> DeleteKnowledgeAsync(int id);
    }

    public class ChatbotService : IChatbotService
    {
        private readonly ApplicationDbContext _context;

        public ChatbotService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GetSuggestedResponseAsync(string query, int? departmentId = null)
        {
            try
            {
                // Simple keyword-based matching
                var knowledgeQuery = _context.ChatbotKnowledgeBase
                    .Where(kb => kb.IsActive);

                if (departmentId.HasValue)
                {
                    knowledgeQuery = knowledgeQuery.Where(kb => 
                        kb.DepartmentId == departmentId || kb.DepartmentId == null);
                }

                var knowledgeBase = await knowledgeQuery.ToListAsync();

                // Find best match
                var bestMatch = knowledgeBase
                    .Select(kb => new
                    {
                        Knowledge = kb,
                        Score = CalculateSimilarity(query, kb.Question)
                    })
                    .OrderByDescending(x => x.Score)
                    .FirstOrDefault();

                if (bestMatch != null && bestMatch.Score > 0.3) // Threshold
                {
                    return bestMatch.Knowledge.Answer;
                }

                return "I'm sorry, I couldn't find a relevant answer. A support agent will assist you shortly.";
            }
            catch (Exception)
            {
                return "An error occurred while processing your request.";
            }
        }

        public async Task<ChatbotKnowledgeBase> AddKnowledgeAsync(ChatbotKnowledgeBase knowledge)
        {
            knowledge.CreatedAt = DateTime.UtcNow;
            _context.ChatbotKnowledgeBase.Add(knowledge);
            await _context.SaveChangesAsync();
            return knowledge;
        }

        public async Task<List<ChatbotKnowledgeBase>> GetKnowledgeBaseAsync(int? departmentId = null)
        {
            var query = _context.ChatbotKnowledgeBase
                .Where(kb => kb.IsActive);

            if (departmentId.HasValue)
            {
                query = query.Where(kb => kb.DepartmentId == departmentId);
            }

            return await query
                .OrderBy(kb => kb.Category)
                .ThenBy(kb => kb.Question)
                .ToListAsync();
        }

        public async Task<bool> UpdateKnowledgeAsync(ChatbotKnowledgeBase knowledge)
        {
            knowledge.UpdatedAt = DateTime.UtcNow;
            _context.ChatbotKnowledgeBase.Update(knowledge);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteKnowledgeAsync(int id)
        {
            var knowledge = await _context.ChatbotKnowledgeBase.FindAsync(id);
            if (knowledge == null) return false;

            knowledge.IsActive = false;
            knowledge.UpdatedAt = DateTime.UtcNow;
            return await _context.SaveChangesAsync() > 0;
        }

        private double CalculateSimilarity(string query, string question)
        {
            // Simple word-based similarity calculation
            var queryWords = query.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var questionWords = question.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var matchingWords = queryWords.Intersect(questionWords).Count();
            var totalWords = queryWords.Union(questionWords).Count();

            return totalWords > 0 ? (double)matchingWords / totalWords : 0;
        }
    }
}
