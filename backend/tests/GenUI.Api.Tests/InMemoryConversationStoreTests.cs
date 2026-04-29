using GenUI.Api.Models;
using GenUI.Api.Services;
using Xunit;

namespace GenUI.Api.Tests;

public sealed class InMemoryConversationStoreTests
{
    [Fact]
    public void AppendsAndReturnsConversationMessages()
    {
        var store = new InMemoryConversationStore();
        const string sessionId = "test-session";

        store.AppendMessage(sessionId, new ConversationMessage { Role = "user", Content = "hello" });
        store.AppendMessage(sessionId, new ConversationMessage { Role = "assistant", Content = "<button>ok</button>" });

        var messages = store.GetMessages(sessionId);

        Assert.Equal(2, messages.Count);
        Assert.Equal("user", messages[0].Role);
        Assert.Equal("assistant", messages[1].Role);
    }
}
