using System.Text.RegularExpressions;
namespace ChatClientWpf
{
 public static class Markdown
 {
 // minimal markdown to HTML (bold, italics, links, line breaks, emojis replacement)
 public static string ToHtml(string input)
 {
 if (string.IsNullOrEmpty(input)) return string.Empty;
 string html = System.Net.WebUtility.HtmlEncode(input);
 // links [text](url)
 html = Regex.Replace(html, @"\[(.*?)\]\((https?://[^\s]+)\)", "<a href='$2' target='_blank'>$1</a>");
 // bold **text**
 html = Regex.Replace(html, @"\*\*(.*?)\*\*", "<strong>$1</strong>");
 // italics *text*
 html = Regex.Replace(html, @"(?<!\*)\*(?!\*)(.*?)\*(?<!\*)", "<em>$1</em>");
 // simple emoji replacements
 html = html.Replace(":smile:", "??").Replace(":thumbsup:", "??").Replace(":heart:", "??");
 // newlines
 html = html.Replace("\r\n", "<br/>").Replace("\n", "<br/>");
 return $"<html><body style='font-family:Segoe UI;font-size:13px'>{html}</body></html>";
 }
 }
}
