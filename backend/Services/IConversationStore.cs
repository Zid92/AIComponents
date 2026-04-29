using GenUI.Api.Models;

namespace GenUI.Api.Services;

public interface IConversationStore
{
    IReadOnlyList<ConversationMessage> GetMessages(string sessionId);
    void AppendMessage(string sessionId, ConversationMessage message);
}
