using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000082 RID: 130
	[Export(typeof(ITextSearchService))]
	[Export(typeof(ITextSearchService2))]
	internal sealed class TextSearchService : ITextSearchService2, ITextSearchService
	{
		// Token: 0x06000578 RID: 1400 RVA: 0x00019139 File Offset: 0x00017339
		[ImportingConstructor]
		private TextSearchService(ITextStructureNavigatorSelectorService textStructureNavigatorSelectorService)
		{
			this.textStructureNavigatorSelectorService = textStructureNavigatorSelectorService;
			this.cachedRegexes = new List<TextSearchService.CachedRegex>(4);
			this.cachedRegexDictLock = new object();
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00019160 File Offset: 0x00017360
		private bool IsWholeWord(ITextStructureNavigator textStructureNavigator, ITextSnapshot snapshot, TextSearchService.FindResult result)
		{
			return textStructureNavigator != null && result.Length != 0 && textStructureNavigator.GetExtentOfWord(new SnapshotPoint(snapshot, result.Position)).Span.Start.Position == result.Position && textStructureNavigator.GetExtentOfWord(new SnapshotPoint(snapshot, result.Position + result.Length - 1)).Span.End.Position == result.Position + result.Length;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x000191FC File Offset: 0x000173FC
		public SnapshotSpan? FindNext(int startIndex, bool wraparound, FindData findData)
		{
			if (findData.TextSnapshotToSearch == null)
			{
				throw new ArgumentException();
			}
			if (startIndex > findData.TextSnapshotToSearch.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			SnapshotSpan searchRange = new SnapshotSpan(findData.TextSnapshotToSearch, 0, findData.TextSnapshotToSearch.Length);
			SnapshotPoint startingPosition = new SnapshotPoint(findData.TextSnapshotToSearch, startIndex);
			FindOptions options = findData.FindOptions;
			if (wraparound)
			{
				options |= FindOptions.Wrap;
			}
			bool wholeWords = (findData.FindOptions & FindOptions.WholeWord) > FindOptions.None;
			ITextStructureNavigator textStructureNavigator = null;
			if (wholeWords)
			{
				textStructureNavigator = this.textStructureNavigatorSelectorService.GetTextStructureNavigator(findData.TextSnapshotToSearch.TextBuffer);
				options &= ~FindOptions.WholeWord;
			}
			foreach (TextSearchService.FindResult res in this.FindAllCore(searchRange, startingPosition, findData.SearchString, options, null))
			{
				if (!wholeWords || this.IsWholeWord(textStructureNavigator, findData.TextSnapshotToSearch, res))
				{
					return new SnapshotSpan?(new SnapshotSpan(findData.TextSnapshotToSearch, res.Position, res.Length));
				}
			}
			return null;
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00019330 File Offset: 0x00017530
		public Collection<SnapshotSpan> FindAll(FindData findData)
		{
			if (findData.TextSnapshotToSearch == null)
			{
				throw new ArgumentException();
			}
			SnapshotSpan searchRange = new SnapshotSpan(findData.TextSnapshotToSearch, 0, findData.TextSnapshotToSearch.Length);
			SnapshotPoint startingPosition = new SnapshotPoint(findData.TextSnapshotToSearch, 0);
			FindOptions options = findData.FindOptions;
			Collection<SnapshotSpan> coll = new Collection<SnapshotSpan>();
			bool wholeWords = (findData.FindOptions & FindOptions.WholeWord) > FindOptions.None;
			ITextStructureNavigator textStructureNavigator = null;
			if (wholeWords)
			{
				textStructureNavigator = this.textStructureNavigatorSelectorService.GetTextStructureNavigator(findData.TextSnapshotToSearch.TextBuffer);
				options &= ~FindOptions.WholeWord;
			}
			foreach (TextSearchService.FindResult res in this.FindAllCore(searchRange, startingPosition, findData.SearchString, options, null))
			{
				if (!wholeWords || this.IsWholeWord(textStructureNavigator, findData.TextSnapshotToSearch, res))
				{
					coll.Add(new SnapshotSpan(findData.TextSnapshotToSearch, res.Position, res.Length));
				}
			}
			return coll;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001943C File Offset: 0x0001763C
		public SnapshotSpan? Find(SnapshotPoint startingPosition, string searchPattern, FindOptions options)
		{
			if (startingPosition.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchPattern.Length == 0)
			{
				throw new ArgumentOutOfRangeException("searchPattern");
			}
			return this.Find(new SnapshotSpan(startingPosition.Snapshot, 0, startingPosition.Snapshot.Length), startingPosition, searchPattern, options);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001949C File Offset: 0x0001769C
		public SnapshotSpan? Find(SnapshotSpan searchRange, SnapshotPoint startingPosition, string searchPattern, FindOptions options)
		{
			if (searchRange.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (startingPosition.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (searchRange.Snapshot != startingPosition.Snapshot)
			{
				throw new ArgumentException();
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchPattern.Length == 0)
			{
				throw new ArgumentOutOfRangeException("searchPattern");
			}
			using (IEnumerator<SnapshotSpan> enumerator = this.FindAll(searchRange, startingPosition, searchPattern, options).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return new SnapshotSpan?(enumerator.Current);
				}
			}
			return null;
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00019550 File Offset: 0x00017750
		public IEnumerable<SnapshotSpan> FindAll(SnapshotSpan searchRange, string searchPattern, FindOptions options)
		{
			if (searchRange.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchPattern.Length == 0)
			{
				throw new ArgumentOutOfRangeException("searchPattern");
			}
			return this.FindAll(searchRange, searchRange.Start, searchPattern, options);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001959D File Offset: 0x0001779D
		public IEnumerable<SnapshotSpan> FindAll(SnapshotSpan searchRange, SnapshotPoint startingPosition, string searchPattern, FindOptions options)
		{
			if (searchRange.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (startingPosition.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (searchRange.Snapshot != startingPosition.Snapshot)
			{
				throw new ArgumentException();
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchPattern.Length == 0)
			{
				throw new ArgumentOutOfRangeException("searchPattern");
			}
			ITextSnapshot snapshot = searchRange.Snapshot;
			foreach (TextSearchService.FindResult res in this.FindAllCore(searchRange, startingPosition, searchPattern, options, null))
			{
				yield return new SnapshotSpan(snapshot, res.Position, res.Length);
			}
			IEnumerator<TextSearchService.FindResult> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x000195CC File Offset: 0x000177CC
		public SnapshotSpan? FindForReplace(SnapshotSpan searchRange, string searchPattern, string replacePattern, FindOptions options, out string expandedReplacePattern)
		{
			if (searchRange.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchPattern.Length == 0)
			{
				throw new ArgumentOutOfRangeException("searchPattern");
			}
			if (replacePattern == null)
			{
				throw new ArgumentNullException("replacePattern");
			}
			SnapshotPoint startingPosition = ((options & FindOptions.SearchReverse) != FindOptions.None) ? searchRange.End : searchRange.Start;
			using (IEnumerator<Tuple<SnapshotSpan, string>> enumerator = this.FindAllForReplace(searchRange, startingPosition, searchPattern, replacePattern, options).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Tuple<SnapshotSpan, string> t = enumerator.Current;
					expandedReplacePattern = t.Item2;
					return new SnapshotSpan?(t.Item1);
				}
			}
			expandedReplacePattern = null;
			return null;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00019694 File Offset: 0x00017894
		public SnapshotSpan? FindForReplace(SnapshotPoint startingPosition, string searchPattern, string replacePattern, FindOptions options, out string expandedReplacePattern)
		{
			if (startingPosition.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchPattern.Length == 0)
			{
				throw new ArgumentOutOfRangeException("searchPattern");
			}
			if (replacePattern == null)
			{
				throw new ArgumentNullException("replacePattern");
			}
			SnapshotSpan searchRange = new SnapshotSpan(startingPosition.Snapshot, 0, startingPosition.Snapshot.Length);
			using (IEnumerator<Tuple<SnapshotSpan, string>> enumerator = this.FindAllForReplace(searchRange, startingPosition, searchPattern, replacePattern, options).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Tuple<SnapshotSpan, string> t = enumerator.Current;
					expandedReplacePattern = t.Item2;
					return new SnapshotSpan?(t.Item1);
				}
			}
			expandedReplacePattern = null;
			return null;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00019760 File Offset: 0x00017960
		public IEnumerable<Tuple<SnapshotSpan, string>> FindAllForReplace(SnapshotSpan searchRange, string searchPattern, string replacePattern, FindOptions options)
		{
			if (searchRange.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (searchPattern.Length == 0)
			{
				throw new ArgumentOutOfRangeException("searchPattern");
			}
			if (replacePattern == null)
			{
				throw new ArgumentNullException("replacePattern");
			}
			return this.FindAllForReplace(searchRange, searchRange.Start, searchPattern, replacePattern, options);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x000197BD File Offset: 0x000179BD
		private IEnumerable<Tuple<SnapshotSpan, string>> FindAllForReplace(SnapshotSpan searchRange, SnapshotPoint startingPosition, string searchPattern, string replacePattern, FindOptions options)
		{
			ITextSnapshot snapshot = searchRange.Snapshot;
			foreach (TextSearchService.FindResult res in this.FindAllCore(searchRange, startingPosition, searchPattern, options, replacePattern))
			{
				yield return Tuple.Create<SnapshotSpan, string>(new SnapshotSpan(snapshot, res.Position, res.Length), res.ExpandedReplacePattern);
			}
			IEnumerator<TextSearchService.FindResult> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x000197F2 File Offset: 0x000179F2
		private static StringComparison GetStringComparison(FindOptions options)
		{
			if ((options & FindOptions.OrdinalComparison) != FindOptions.None)
			{
				if ((options & FindOptions.MatchCase) == FindOptions.None)
				{
					return StringComparison.OrdinalIgnoreCase;
				}
				return StringComparison.Ordinal;
			}
			else
			{
				if ((options & FindOptions.MatchCase) == FindOptions.None)
				{
					return StringComparison.CurrentCultureIgnoreCase;
				}
				return StringComparison.CurrentCulture;
			}
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001980C File Offset: 0x00017A0C
		private IEnumerable<TextSearchService.FindResult> FindAllCore(SnapshotSpan searchRange, SnapshotPoint startingPosition, string searchPattern, FindOptions options, string replacePattern)
		{
			if (searchRange.Start > startingPosition || startingPosition > searchRange.End)
			{
				return Array.Empty<TextSearchService.FindResult>();
			}
			if ((options & FindOptions.Multiline) != FindOptions.None)
			{
				return this.FindAllCoreMultiline(searchRange, startingPosition, searchPattern, options, replacePattern);
			}
			return this.FindAllCoreSingleLine(searchRange, startingPosition, searchPattern, options, replacePattern);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00019869 File Offset: 0x00017A69
		private IEnumerable<TextSearchService.FindResult> FindAllCoreSingleLine(SnapshotSpan searchRange, SnapshotPoint startingPosition, string searchPattern, FindOptions options, string replacePattern)
		{
			ITextSnapshotLine firstLine = searchRange.Start.GetContainingLine();
			ITextSnapshotLine lastLine = searchRange.End.GetContainingLine();
			ITextSnapshotLine startLine = startingPosition.GetContainingLine();
			StringComparison stringComparison = TextSearchService.GetStringComparison(options);
			if ((options & FindOptions.SearchReverse) != FindOptions.None)
			{
				SnapshotSpan range = new SnapshotSpan(searchRange.Start, startingPosition);
				if (range.Length > 0)
				{
					foreach (TextSearchService.FindResult res in this.FindAllSingleLineReverse(firstLine, startLine, range, searchPattern, options, stringComparison, replacePattern))
					{
						yield return res;
					}
					IEnumerator<TextSearchService.FindResult> enumerator = null;
				}
				if ((options & FindOptions.Wrap) != FindOptions.None)
				{
					SnapshotSpan range2 = new SnapshotSpan(startLine.Start, searchRange.End);
					if (range2.Length > 0)
					{
						foreach (TextSearchService.FindResult res2 in this.FindAllSingleLineReverse(startLine, lastLine, range2, searchPattern, options, stringComparison, replacePattern))
						{
							if (res2.Position + res2.Length <= startingPosition.Position)
							{
								break;
							}
							yield return res2;
						}
						IEnumerator<TextSearchService.FindResult> enumerator = null;
					}
				}
			}
			else
			{
				SnapshotSpan range3 = new SnapshotSpan(startingPosition, searchRange.End);
				if (range3.Length > 0)
				{
					foreach (TextSearchService.FindResult res3 in this.FindAllSingleLineForward(startLine, lastLine, range3, searchPattern, options, stringComparison, replacePattern))
					{
						yield return res3;
					}
					IEnumerator<TextSearchService.FindResult> enumerator = null;
				}
				if ((options & FindOptions.Wrap) != FindOptions.None)
				{
					SnapshotSpan range4 = new SnapshotSpan(searchRange.Start, startLine.EndIncludingLineBreak);
					if (range4.Length > 0)
					{
						foreach (TextSearchService.FindResult res4 in this.FindAllSingleLineForward(firstLine, startLine, range4, searchPattern, options, stringComparison, replacePattern))
						{
							if (res4.Position >= startingPosition.Position)
							{
								break;
							}
							yield return res4;
						}
						IEnumerator<TextSearchService.FindResult> enumerator = null;
					}
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x000198A0 File Offset: 0x00017AA0
		private IEnumerable<TextSearchService.FindResult> FindAllSingleLineForward(ITextSnapshotLine startLine, ITextSnapshotLine endLine, SnapshotSpan searchRange, string searchPattern, FindOptions options, StringComparison stringComparison, string replacePattern)
		{
			int endLineNumber = endLine.LineNumber;
			ITextSnapshot snapshot = searchRange.Snapshot;
			bool onlyWords = (options & FindOptions.WholeWord) > FindOptions.None;
			Regex regex = ((options & FindOptions.UseRegularExpressions) != FindOptions.None) ? this.GetRegex(searchPattern, options) : null;
			int num;
			for (int lineNumber = startLine.LineNumber; lineNumber <= endLineNumber; lineNumber = num + 1)
			{
				ITextSnapshotLine line = snapshot.GetLineFromLineNumber(lineNumber);
				SnapshotSpan? range = searchRange.Intersection(line.ExtentIncludingLineBreak);
				if (range != null && range.Value.Length != 0)
				{
					string text = range.Value.GetText();
					int index = 0;
					if (regex != null)
					{
						foreach (TextSearchService.FindResult res in this.GetRegexResults(regex, range.Value.Start, text, index, searchPattern, options, replacePattern))
						{
							yield return res;
						}
						IEnumerator<TextSearchService.FindResult> enumerator = null;
					}
					else
					{
						while (index < text.Length)
						{
							index = text.IndexOf(searchPattern, index, text.Length - index, stringComparison);
							if (index < 0)
							{
								break;
							}
							if (!onlyWords || UnicodeUtilities.IsWord(line, range.Value.Start.Position - line.Start.Position + index, searchPattern.Length))
							{
								yield return new TextSearchService.FindResult(range.Value.Start.Position + index, searchPattern.Length, replacePattern);
							}
							num = index;
							index = num + 1;
						}
					}
					line = null;
					range = null;
					text = null;
				}
				num = lineNumber;
			}
			yield break;
			yield break;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000198F0 File Offset: 0x00017AF0
		private IEnumerable<TextSearchService.FindResult> FindAllSingleLineReverse(ITextSnapshotLine startLine, ITextSnapshotLine endLine, SnapshotSpan searchRange, string searchPattern, FindOptions options, StringComparison stringComparison, string replacePattern)
		{
			int startLineNumber = startLine.LineNumber;
			ITextSnapshot snapshot = searchRange.Snapshot;
			bool onlyWords = (options & FindOptions.WholeWord) > FindOptions.None;
			Regex regex = ((options & FindOptions.UseRegularExpressions) != FindOptions.None) ? this.GetRegex(searchPattern, options) : null;
			int num;
			for (int lineNumber = endLine.LineNumber; lineNumber >= startLineNumber; lineNumber = num - 1)
			{
				ITextSnapshotLine line = snapshot.GetLineFromLineNumber(lineNumber);
				SnapshotSpan? range = searchRange.Intersection(line.ExtentIncludingLineBreak);
				if (range != null && range.Value.Length != 0)
				{
					string text = range.Value.GetText();
					int index = text.Length;
					if (regex != null)
					{
						foreach (TextSearchService.FindResult res in this.GetRegexResults(regex, range.Value.Start, text, index, searchPattern, options, replacePattern))
						{
							yield return res;
						}
						IEnumerator<TextSearchService.FindResult> enumerator = null;
					}
					else
					{
						while (index > 0)
						{
							index = text.LastIndexOf(searchPattern, index - 1, index, stringComparison);
							if (index < 0)
							{
								break;
							}
							if (!onlyWords || UnicodeUtilities.IsWord(line, range.Value.Start.Position - line.Start.Position + index, searchPattern.Length))
							{
								yield return new TextSearchService.FindResult(range.Value.Start.Position + index, searchPattern.Length, replacePattern);
							}
							index += searchPattern.Length - 1;
						}
					}
					line = null;
					range = null;
					text = null;
				}
				num = lineNumber;
			}
			yield break;
			yield break;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00019940 File Offset: 0x00017B40
		private IEnumerable<TextSearchService.FindResult> FindAllCoreMultiline(SnapshotSpan searchRange, SnapshotPoint startingPosition, string searchPattern, FindOptions options, string replacePattern)
		{
			StringComparison stringComparison = TextSearchService.GetStringComparison(options);
			if ((options & FindOptions.SearchReverse) != FindOptions.None)
			{
				string searchText = searchRange.GetText();
				SnapshotSpan range = new SnapshotSpan(searchRange.Start, startingPosition);
				if (range.Length > 0)
				{
					foreach (TextSearchService.FindResult res in this.FindAllCoreMultilineReverse(searchText, searchRange.Start, startingPosition, searchPattern, options, stringComparison, replacePattern))
					{
						yield return res;
					}
					IEnumerator<TextSearchService.FindResult> enumerator = null;
				}
				if ((options & FindOptions.Wrap) != FindOptions.None)
				{
					SnapshotSpan range2 = new SnapshotSpan(startingPosition, searchRange.End);
					if (range2.Length > 0)
					{
						foreach (TextSearchService.FindResult res2 in this.FindAllCoreMultilineReverse(searchText, searchRange.Start, searchRange.End, searchPattern, options, stringComparison, replacePattern))
						{
							if (res2.Position + res2.Length <= startingPosition.Position)
							{
								break;
							}
							yield return res2;
						}
						IEnumerator<TextSearchService.FindResult> enumerator = null;
					}
				}
				searchText = null;
			}
			else
			{
				string searchText = searchRange.GetText();
				SnapshotSpan range3 = new SnapshotSpan(startingPosition, searchRange.End);
				if (range3.Length > 0)
				{
					foreach (TextSearchService.FindResult res3 in this.FindAllCoreMultilineForward(searchText, searchRange.Start, startingPosition, searchPattern, options, stringComparison, replacePattern))
					{
						yield return res3;
					}
					IEnumerator<TextSearchService.FindResult> enumerator = null;
				}
				if ((options & FindOptions.Wrap) != FindOptions.None)
				{
					SnapshotSpan range4 = new SnapshotSpan(searchRange.Start, startingPosition);
					if (range4.Length > 0)
					{
						foreach (TextSearchService.FindResult res4 in this.FindAllCoreMultilineForward(searchText, searchRange.Start, searchRange.Start, searchPattern, options, stringComparison, replacePattern))
						{
							if (res4.Position >= startingPosition.Position)
							{
								break;
							}
							yield return res4;
						}
						IEnumerator<TextSearchService.FindResult> enumerator = null;
					}
				}
				searchText = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00019978 File Offset: 0x00017B78
		private static bool IsWord(ITextSnapshot snapshot, int position, int length)
		{
			if (position < 0 || length < 0 || position + length > snapshot.Length)
			{
				return false;
			}
			ITextSnapshotLine line = snapshot.GetLineFromPosition(position);
			return UnicodeUtilities.IsWord(line, position - line.Start.Position, length);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000199C1 File Offset: 0x00017BC1
		private IEnumerable<TextSearchService.FindResult> GetRegexResults(Regex regex, SnapshotPoint searchTextPosition, string searchText, int index, string searchPattern, FindOptions options, string replacePattern)
		{
			bool onlyWords = (options & FindOptions.WholeWord) > FindOptions.None;
			foreach (object obj in regex.Matches(searchText, index))
			{
				Match match = (Match)obj;
				int position = searchTextPosition.Position + match.Index;
				if (!onlyWords || TextSearchService.IsWord(searchTextPosition.Snapshot, position, searchPattern.Length))
				{
					yield return new TextSearchService.FindResult(position, match.Length, (replacePattern == null) ? null : match.Result(replacePattern));
				}
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00019A00 File Offset: 0x00017C00
		private IEnumerable<TextSearchService.FindResult> FindAllCoreMultilineForward(string searchText, SnapshotPoint searchTextPosition, SnapshotPoint startingPosition, string searchPattern, FindOptions options, StringComparison stringComparison, string replacePattern)
		{
			bool onlyWords = (options & FindOptions.WholeWord) > FindOptions.None;
			int index = startingPosition - searchTextPosition;
			if ((options & FindOptions.UseRegularExpressions) != FindOptions.None)
			{
				Regex regex = this.GetRegex(searchPattern, options);
				foreach (TextSearchService.FindResult res in this.GetRegexResults(regex, searchTextPosition, searchText, index, searchPattern, options, replacePattern))
				{
					yield return res;
				}
				IEnumerator<TextSearchService.FindResult> enumerator = null;
			}
			else
			{
				while (index < searchText.Length)
				{
					index = searchText.IndexOf(searchPattern, index, searchText.Length - index, stringComparison);
					if (index < 0)
					{
						break;
					}
					if (!onlyWords || TextSearchService.IsWord(searchTextPosition.Snapshot, searchTextPosition.Position + index, searchPattern.Length))
					{
						yield return new TextSearchService.FindResult(searchTextPosition.Position + index, searchPattern.Length, replacePattern);
					}
					int num = index;
					index = num + 1;
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00019A50 File Offset: 0x00017C50
		private IEnumerable<TextSearchService.FindResult> FindAllCoreMultilineReverse(string searchText, SnapshotPoint searchTextPosition, SnapshotPoint startingPosition, string searchPattern, FindOptions options, StringComparison stringComparison, string replacePattern)
		{
			bool onlyWords = (options & FindOptions.WholeWord) > FindOptions.None;
			int index = startingPosition - searchTextPosition;
			if ((options & FindOptions.UseRegularExpressions) != FindOptions.None)
			{
				Regex regex = this.GetRegex(searchPattern, options);
				foreach (TextSearchService.FindResult res in this.GetRegexResults(regex, searchTextPosition, searchText, index, searchPattern, options, replacePattern))
				{
					yield return res;
				}
				IEnumerator<TextSearchService.FindResult> enumerator = null;
			}
			else
			{
				while (index > 0)
				{
					index = searchText.LastIndexOf(searchPattern, index - 1, index, stringComparison);
					if (index < 0)
					{
						break;
					}
					if (!onlyWords || TextSearchService.IsWord(searchTextPosition.Snapshot, searchTextPosition.Position + index, searchPattern.Length))
					{
						yield return new TextSearchService.FindResult(searchTextPosition.Position + index, searchPattern.Length, replacePattern);
					}
					index += searchPattern.Length - 1;
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00019AA0 File Offset: 0x00017CA0
		private Regex GetRegex(string pattern, FindOptions options)
		{
			object obj = this.cachedRegexDictLock;
			Regex regex;
			lock (obj)
			{
				int index = this.FindCachedRegexIndex_NoLock(pattern, options);
				if (index >= 0)
				{
					TextSearchService.CachedRegex cachedRegex = this.cachedRegexes[index];
					if (index + 1 != this.cachedRegexes.Count)
					{
						this.cachedRegexes.RemoveAt(index);
						this.cachedRegexes.Add(cachedRegex);
					}
					regex = cachedRegex.Regex;
				}
				else
				{
					TextSearchService.CachedRegex cachedRegex = new TextSearchService.CachedRegex(pattern, options);
					if (this.cachedRegexes.Count >= 4)
					{
						this.cachedRegexes.RemoveAt(0);
					}
					this.cachedRegexes.Add(cachedRegex);
					regex = cachedRegex.Regex;
				}
			}
			return regex;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00019B64 File Offset: 0x00017D64
		private int FindCachedRegexIndex_NoLock(string searchPattern, FindOptions options)
		{
			for (int i = this.cachedRegexes.Count - 1; i >= 0; i--)
			{
				if (this.cachedRegexes[i].Equals(searchPattern, options))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04000198 RID: 408
		private readonly ITextStructureNavigatorSelectorService textStructureNavigatorSelectorService;

		// Token: 0x04000199 RID: 409
		private readonly List<TextSearchService.CachedRegex> cachedRegexes;

		// Token: 0x0400019A RID: 410
		private readonly object cachedRegexDictLock;

		// Token: 0x0400019B RID: 411
		private const int MAX_CACHED_REGEXES = 4;

		// Token: 0x020007A3 RID: 1955
		private readonly struct CachedRegex
		{
			// Token: 0x17000FF3 RID: 4083
			// (get) Token: 0x06003A8C RID: 14988 RVA: 0x000E23F3 File Offset: 0x000E05F3
			public Regex Regex { get; }

			// Token: 0x06003A8D RID: 14989 RVA: 0x000E23FC File Offset: 0x000E05FC
			public CachedRegex(string pattern, FindOptions findOptions)
			{
				this.pattern = pattern;
				this.findOptions = (findOptions & (FindOptions.MatchCase | FindOptions.SearchReverse | FindOptions.Multiline | FindOptions.SingleLine));
				this.culture = CultureInfo.CurrentCulture;
				RegexOptions options = RegexOptions.None;
				if ((findOptions & FindOptions.MatchCase) == FindOptions.None)
				{
					options |= RegexOptions.IgnoreCase;
				}
				if ((findOptions & FindOptions.SearchReverse) != FindOptions.None)
				{
					options |= RegexOptions.RightToLeft;
				}
				if ((findOptions & FindOptions.Multiline) != FindOptions.None)
				{
					options |= RegexOptions.Multiline;
				}
				if ((findOptions & FindOptions.SingleLine) != FindOptions.None)
				{
					options |= RegexOptions.Singleline;
				}
				this.Regex = new Regex(pattern, options);
			}

			// Token: 0x06003A8E RID: 14990 RVA: 0x000E2462 File Offset: 0x000E0662
			public bool Equals(string pattern, FindOptions findOptions)
			{
				return StringComparer.Ordinal.Equals(pattern, this.pattern) && (findOptions & (FindOptions.MatchCase | FindOptions.SearchReverse | FindOptions.Multiline | FindOptions.SingleLine)) == this.findOptions && CultureInfo.CurrentCulture == this.culture;
			}

			// Token: 0x04001706 RID: 5894
			private readonly string pattern;

			// Token: 0x04001707 RID: 5895
			private readonly FindOptions findOptions;

			// Token: 0x04001708 RID: 5896
			private readonly CultureInfo culture;

			// Token: 0x04001709 RID: 5897
			private const FindOptions FindOptionsMask = FindOptions.MatchCase | FindOptions.SearchReverse | FindOptions.Multiline | FindOptions.SingleLine;
		}

		// Token: 0x020007A4 RID: 1956
		private readonly struct FindResult
		{
			// Token: 0x17000FF4 RID: 4084
			// (get) Token: 0x06003A8F RID: 14991 RVA: 0x000E2495 File Offset: 0x000E0695
			public int Position { get; }

			// Token: 0x17000FF5 RID: 4085
			// (get) Token: 0x06003A90 RID: 14992 RVA: 0x000E249D File Offset: 0x000E069D
			public int Length { get; }

			// Token: 0x17000FF6 RID: 4086
			// (get) Token: 0x06003A91 RID: 14993 RVA: 0x000E24A5 File Offset: 0x000E06A5
			public string ExpandedReplacePattern { get; }

			// Token: 0x06003A92 RID: 14994 RVA: 0x000E24AD File Offset: 0x000E06AD
			public FindResult(int position, int length, string expandedReplacePattern)
			{
				this.Position = position;
				this.Length = length;
				this.ExpandedReplacePattern = expandedReplacePattern;
			}
		}
	}
}
