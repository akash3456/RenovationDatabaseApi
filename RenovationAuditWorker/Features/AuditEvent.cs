using PortableCode.Models;
using Newtonsoft.Json;

namespace RenovationAuditWorker.Features
{
    public sealed class AuditEvent(
        HttpClient httpClient,
        ILogger<AuditEvent> logger)
    {
        public async Task<bool> ExecuteAsync(
            EventModel eventToAudit, string Status,
            CancellationToken token)
        {
            var auditEvent = new AuditEventModel
            {
                EventId = eventToAudit.Id,
                EventName = eventToAudit.Keys.ContainsKey("eventName") ? eventToAudit.Keys["eventName"] : eventToAudit.Name,
                DateStarted = eventToAudit.DateStarted,
                DateUpdated = eventToAudit.DateUpdated,
                Status = Enum.Parse<AuditEnum>(Status).ToString("G"),
                ErrorMessage = eventToAudit.Keys.ContainsKey("errorMessage") ? eventToAudit.Keys["errorMessage"] : null,
            };

            var commandModel = new CommandModel 
            {            
                 Name = CommandName.AddAuditEventCommandHandler,
                 Keys = new Dictionary<string, string>
                 {
                     {"auditId", Guid.NewGuid().ToString() },
                     {"eventId", auditEvent.EventId.ToString() },
                     {"status", auditEvent.Status },
                     {"eventName",auditEvent.ErrorMessage == null ? auditEvent.EventName : auditEvent.ErrorMessage },
                     {"dateStarted", auditEvent.DateStarted.ToString() },
                     {"dateUpdated", auditEvent.DateUpdated.ToString() ?? "" },
                     {"errorMessage", auditEvent.ErrorMessage ?? string.Empty }
                 }
            };

            var content = JsonConvert.SerializeObject(commandModel);
            var httpContent = new StringContent(content, new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"));
            var sendAsync = await httpClient.SendAsync(new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                Content = httpContent
            }, token);
            sendAsync.EnsureSuccessStatusCode();
            return sendAsync.IsSuccessStatusCode;
        }

    }
}
