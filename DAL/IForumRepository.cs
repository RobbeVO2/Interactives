using IA.Domain;

namespace IA.DAL;

public interface IForumRepository
{
    public ForumQuestion ReadForumQuestion(int id);
    public ForumAnswer ReadForumAnswer(int id);
    ForumAnswer ReadForumAnswerWithAnswers(int id);
    public IEnumerable<ForumQuestion> ReadAllForumQuestionsWithAnswers();
    public void CreateForumQuestion(ForumQuestion forumQuestion);
    void CreateForumAnswer(ForumAnswer forumAnswer);

    void DeleteForumQuestion(int forumQuestionId);
    void DeleteForumAnswer(int forumAnswerId);
}