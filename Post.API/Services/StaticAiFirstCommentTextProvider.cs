using Post.BLL.Services;

namespace Post.API.Services;

/// <summary>Заглушка AI: пізніше замінити викликом AI-мікросервісу.</summary>
public sealed class StaticAiFirstCommentTextProvider : IAiFirstCommentTextProvider
{
    public Task<string> GetFirstCommentTextAsync(string postDescription, CancellationToken ct = default)
    {
        var hint = string.IsNullOrWhiteSpace(postDescription)
            ? ""
            : $" Контекст: «{postDescription.Trim()}».";
        return Task.FromResult(
            "[AI-Асистент] Попередній аналіз (демо): перевірте колір і форму уражених ділянок, вологість листя та наявність спор." +
            hint +
            " Після збору даних модель зможе уточнити діагноз.");
    }
}
