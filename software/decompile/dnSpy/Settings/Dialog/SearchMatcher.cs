using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x02000203 RID: 515
	internal sealed class SearchMatcher
	{
		// Token: 0x0600114D RID: 4429 RVA: 0x0004BD6C File Offset: 0x00049F6C
		public SearchMatcher()
		{
			this.searchParts = Array.Empty<string>();
			this.spans = new List<Span>();
			this.remaining = new List<string>();
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0004BD95 File Offset: 0x00049F95
		public void SetSearchText(string searchText)
		{
			this.searchParts = (searchText ?? string.Empty).Split(SearchMatcher.searchSeparators, StringSplitOptions.RemoveEmptyEntries);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0004BDB4 File Offset: 0x00049FB4
		public bool IsMatchAll(List<string> pageTitles, List<string> pageStrings)
		{
			if (this.searchParts.Length == 0)
			{
				return false;
			}
			this.remaining.Clear();
			this.remaining.AddRange(this.searchParts);
			for (int i = this.remaining.Count - 1; i >= 0; i--)
			{
				string part = this.remaining[i];
				using (List<string>.Enumerator enumerator = pageTitles.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IndexOf(part, StringComparison.CurrentCultureIgnoreCase) >= 0)
						{
							this.remaining.RemoveAt(i);
							break;
						}
					}
				}
			}
			if (this.remaining.Count == 0)
			{
				return true;
			}
			foreach (string s in pageStrings)
			{
				bool match = true;
				foreach (string part2 in this.remaining)
				{
					if (s.IndexOf(part2, StringComparison.CurrentCultureIgnoreCase) < 0)
					{
						match = false;
						break;
					}
				}
				if (match)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0004BF04 File Offset: 0x0004A104
		public bool IsMatchAny(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			foreach (string part in this.searchParts)
			{
				if (text.IndexOf(part, StringComparison.CurrentCultureIgnoreCase) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0004BF44 File Offset: 0x0004A144
		public List<Span> GetMatchSpans(string text)
		{
			this.spans.Clear();
			if (this.searchParts.Length == 0 || string.IsNullOrEmpty(text))
			{
				return this.spans;
			}
			foreach (string part in this.searchParts)
			{
				for (int index = 0; index < text.Length; index++)
				{
					index = text.IndexOf(part, index, StringComparison.CurrentCultureIgnoreCase);
					if (index < 0)
					{
						break;
					}
					this.spans.Add(new Span(index, part.Length));
				}
			}
			return this.spans;
		}

		// Token: 0x04000750 RID: 1872
		private string[] searchParts;

		// Token: 0x04000751 RID: 1873
		private readonly List<Span> spans;

		// Token: 0x04000752 RID: 1874
		private readonly List<string> remaining;

		// Token: 0x04000753 RID: 1875
		private static readonly char[] searchSeparators = new char[]
		{
			' ',
			'\t',
			'\r',
			'\n'
		};
	}
}
