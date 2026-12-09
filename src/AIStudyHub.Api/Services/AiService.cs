using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AIStudyHub.Api.DTOs;

namespace AIStudyHub.Api.Services;

public interface IAiService
{
    Task<AiOutput> AskAsync(AiInput input, CancellationToken ct);
}

public class AiService(HttpClient http, IConfiguration cfg, ILogger<AiService> log) : IAiService
{
    public async Task<AiOutput> AskAsync(AiInput x, CancellationToken ct)
    {
        var action = (x.Action ?? "").Trim().ToLowerInvariant();
        if (!new[] { "ask", "summarize", "quiz", "explain" }.Contains(action))
            throw new ArgumentException("Action phải là ask, summarize, quiz hoặc explain.");
        if (string.IsNullOrWhiteSpace(x.Prompt) || x.Prompt.Length > 4000)
            throw new ArgumentException("Prompt phải từ 1 đến 4000 ký tự.");

        var context = (x.LessonContext ?? "").Trim();
        if (context.Length > 12000) context = context[..12000];

        var apiKey = cfg["Ai:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            return BuildOfflineAnswer(action, x.Prompt.Trim(), context);

        var instruction = action switch
        {
            "summarize" => "Tóm tắt nội dung bằng tiếng Việt, có tiêu đề và gạch đầu dòng.",
            "quiz" => "Tạo 5 câu trắc nghiệm. Chỉ trả JSON array gồm question, options (4 lựa chọn), correctIndex (0-3), explanation.",
            "explain" => "Giải thích khái niệm bằng tiếng Việt với ví dụ dễ hiểu.",
            _ => "Trả lời câu hỏi dựa trên bài học, nêu rõ nếu ngữ cảnh không đủ thông tin."
        };
        var body = new
        {
            model = cfg["Ai:Model"] ?? "gpt-4o-mini",
            max_tokens = cfg.GetValue("Ai:MaxTokens", 900),
            messages = new[]
            {
                new { role = "system", content = "Bạn là trợ giảng AI tiếng Việt. " + instruction + " Ngữ cảnh bài học: " + context },
                new { role = "user", content = x.Prompt }
            }
        };
        var baseUrl = cfg["Ai:BaseUrl"] ?? "https://api.openai.com/v1/";
        using var req = new HttpRequestMessage(HttpMethod.Post,
            new Uri(new Uri(baseUrl.EndsWith('/') ? baseUrl : baseUrl + "/"), "chat/completions"));
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        req.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        using var res = await http.SendAsync(req, ct);
        var raw = await res.Content.ReadAsStringAsync(ct);
        if (!res.IsSuccessStatusCode)
        {
            log.LogWarning("AI provider error {Status}: {Body}", (int)res.StatusCode, raw.Length > 500 ? raw[..500] : raw);
            throw new InvalidOperationException("Dịch vụ AI trả lỗi. Kiểm tra API key, model và hạn mức tài khoản.");
        }

        using var doc = JsonDocument.Parse(raw);
        var answer = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";
        IReadOnlyList<QuizQuestion>? quiz = null;
        if (action == "quiz")
        {
            var clean = answer.Trim();
            if (clean.StartsWith("```"))
                clean = clean.Replace("```json", "").Replace("```", "").Trim();
            try
            {
                quiz = JsonSerializer.Deserialize<List<QuizQuestion>>(clean,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (quiz == null || quiz.Count == 0 || quiz.Any(q => q.Options == null || q.Options.Count != 4 || q.CorrectIndex < 0 || q.CorrectIndex > 3))
                    throw new JsonException();
            }
            catch (JsonException)
            {
                throw new InvalidOperationException("AI trả về JSON trắc nghiệm không đúng cấu trúc. Hãy thử lại.");
            }
        }
        return new AiOutput(action, answer, quiz, Math.Max(1, answer.Length / 4));
    }

    private static AiOutput BuildOfflineAnswer(string action, string prompt, string context)
    {
        var source = string.IsNullOrWhiteSpace(context) ? prompt : context;
        var sentences = System.Text.RegularExpressions.Regex.Split(source, @"(?<=[.!?。])\s+")
            .Select(s => s.Trim()).Where(s => s.Length > 12).Take(30).ToList();

        if (action == "quiz")
        {
            var facts = sentences.Count >= 4 ? sentences : new List<string>
            {
                "HTML dùng để xây dựng cấu trúc nội dung của trang web.",
                "CSS dùng để định dạng giao diện và bố cục trang web.",
                "JavaScript giúp trang web có thể tương tác với người dùng.",
                "Cơ sở dữ liệu dùng để lưu trữ và quản lý dữ liệu có tổ chức.",
                "Lập trình hướng đối tượng tổ chức chương trình bằng lớp và đối tượng."
            };
            var questions = new List<QuizQuestion>();
            for (var i = 0; i < Math.Min(5, facts.Count); i++)
            {
                var answer = facts[i];
                var distractors = facts.Where((_, index) => index != i).Take(3).ToList();
                while (distractors.Count < 3) distractors.Add("Đây không phải nội dung được nêu trong tài liệu.");
                var options = new List<string> { answer, distractors[0], distractors[1], distractors[2] };
                var rotate = i % 4;
                options = options.Skip(rotate).Concat(options.Take(rotate)).ToList();
                questions.Add(new QuizQuestion("Nội dung nào đúng theo tài liệu học tập?", options, options.IndexOf(answer),
                    "Đáp án được trích từ nội dung ngữ cảnh: " + answer));
            }
            return new AiOutput(action, "Đã tạo bộ câu hỏi ở chế độ AI ngoại tuyến. Câu hỏi được tạo từ nội dung bạn cung cấp.", questions, 0);
        }

        if (action == "summarize")
        {
            var summary = sentences.Count == 0
                ? "Chưa có đủ nội dung để tóm tắt. Hãy dán nội dung bài học vào ô Ngữ cảnh."
                : "TÓM TẮT NỘI DUNG\n\n" + string.Join("\n", sentences.Take(6).Select((s, i) => $"{i + 1}. {s}"));
            return new AiOutput(action, summary + "\n\n[Chế độ ngoại tuyến: đây là phần rút gọn từ văn bản đầu vào, chưa sử dụng mô hình AI trực tuyến.]", null, 0);
        }

        if (action == "explain")
        {
            var text = string.IsNullOrWhiteSpace(context)
                ? "Bạn hãy nhập khái niệm hoặc dán nội dung bài học để trợ lý giải thích chính xác hơn. Hiện tại hệ thống đang chạy chế độ ngoại tuyến."
                : "GIẢI THÍCH DỰA TRÊN TÀI LIỆU\n\n" + string.Join("\n", sentences.Take(5)) +
                  "\n\nHãy chú ý các thuật ngữ chính, xác định mục đích của từng khái niệm và thử áp dụng chúng vào một ví dụ nhỏ.";
            return new AiOutput(action, text + "\n\n[Chế độ ngoại tuyến]", null, 0);
        }

        var answerText = string.IsNullOrWhiteSpace(context)
            ? "Tôi đang chạy ở chế độ ngoại tuyến nên chưa thể tra cứu kiến thức bên ngoài. Hãy dán nội dung bài học vào ô Ngữ cảnh, sau đó đặt câu hỏi cụ thể để tôi hỗ trợ dựa trên tài liệu đó."
            : "Tôi có thể hỗ trợ dựa trên phần tài liệu bạn cung cấp. Nội dung liên quan:\n\n" +
              string.Join("\n", sentences.Where(s => prompt.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                  .Any(w => w.Length > 3 && s.Contains(w, StringComparison.OrdinalIgnoreCase))).Take(5)) +
              "\n\nNếu chưa thấy đoạn phù hợp, hãy hỏi cụ thể hơn hoặc chuyển sang chế độ AI trực tuyến bằng cách cấu hình Ai__ApiKey.";
        return new AiOutput(action, answerText + "\n\n[Chế độ ngoại tuyến]", null, 0);
    }
}
