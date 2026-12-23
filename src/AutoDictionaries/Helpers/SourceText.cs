using System.Text;
using System.Text.RegularExpressions;

namespace AutoDictionaries.Helpers
{
	internal class SourceText
	{
		private readonly List<(int Start, int End)> _source;

		public SourceText(string text) : this(text, text.Select((_, i) => (i, i + 1)).ToList())
		{ }

		private SourceText(string text, List<(int Start, int End)> source)
		{
			Text = text;
			_source = source;
		}

		public string Text { get; }
		public int Start => _source[0].Start;
		public int End => _source[^1].End;

		public bool IsUnbroken => _source.Zip(_source.Skip(1)).All(x => x.First.End == x.Second.Start || x.First == x.Second);

		public SourceText Slice(int start, int length) => new(Text.Substring(start, length), _source.GetRange(start, length));

		public SourceText Trim()
		{
			var start = Text.Length - Text.TrimStart().Length;
			return Slice(start, Text.Trim().Length);
		}

		public SourceText Replace(Regex regex, Func<string, string> replace)
		{
			var text = new StringBuilder();
			List<(int Start, int End)> source = new();
			var position = 0;

			foreach (Match match in regex.Matches(Text))
			{
				var replacement = replace(match.Value);
				if (replacement == match.Value)
					continue;

				text.Append(Text, position, match.Index - position).Append(replacement);
				source.AddRange(_source.GetRange(position, match.Index - position));

				position = match.Index + match.Length;
				source.AddRange(Enumerable.Repeat((_source[match.Index].Start, _source[position - 1].End), replacement.Length));
			}

			text.Append(Text, position, Text.Length - position);
			source.AddRange(_source.GetRange(position, Text.Length - position));

			return new SourceText(text.ToString(), source);
		}
	}
}
