using IA.Domain;

namespace IA.BL;

public interface IForumManager
{
    public ForumQuestion GetForumQuestion(int id);
    public ForumAnswer GetForumAnswer(int id);
    public ForumQuestion GetForumQuestionWithAnswers(int? id);
    public IEnumerable<ForumQuestion> GetAllForumQuestionsWithAnswer();
    public void AddForumQuestion(ForumQuestion forumQuestion);
    public void AddForumQuestion(string author, string questionTitle, string questionContent);
    void AddAnswerToQuestion(string author, string content, int forumQuestionId);
    void AddAnswerToAnswer(string author, string content, int forumAnswerId);
    void DeleteForumQuestion(int forumQuestionId);
    void DeleteForumAnswer(int forumAnswerId);
}