using AI.BLL.DTO;

namespace AI.BLL.Services;

/// <summary>
/// Демо-реалізація: аналіз опису за ключовими словами.
/// У реальній системі замінюється на виклик моделі ML (наприклад, ONNX / Hugging Face).
/// </summary>
public sealed class HeuristicDiagnosisService : IDiagnosisService
{
    private static readonly (string[] Keywords, string Label, double Confidence, string Severity, string[] Checklist)[] Rules =
    {
        (new[] { "іржа", "рж", "rust", "помаранчев", "іржавий" },
            "Бура іржа (Puccinia spp.)", 0.78, "high",
            new[]
            {
                "Перевірити верхню і нижню сторону листка на пустули.",
                "Оцінити ураження прапорцевого листка (критичний для врожайності).",
                "Зіставити з фазою розвитку та прогнозом погоди (вологість > 95 %)."
            }),
        (new[] { "борошниста", "powdery", "білий наліт", "борошно" },
            "Борошниста роса (Erysiphe graminis)", 0.74, "medium",
            new[]
            {
                "Переконатись у наявності білого «борошноподібного» міцелію.",
                "Оцінити щільність посіву та аерацію.",
                "Перевірити нижні яруси — характерна висхідна динаміка."
            }),
        (new[] { "септоріо", "septor", "плям" },
            "Септоріоз листя (Septoria tritici)", 0.70, "medium",
            new[]
            {
                "Шукати довгасті некротичні плями з темними пікнідами.",
                "Зіставити з кількістю опадів за останні 2 тижні.",
                "Врахувати попередник (пшениця після пшениці — ризик вище)."
            }),
        (new[] { "фітофтор", "late blight", "phytophthora", "темн плям", "мокр гниль" },
            "Фітофтороз (Phytophthora infestans)", 0.72, "high",
            new[]
            {
                "Перевірити наявність сіро-білого нальоту з нижнього боку листка.",
                "Оцінити швидкість поширення — фітофтороз прогресує за 24–48 год.",
                "Перевірити стебла і бульби/плоди."
            }),
        (new[] { "попелиц", "aphid", "липк" },
            "Попелиці (Aphidoidea)", 0.65, "medium",
            new[]
            {
                "Оглянути нижню сторону молодого листка і колос.",
                "Оцінити щільність колоній (>10 на стебло — поріг шкідливості).",
                "Перевірити наявність ентомофагів (сонечка, золотоочки)."
            }),
        (new[] { "пожовт", "хлороз", "yellow", "blight" },
            "Хлороз / живильний дефіцит", 0.58, "low",
            new[]
            {
                "Перевірити рН ґрунту та доступність азоту/заліза.",
                "Зіставити зі схемою поливу і водозабезпеченням.",
                "Провести експрес-аналіз листка (N-тестер)."
            }),
        (new[] { "посух", "в’януть", "в'януть", "сухо", "зморщ" },
            "Водний стрес / посуха", 0.60, "medium",
            new[]
            {
                "Перевірити вологість у кореневому шарі (0–30 см).",
                "Оцінити температурний стрес і швидкість випаровування.",
                "Скоригувати графік зрошення."
            })
    };

    public Task<DiagnoseResponse> DiagnoseAsync(DiagnoseRequest request, CancellationToken ct = default)
    {
        var description = (request.Description ?? string.Empty).ToLowerInvariant();
        foreach (var (keywords, label, confidence, severity, checklist) in Rules)
        {
            if (keywords.Any(k => description.Contains(k)))
            {
                return Task.FromResult(BuildResponse(label, confidence, severity, checklist, description));
            }
        }

        return Task.FromResult(BuildResponse(
            "Невизначена проблема — потрібна оцінка агронома",
            0.35,
            "unknown",
            new[]
            {
                "Зробіть фото ураженого листка з різних ракурсів і в різному освітленні.",
                "Додайте опис фази розвитку й останніх погодних умов.",
                "Дочекайтесь коментарів експертів — трьох підтверджень достатньо для Verified."
            },
            description));
    }

    private static DiagnoseResponse BuildResponse(
        string label,
        double confidence,
        string severity,
        IReadOnlyList<string> checklist,
        string descriptionLower)
    {
        var hint = string.IsNullOrWhiteSpace(descriptionLower) ? string.Empty : $" Контекст: «{descriptionLower.Trim()}».";
        var comment =
            $"[AI-Асистент] Попередній діагноз: {label}. " +
            $"Оцінка впевненості: {confidence * 100:0}%." +
            hint +
            " Це чернетка — остаточне рішення за експертом.";

        return new DiagnoseResponse
        {
            Label = label,
            Confidence = confidence,
            Severity = severity,
            Checklist = checklist,
            Comment = comment
        };
    }
}
