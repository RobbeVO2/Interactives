using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface IQuestionManager
{
    Question GetQuestion(int id);


    Question AddQuestion(Question question, Subtheme subtheme);


    void DeleteQuestion(int id);


    Question GetQuestionWithSubThemeAndFlowAndSession(int id);

    // ReSharper disable once UnusedMethodReturnValue.Global
    Question LinkImageToQuestion(string fileName, int questionId);
}