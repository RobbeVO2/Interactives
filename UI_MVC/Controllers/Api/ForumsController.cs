using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForumsController : ControllerBase
    {
        private readonly IForumManager _forumManager;
        private readonly UnitOfWork _uow;

        public ForumsController(IForumManager forumManager, UnitOfWork uow)
        {
            _forumManager = forumManager;
            _uow = uow;
        }

        [HttpPost("LikeForumQuestion")]
        public IActionResult LikeForumQuestion([FromBody] int forumQuestionId)
        {
            var forumQuestion = _forumManager.GetForumQuestion(forumQuestionId);
            if (forumQuestion == null)
            {
                return NotFound();
            }

            _uow.StartTransaction();
            forumQuestion.Likes++;

            if (forumQuestion.Dislikes > 0) // decrement dislikes if already disliked
            {
                forumQuestion.Dislikes--;
            }

            _uow.Commit();

            return Ok(new { Likes = forumQuestion.Likes, Dislikes = forumQuestion.Dislikes });
        }

        [HttpPost("DislikeForumQuestion")]
        public IActionResult DislikeForumQuestion([FromBody] int forumQuestionId)
        {
            var forumQuestion = _forumManager.GetForumQuestion(forumQuestionId);
            if (forumQuestion == null)
            {
                return NotFound();
            }

            _uow.StartTransaction();
            forumQuestion.Dislikes++;

            if (forumQuestion.Likes > 0) // decrement likes if already liked
            {
                forumQuestion.Likes--;
            }

            _uow.Commit();

            return Ok(new { Likes = forumQuestion.Likes, Dislikes = forumQuestion.Dislikes });
        }

        [HttpPost("LikeForumAnswer")]
        public IActionResult LikeForumAnswer([FromBody] int forumAnswerId)
        {
            var forumAnswer = _forumManager.GetForumAnswer(forumAnswerId);
            if (forumAnswer == null)
            {
                return NotFound();
            }

            _uow.StartTransaction();
            forumAnswer.Likes++;

            if (forumAnswer.Dislikes > 0) // decrement dislikes if already disliked
            {
                forumAnswer.Dislikes--;
            }

            _uow.Commit();

            return Ok(new { Likes = forumAnswer.Likes, Dislikes = forumAnswer.Dislikes });
        }

        [HttpPost("DislikeForumAnswer")]
        public IActionResult DislikeForumAnswer([FromBody] int forumAnswerId)
        {
            var forumAnswer = _forumManager.GetForumAnswer(forumAnswerId);
            if (forumAnswer == null)
            {
                return NotFound();
            }

            _uow.StartTransaction();
            forumAnswer.Dislikes++;

            if (forumAnswer.Likes > 0) // decrement likes if already liked
            {
                forumAnswer.Likes--;
            }

            _uow.Commit();

            return Ok(new { Likes = forumAnswer.Likes, Dislikes = forumAnswer.Dislikes });
        }

        [HttpDelete("DeleteForumQuestion")]
        public IActionResult DeleteForumQuestion([FromBody] int forumQuestionId)
        {
            var forumQuestion = _forumManager.GetForumQuestion(forumQuestionId);

            if (forumQuestion == null)
            {
                return NotFound();
            }

            _uow.StartTransaction();
            _forumManager.DeleteForumQuestion(forumQuestionId);
            _uow.Commit();

            return Ok();
        }

        [HttpDelete("DeleteForumAnswer")]
        public IActionResult DeleteForumAnswer([FromBody] int forumAnswerId)
        {
            var forumAnswer = _forumManager.GetForumAnswer(forumAnswerId);
            if (forumAnswer == null)
            {
                return NotFound();
            }

            _uow.StartTransaction();
            _forumManager.DeleteForumAnswer(forumAnswerId);
            _uow.Commit();

            return Ok();
        }
    }
}