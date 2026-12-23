using System.Text.RegularExpressions;

namespace AutoDictionaries.Helpers
{
	public class FindStaticContentHelper
	{
		private static readonly Regex ControlStructuresRegex = new(
			@"(?:@)?(?:if|for|foreach|while|switch|RenderSection)\s*\((?>[^()]+|\((?<Depth>)|\)(?<-Depth>))*(?(Depth)(?!))\)",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex DirectivesRegex = new(
			@"@(?:inherits|using|inject|model|addTagHelper|removeTagHelper|namespace|page)\s+[^\r\n]*",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex AwaitRegex = new(
			@"@await\s+[^<\r\n]+",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex RazorInlineExpressionsRegex = new(
			@"@\((?>[^()]+|\((?<Depth>)|\)(?<-Depth>))*(?(Depth)(?!))\)",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex ObjectInitializersRegex = new(
			@"\bnew\s+\w+(?:\.\w+)*\s*\{(?>[^{}]+|\{(?<Depth>)|\}(?<-Depth>))*(?(Depth)(?!))\}",
			RegexOptions.Singleline | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex HtmlHelpersRegex = new(
			@"@Html\.[a-zA-Z_][a-zA-Z0-9_]*\s*\((?>[^()]+|\((?<Depth>)|\)(?<-Depth>))*(?(Depth)(?!))\)",
			RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant);

		private static readonly Regex RazorPropertiesRegex = new(
			@"@[a-zA-Z_][a-zA-Z0-9_]*(?:\.(?:[a-zA-Z_][a-zA-Z0-9_]*)(?:\([^)]*\))?|\[(?:""[^""]*""|'[^']*')\])*",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex ExplicitExpressionRegex = new(
			@"@:",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex ScriptTagRegex = new(
			@"<script[^>]*>.*?</script>",
			RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex StyleTagRegex = new(
			@"<style[^>]*>.*?</style>",
			RegexOptions.Singleline | RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex HtmlCommentRegex = new(
			@"<!--.*?-->",
			RegexOptions.Singleline | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex TextBetweenTagsRegex = new(
				@">([^<]+)<",
				RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex TranslatableAttributesRegex = new(
			@"\b(alt|title|placeholder|value|aria-label)\s*=\s*(['""])(.*?)\2",
			RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		// From the "<" of a tag up to, but not including, its closing ">"
		private static readonly Regex TagRegex = new(
			@"\G</?(?<name>[a-zA-Z][\w.:-]*)(?:[^""'>]|""[^""]*""|'[^']*')*",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex VoidElementRegex = new(
			@"^(area|base|br|col|embed|hr|img|input|link|meta|source|track|wbr)$",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		// ProcessText regexes
		private static readonly Regex EncodedEntityRegex = new(
			@"&[^;&]+;",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex TrimStartEndRegex = new(
			@"^(?:\s*\d+(?:[.,]\d+)?%?\s+|\s*(?:\?)?\.[a-zA-Z_][a-zA-Z0-9_]*\s*|[\s,;:!?\-()'""]+)|[\s()'.:-]+$",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex NonWordCharsRegex = new(
			@"\W",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex NumericOrDateTimeOnlyRegex = new(
			@"^\s*(?:[+-]?\d+(?:[.,]\d+)?%?|[+-]?\d{1,2}:\d{2}(?::\d{2})?(?:\s?(?:AM|PM|am|pm))?|\d{4}-\d{2}-\d{2})\s*$",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex HtmlEntityRegex = new(
			@"^&\w+;$",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex CSharpOperatorsRegex = new(
			@"(&&|\|\||=>|==|!=|<=|>=|\.HasValue\s*\(|\.Value(?:\s*(?:<[^>]+>)?\s*\()?)",
			RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex CodePatternsRegex = new(
			@"^[@({}>]|(new\s{|case\s\""|default:|break;)|[;{}]|[=\""']$",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex DomainNameRegex = new(
			@"^[a-zA-Z0-9][a-zA-Z0-9-]*(\.[a-zA-Z0-9][a-zA-Z0-9-]*)+$",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex EmailRegex = new(
			@"\b[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}\b",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex CodeKeywordsRegex = new(
			@"\b(var|const|let|function|return|null|true|false|undefined)\b",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex UrlPatternRegex = new(
			@"^https?://|^/|^#|^\.\./",
			RegexOptions.Compiled | RegexOptions.CultureInvariant);

		private static readonly Regex FileExtensionRegex = new(
			@"\.(cshtml|css|js|json|xml|html|png|jpg|gif|svg|ico)$",
			RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		public static List<string> ExtractStaticContent(string viewContent) => FindStaticContent(viewContent).Select(x => x.Content.Text).ToList();

		public static void ExtractTextBetweenTags(string content, List<string> results) => results.AddRange(FindTextBetweenTags(new SourceText(content)).Select(x => x.Content.Text));

		internal static string ReplaceStaticContent(string viewContent, string staticContent, string dictionaryKey)
		{
			var replaceable = FindStaticContent(viewContent)
				.Where(x => x.IsMarkup && x.Content.Text == staticContent && x.Content.IsUnbroken)
				.OrderByDescending(x => x.Content.Start);

			foreach (var (content, _) in replaceable)
			{
				var insert = $"Umbraco.GetDictionaryValue(\"{dictionaryKey}\")";
				var after = viewContent[content.End..];

				// Razor reads a "(" right after the call as part of it, and a letter or digit right before the @ as an email address
				var needsParentheses = after.StartsWith('(') || (content.Start > 0 && char.IsLetterOrDigit(viewContent[content.Start - 1]));
				insert = needsParentheses ? $"@({insert})" : $"@{insert}";

				viewContent = viewContent[..content.Start] + insert + after;
			}

			return viewContent;
		}

		private static IEnumerable<(SourceText Content, bool IsMarkup)> FindStaticContent(string viewContent)
		{
			var cleanedContent = RemoveRazorCode(new SourceText(viewContent));

			return FindTextBetweenTags(cleanedContent).Concat(FindTranslatableAttributes(cleanedContent));
		}

		private static IEnumerable<(SourceText Content, bool IsMarkup)> FindTextBetweenTags(SourceText content)
		{
			foreach (Match match in TextBetweenTagsRegex.Matches(content.Text))
			{
				var text = ProcessText(content.Slice(match.Groups[1].Index, match.Groups[1].Length));
				if (text != null)
					yield return (text, IsInsideTag(content.Text, match.Index) && !IsCSharp(content.Text, match.Index + match.Length - 1));
			}
		}

		private static IEnumerable<(SourceText Content, bool IsMarkup)> FindTranslatableAttributes(SourceText content)
		{
			foreach (Match match in TranslatableAttributesRegex.Matches(content.Text))
			{
				if (ContainsRazorOrCode(match.Groups[3].Value))
					continue;

				var text = ProcessText(content.Slice(match.Groups[3].Index, match.Groups[3].Length));
				if (text != null)
					yield return (text, IsInsideTag(content.Text, match.Index));
			}
		}

		// C# in a code block can look like markup: ViewBag.Title = "Home", List<string> items = new List<string>()
		private static bool IsInsideTag(string content, int index)
		{
			var tagStart = content.LastIndexOf('<', index);
			if (tagStart < 0 || IsCSharp(content, tagStart))
				return false;

			var tag = TagRegex.Match(content, tagStart);
			return tag.Success && tag.Index + tag.Length >= index;
		}

		// The "<" of List<string> or "<b>text</b>", not of a tag. Case matters: List<Link> is not <link>
		private static bool IsCSharp(string content, int tagStart)
		{
			if (tagStart == 0)
				return false;

			var before = content[tagStart - 1];
			if (before is '"' or '\'')
				return true;

			var tag = TagRegex.Match(content, tagStart);
			var name = tag.Groups["name"].Value;

			return char.IsLetterOrDigit(before)
				&& !content.AsSpan(tagStart).StartsWith("</")
				&& !tag.Value.EndsWith('/')
				&& !VoidElementRegex.IsMatch(name)
				&& !content.Contains($"</{name}>");
		}

		private static bool ContainsRazorOrCode(string text)
		{
			if (text.Contains('@'))
				return true;

			// Check for common code patterns
			if (CodeKeywordsRegex.IsMatch(text))
				return true;

			if (UrlPatternRegex.IsMatch(text))
				return true;

			if (FileExtensionRegex.IsMatch(text))
				return true;

			return false;
		}

		private static SourceText? ProcessText(SourceText content)
		{
			// Decode HTML entities
			content = content.Replace(EncodedEntityRegex, x => System.Net.WebUtility.HtmlDecode(x)).Trim();
			var text = content.Text;

			// Skip if empty or whitespace only
			if (string.IsNullOrWhiteSpace(text))
				return null;

			if (ContainsRazorOrCode(text))
				return null;

			content = content.Replace(TrimStartEndRegex, _ => "").Trim();
			text = content.Text;

			if (string.IsNullOrWhiteSpace(text))
				return null;

			// Skip if too short (single character or less than 2 meaningful characters)
			if (text.Length < 2 || NonWordCharsRegex.Replace(text, "").Length < 2)
				return null;

			// Skip if the content is only a number, date, or time.
			if (NumericOrDateTimeOnlyRegex.IsMatch(text))
				return null;

			// Skip HTML entities that weren't decoded properly
			if (HtmlEntityRegex.IsMatch(text))
				return null;

			// C# operators / lambdas / generics / method calls
			if (CSharpOperatorsRegex.IsMatch(text))
				return null;

			// Skip C# code patterns - starts/ends with code characters
			if (CodePatternsRegex.IsMatch(text))
				return null;

			// Skip domain names
			if (DomainNameRegex.IsMatch(text))
				return null;

			return content;
		}

		private static SourceText RemoveRazorCode(SourceText content)
		{
			content = content.Replace(EmailRegex, _ => "");

			content = content.Replace(ControlStructuresRegex, _ => "");

			content = content.Replace(DirectivesRegex, _ => "");
			content = content.Replace(AwaitRegex, _ => "");
			content = content.Replace(RazorInlineExpressionsRegex, _ => "");
			content = content.Replace(ObjectInitializersRegex, _ => "");
			content = content.Replace(HtmlHelpersRegex, _ => "");
			content = content.Replace(RazorPropertiesRegex, _ => "");
			content = content.Replace(ExplicitExpressionRegex, _ => "");

			content = content.Replace(ScriptTagRegex, _ => "");
			content = content.Replace(StyleTagRegex, _ => "");
			content = content.Replace(HtmlCommentRegex, _ => "");

			return content;
		}
	}
}
