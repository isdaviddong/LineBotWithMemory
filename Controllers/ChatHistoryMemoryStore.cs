using Microsoft.Extensions.Caching.Memory;
using Microsoft.SemanticKernel.ChatCompletion;

public interface IChatHistoryStore
{
    ChatHistory GetOrCreate(string userId);
    void AppendUser(string userId, string text);
    void AppendAssistant(string userId, string text);
    void Reset(string userId);
}

public class ChatHistoryMemoryStore : IChatHistoryStore
{
    private readonly IMemoryCache _cache;
    private readonly MemoryCacheEntryOptions _opts;
    private const int MaxMessagesPerUser = 24; // 避免 token 暴衝：只留最近 24 則

    public ChatHistoryMemoryStore(IMemoryCache cache)
    {
        _cache = cache;
        _opts = new MemoryCacheEntryOptions()
            .SetSlidingExpiration(TimeSpan.FromMinutes(30)) // 30 分鐘無互動就回收
            .SetAbsoluteExpiration(TimeSpan.FromHours(6));  // 最長存活 6 小時
    }

    public ChatHistory GetOrCreate(string userId)
    {
        return _cache.GetOrCreate(userId, _ =>
        {
            _.SetOptions(_opts);
            return new ChatHistory();
        })!;
    }

    public void AppendUser(string userId, string text)
    {
        var h = GetOrCreate(userId);
        h.AddUserMessage(text);
        Trim(h);
    }

    public void AppendAssistant(string userId, string text)
    {
        var h = GetOrCreate(userId);
        h.AddAssistantMessage(text);
        Trim(h);
    }

    public void Reset(string userId) => _cache.Remove(userId);

    private static void Trim(ChatHistory h)
    {
        // 簡單「只留最新 N 則」的策略
        if (h.Count > MaxMessagesPerUser)
        {
            // ChatHistory 支援索引迭代；這裡示意把舊的刪掉，只留尾端 N 則
            var tail = h.Skip(Math.Max(0, h.Count - MaxMessagesPerUser)).ToList();
            h.Clear();
            foreach (var m in tail) h.Add(m);
        }
    }
}
