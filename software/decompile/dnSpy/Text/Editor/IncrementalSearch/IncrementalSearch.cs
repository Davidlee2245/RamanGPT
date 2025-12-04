using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.IncrementalSearch;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor.IncrementalSearch
{
	// Token: 0x02000199 RID: 409
	internal sealed class IncrementalSearch : IIncrementalSearch
	{
		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x0003FC41 File Offset: 0x0003DE41
		// (set) Token: 0x06000E0F RID: 3599 RVA: 0x0003FC49 File Offset: 0x0003DE49
		public bool IsActive { get; private set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x0003FC52 File Offset: 0x0003DE52
		// (set) Token: 0x06000E11 RID: 3601 RVA: 0x0003FC5A File Offset: 0x0003DE5A
		public IncrementalSearchDirection SearchDirection { get; set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0003FC63 File Offset: 0x0003DE63
		public ITextView TextView { get; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0003FC6B File Offset: 0x0003DE6B
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x0003FC73 File Offset: 0x0003DE73
		public string SearchString
		{
			get
			{
				return this.searchString;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.searchString = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x0003FC8B File Offset: 0x0003DE8B
		// (set) Token: 0x06000E16 RID: 3606 RVA: 0x0003FCB0 File Offset: 0x0003DEB0
		private SnapshotPoint CaretStartPosition
		{
			get
			{
				this.caretStartPosition = this.caretStartPosition.TranslateTo(this.TextView.TextSnapshot, PointTrackingMode.Negative);
				return this.caretStartPosition;
			}
			set
			{
				this.caretStartPosition = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x0003FCBC File Offset: 0x0003DEBC
		private FindOptions FindOptions
		{
			get
			{
				FindOptions options = FindOptions.None;
				if (this.SearchDirection == IncrementalSearchDirection.Backward)
				{
					options |= FindOptions.SearchReverse;
				}
				string text = this.SearchString;
				for (int i = 0; i < text.Length; i++)
				{
					if (char.IsUpper(text[i]))
					{
						options |= FindOptions.MatchCase;
						break;
					}
				}
				return options;
			}
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0003FD08 File Offset: 0x0003DF08
		public IncrementalSearch(ITextView textView, ITextSearchService textSearchService, IEditorOperationsFactoryService editorOperationsFactoryService)
		{
			if (editorOperationsFactoryService == null)
			{
				throw new ArgumentNullException("editorOperationsFactoryService");
			}
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.TextView = textView;
			if (textSearchService == null)
			{
				throw new ArgumentNullException("textSearchService");
			}
			this.textSearchService = textSearchService;
			this.editorOperations = editorOperationsFactoryService.GetEditorOperations(textView);
			this.searchString = string.Empty;
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0003FD70 File Offset: 0x0003DF70
		public void Start()
		{
			if (this.IsActive)
			{
				throw new InvalidOperationException();
			}
			this.IsActive = true;
			this.CaretStartPosition = this.TextView.Caret.Position.BufferPosition;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0003FDB0 File Offset: 0x0003DFB0
		public void Dismiss()
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			this.IsActive = false;
			this.CaretStartPosition = default(SnapshotPoint);
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0003FDE1 File Offset: 0x0003DFE1
		public IncrementalSearchResult AppendCharAndSearch(char toAppend)
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			this.SearchString += toAppend.ToString();
			return this.SelectNextResult();
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0003FE10 File Offset: 0x0003E010
		public IncrementalSearchResult DeleteCharAndSearch()
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			if (this.SearchString.Length == 0)
			{
				throw new InvalidOperationException();
			}
			if (this.SearchString.Length == 1)
			{
				this.SearchString = string.Empty;
				return IncrementalSearch.searchFailedResult;
			}
			this.SearchString = this.SearchString.Substring(0, this.SearchString.Length - 1);
			return this.SelectNextResult();
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0003FE84 File Offset: 0x0003E084
		public IncrementalSearchResult SelectNextResult()
		{
			if (!this.IsActive)
			{
				throw new InvalidOperationException();
			}
			if (this.SearchString.Length == 0)
			{
				return IncrementalSearch.searchFailedResult;
			}
			this.TextView.Selection.Clear();
			SnapshotSpan? res = this.textSearchService.FindNext(this.CaretStartPosition.Position, true, new FindData(this.SearchString, this.CaretStartPosition.Snapshot, this.FindOptions, null));
			if (res == null)
			{
				return IncrementalSearch.searchFailedResult;
			}
			this.editorOperations.SelectAndMoveCaret(new VirtualSnapshotPoint(res.Value.Start), new VirtualSnapshotPoint(res.Value.End));
			if (this.SearchDirection == IncrementalSearchDirection.Forward)
			{
				return new IncrementalSearchResult(res.Value.Start < this.CaretStartPosition, false, res.Value.Start != this.CaretStartPosition, true);
			}
			return new IncrementalSearchResult(false, res.Value.End > this.CaretStartPosition, res.Value.End != this.CaretStartPosition, true);
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0003FFBE File Offset: 0x0003E1BE
		public void Clear()
		{
			this.SearchString = string.Empty;
		}

		// Token: 0x040004E0 RID: 1248
		private string searchString;

		// Token: 0x040004E1 RID: 1249
		private SnapshotPoint caretStartPosition;

		// Token: 0x040004E2 RID: 1250
		private static readonly IncrementalSearchResult searchFailedResult = new IncrementalSearchResult(false, false, false, false);

		// Token: 0x040004E3 RID: 1251
		private readonly ITextSearchService textSearchService;

		// Token: 0x040004E4 RID: 1252
		private readonly IEditorOperations editorOperations;
	}
}
