using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005F8 RID: 1528
	internal sealed class BracePairService : IBracePairService
	{
		// Token: 0x06002F0C RID: 12044 RVA: 0x000BE5B8 File Offset: 0x000BC7B8
		public BracePairService(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			this.bracePairCollection = BracePairCollection.Empty;
			textView.Closed += this.TextView_Closed;
			textView.Options.OptionChanged += this.Options_OptionChanged;
			this.UpdateBraceMatching();
		}

		// Token: 0x06002F0D RID: 12045 RVA: 0x000BE61B File Offset: 0x000BC81B
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (this.textView.IsClosed)
			{
				return;
			}
			if (e.OptionId == "ITextView/BraceMatching")
			{
				this.UpdateBraceMatching();
			}
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x000BE644 File Offset: 0x000BC844
		private void UpdateBraceMatching()
		{
			this.canHighlightBraces = this.textView.Options.IsBraceMatchingEnabled();
			BracePairResultCollection? oldValue = this.currentBracePair;
			if (this.canHighlightBraces)
			{
				this.textView.Caret.PositionChanged += this.Caret_PositionChanged;
				this.currentBracePair = this.GetCurrentBracePair();
			}
			else
			{
				this.textView.Caret.PositionChanged -= this.Caret_PositionChanged;
				this.currentBracePair = null;
			}
			this.RefreshTags(oldValue, this.currentBracePair);
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x000BE6D8 File Offset: 0x000BC8D8
		private BracePairResultCollection? GetCurrentBracePair()
		{
			CaretPosition caretPos = this.textView.Caret.Position;
			if (caretPos.VirtualSpaces > 0)
			{
				return null;
			}
			int pos = caretPos.BufferPosition.Position;
			BracePairResultCollection? res = this.bracePairCollection.GetBracePairs(pos);
			if (res == null)
			{
				return null;
			}
			BracePairResultCollection value = res.Value;
			if (value.First.Left.Start != pos)
			{
				value = res.Value;
				if (value.First.Right.End != pos)
				{
					value = res.Value;
					if (value.First.Right.Start == pos)
					{
						res = this.bracePairCollection.GetBracePairs(pos - 1);
						if (res != null)
						{
							value = res.Value;
							if (value.First.Right.End == pos)
							{
								return new BracePairResultCollection?(new BracePairResultCollection(res.Value.First, null));
							}
						}
					}
					return null;
				}
			}
			return res;
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x000BE803 File Offset: 0x000BCA03
		private void Caret_PositionChanged(object sender, CaretPositionChangedEventArgs e)
		{
			this.UpdateBracePairs(true);
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x000BE80C File Offset: 0x000BCA0C
		private void UpdateBracePairs(bool refresh = true)
		{
			BracePairResultCollection? newBracePair = this.GetCurrentBracePair();
			if (!BracePairService.IsSamePair(this.currentBracePair, newBracePair))
			{
				BracePairResultCollection? oldPair = this.currentBracePair;
				this.currentBracePair = newBracePair;
				if (refresh)
				{
					this.RefreshTags(oldPair, this.currentBracePair);
				}
			}
		}

		// Token: 0x06002F12 RID: 12050 RVA: 0x000BE84C File Offset: 0x000BCA4C
		private static bool IsSamePair(BracePairResultCollection? a, BracePairResultCollection? b)
		{
			return (a == null && b == null) || (a != null && b != null && a.Value.Equals(b.Value));
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x000BE898 File Offset: 0x000BCA98
		private void RefreshTags(BracePairResultCollection? a, BracePairResultCollection? b)
		{
			if (a != null)
			{
				this.RefreshTags(new BracePairResult?(a.Value.First));
				this.RefreshTags(a.Value.Second);
			}
			if (b != null)
			{
				this.RefreshTags(new BracePairResult?(b.Value.First));
				this.RefreshTags(b.Value.Second);
			}
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x000BE90C File Offset: 0x000BCB0C
		private void RefreshTags(BracePairResult? a)
		{
			if (a != null)
			{
				this.RefreshTags(a.Value.Left);
				this.RefreshTags(a.Value.Right);
			}
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x000BE94C File Offset: 0x000BCB4C
		private void RefreshTags(Span span)
		{
			if (this.tagger != null)
			{
				ITextSnapshot snapshot = this.textView.TextSnapshot;
				if (span.End <= snapshot.Length)
				{
					BracePairViewTagger bracePairViewTagger = this.tagger;
					if (bracePairViewTagger == null)
					{
						return;
					}
					bracePairViewTagger.RaiseTagsChanged(new SnapshotSpan(snapshot, span));
				}
			}
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x000BE994 File Offset: 0x000BCB94
		private void RefreshAllTags()
		{
			if (this.tagger != null)
			{
				this.UpdateBracePairs(false);
				ITextSnapshot snapshot = this.textView.TextSnapshot;
				BracePairViewTagger bracePairViewTagger = this.tagger;
				if (bracePairViewTagger == null)
				{
					return;
				}
				bracePairViewTagger.RaiseTagsChanged(new SnapshotSpan(snapshot, 0, snapshot.Length));
			}
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x000BE9D9 File Offset: 0x000BCBD9
		public void SetBracePairCollection(BracePairCollection bracePairCollection)
		{
			this.bracePairCollection = (bracePairCollection ?? BracePairCollection.Empty);
			this.RefreshAllTags();
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x000BE9F1 File Offset: 0x000BCBF1
		public void SetBracePairViewTagger(BracePairViewTagger tagger)
		{
			if (this.tagger != null)
			{
				throw new InvalidOperationException();
			}
			if (tagger == null)
			{
				throw new ArgumentNullException("tagger");
			}
			this.tagger = tagger;
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x000BEA17 File Offset: 0x000BCC17
		public IEnumerable<ITagSpan<IBracePairTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			BracePairResultCollection? bracePairResultCollection = this.currentBracePair;
			if (bracePairResultCollection == null)
			{
				yield break;
			}
			ITextSnapshot snapshot = this.textView.TextSnapshot;
			BracePairResultCollection value = this.currentBracePair.Value;
			if (value.First.Left.End <= snapshot.Length)
			{
				ITextSnapshot snapshot2 = snapshot;
				value = this.currentBracePair.Value;
				yield return new TagSpan<IBracePairTag>(new SnapshotSpan(snapshot2, value.First.Left), BracePairTag.Instance);
			}
			value = this.currentBracePair.Value;
			if (value.First.Right.End <= snapshot.Length)
			{
				ITextSnapshot snapshot3 = snapshot;
				value = this.currentBracePair.Value;
				yield return new TagSpan<IBracePairTag>(new SnapshotSpan(snapshot3, value.First.Right), BracePairTag.Instance);
			}
			if (this.currentBracePair.Value.Second != null)
			{
				value = this.currentBracePair.Value;
				if (value.Second.Value.Left.End <= snapshot.Length)
				{
					ITextSnapshot snapshot4 = snapshot;
					value = this.currentBracePair.Value;
					yield return new TagSpan<IBracePairTag>(new SnapshotSpan(snapshot4, value.Second.Value.Left), BracePairTag.Instance);
				}
				value = this.currentBracePair.Value;
				if (value.Second.Value.Right.End <= snapshot.Length)
				{
					ITextSnapshot snapshot5 = snapshot;
					value = this.currentBracePair.Value;
					yield return new TagSpan<IBracePairTag>(new SnapshotSpan(snapshot5, value.Second.Value.Right), BracePairTag.Instance);
				}
			}
			yield break;
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x000BEA28 File Offset: 0x000BCC28
		private void TextView_Closed(object sender, EventArgs e)
		{
			this.currentBracePair = null;
			this.bracePairCollection = BracePairCollection.Empty;
			this.textView.Closed -= this.TextView_Closed;
			this.textView.Options.OptionChanged -= this.Options_OptionChanged;
			this.textView.Caret.PositionChanged -= this.Caret_PositionChanged;
		}

		// Token: 0x04001200 RID: 4608
		private readonly ITextView textView;

		// Token: 0x04001201 RID: 4609
		private BracePairViewTagger tagger;

		// Token: 0x04001202 RID: 4610
		private BracePairCollection bracePairCollection;

		// Token: 0x04001203 RID: 4611
		private bool canHighlightBraces;

		// Token: 0x04001204 RID: 4612
		private BracePairResultCollection? currentBracePair;
	}
}
