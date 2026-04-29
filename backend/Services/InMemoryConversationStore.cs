using System.Collections.Concurrent;
using GenUI.Api.Models;

namespace GenUI.Api.Services;

public sealed class InMemoryConversationStore : IConversationStore
{
    private readonly ConcurrentDictionary<string, List<ConversationMessage>> _store = new();

    public IReadOnlyList<ConversationMessage> GetMessages(string sessionId)
    {
        if (_store.TryGetValue(sessionId, out var messages))
        {
            return messages.ToList();
        }

        return [];
    }

    public void AppendMessage(string sessionId, ConversationMessage message)
    {
        var list = _store.GetOrAdd(sessionId, _ => []);
        lock (list)
        {
            list.Add(message);
        }
    }
}
