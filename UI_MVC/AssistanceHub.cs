using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace UI_MVC
{
    public class AssistanceHub : Hub
    {
        private readonly ISessionManager _sessionManager;
        private UnitOfWork _uow;

        public AssistanceHub(ISessionManager sessionManager, UnitOfWork unitOfWork)
        {
            _sessionManager = sessionManager;
            _uow = unitOfWork;
        }

        public override async Task OnConnectedAsync()
        {
            var sessionId = Context.GetHttpContext().Request.Query["sessionId"];
            if (!string.IsNullOrEmpty(sessionId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, sessionId);
            }

            await base.OnConnectedAsync();
        }
        
        

        public async Task RequestSubThemeChange(string sessionId, string url)
        {
            
            await Clients.Group(sessionId).SendAsync("ReceiveSubThemeChange", url);
            
        }

        public async Task RequestRedirectToProjectIndex(string sessionId, string url)
        {
            if (int.TryParse(sessionId, out int parsedSessionId))
            {
                _uow.StartTransaction();
                _sessionManager.ChangeSessionEndDate(parsedSessionId);
                _uow.Commit();

                await Clients.Group(sessionId).SendAsync("ReceiveRedirectProjectIndex", url);
            }
            else
            {
                Console.WriteLine("Failed to parse sessionId to an integer.");
            }
        }

        public async Task RequestRedirectToFlowIndex(string sessionId, string url)
        {
            if (int.TryParse(sessionId, out int parsedSessionId))
            {
                _uow.StartTransaction();
                _sessionManager.ChangeSessionEndDate(parsedSessionId);
                _uow.Commit();

                await Clients.Group(sessionId).SendAsync("ReceiveRedirectToFlowIndex", url);
            }
            else
            {
                Console.WriteLine("Failed to parse sessionId to an integer.");
            }
        }
        
        public async Task BroadcastCurrentQuestionDetails(string sessionId, string questionId, string questionContent)
        {
            
            await Clients.Group(sessionId).SendAsync("ReceiveCurrentQuestionDetails", questionId, questionContent);
        }
        
        public async Task PauseFlow(string sessionId)
        {
            await Clients.Group(sessionId).SendAsync("ReceivePauseFlow");
        }
        
        
        public async Task SkipQuestion(string sessionId)
        {
            await Clients.Group(sessionId).SendAsync("ReceiveSkipQuestion");
        }
        
        public async Task SubmitQuestion(string sessionId)
        {
            await Clients.Group(sessionId).SendAsync("ReceiveSubmitQuestion");
        }



        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var sessionId = Context.GetHttpContext().Request.Query["sessionId"];
            if (!string.IsNullOrEmpty(sessionId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, sessionId);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
