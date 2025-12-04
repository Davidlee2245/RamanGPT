using System;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200016A RID: 362
	internal struct UriFinder
	{
		// Token: 0x06000BF6 RID: 3062 RVA: 0x000374DF File Offset: 0x000356DF
		public UriFinder(string line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			this.line = line;
			this.lineIndex = 0;
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00037500 File Offset: 0x00035700
		public Span? GetNext()
		{
			while (this.lineIndex < this.line.Length)
			{
				Match match = UriFinder.regex.Match(this.line, this.lineIndex);
				if (!match.Success)
				{
					this.lineIndex = this.line.Length;
					return null;
				}
				int index = match.Index;
				int length;
				for (length = match.Length; length > 0; length--)
				{
					char c = this.line[index + length - 1];
					if (c != '.' && c != ';')
					{
						break;
					}
				}
				if (index > 0 && length > 1)
				{
					char c2 = this.GetClosingBracket(this.line[index - 1]);
					int closingIndex = this.GetIndexOf(c2, index, length);
					if (closingIndex > index)
					{
						length = closingIndex - index;
					}
				}
				if (length != 0)
				{
					Span res = new Span(index, length);
					this.lineIndex = res.End;
					return new Span?(res);
				}
				this.lineIndex++;
			}
			return null;
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x00037604 File Offset: 0x00035804
		private int GetIndexOf(char c, int index, int length)
		{
			if (c == '\0')
			{
				return -1;
			}
			string line = this.line;
			for (int i = index + length - 1; i >= index; i--)
			{
				if (line[i] == c)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0003763A File Offset: 0x0003583A
		private char GetClosingBracket(char c)
		{
			if (c <= '(')
			{
				if (c == '"')
				{
					return '"';
				}
				if (c == '(')
				{
					return ')';
				}
			}
			else
			{
				if (c == '<')
				{
					return '>';
				}
				if (c == '[')
				{
					return ']';
				}
				if (c == '{')
				{
					return '}';
				}
			}
			return '\0';
		}

		// Token: 0x04000426 RID: 1062
		private readonly string line;

		// Token: 0x04000427 RID: 1063
		private int lineIndex;

		// Token: 0x04000428 RID: 1064
		private static readonly Regex regex = new Regex("(?:(?:https?|ftp)://)(?:\\S+(?::\\S*)?@)?(?:(?:\\d{1,3}(?:\\.\\d{1,3}){3})|(?:(?:[a-z\\u00a1-\\uffff0-9]-*)*[a-z\\u00a1-\\uffff0-9]+)(?:\\.(?:[a-z\\u00a1-\\uffff0-9]-*)*[a-z\\u00a1-\\uffff0-9]+)*(?:\\.(?:[a-z\\u00a1-\\uffff]{2,}))\\.?)(?::\\d{2,5})?(?:[/?#][^\\s}>\\]\"]*)?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);
	}
}
