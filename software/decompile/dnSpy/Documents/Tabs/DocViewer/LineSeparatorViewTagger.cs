using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000633 RID: 1587
	internal sealed class LineSeparatorViewTagger : ITagger<ILineSeparatorTag>
	{
		// Token: 0x140000DC RID: 220
		// (add) Token: 0x06003067 RID: 12391 RVA: 0x000C377C File Offset: 0x000C197C
		// (remove) Token: 0x06003068 RID: 12392 RVA: 0x000C37B4 File Offset: 0x000C19B4
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x06003069 RID: 12393 RVA: 0x000C37E9 File Offset: 0x000C19E9
		public LineSeparatorViewTagger(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			this.lineSeparatorCollection = LineSeparatorCollection.Empty;
			textView.Closed += this.TextView_Closed;
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x000C3824 File Offset: 0x000C1A24
		public static LineSeparatorViewTagger GetInstance(ITextView textView)
		{
			return textView.Properties.GetOrCreateSingletonProperty<LineSeparatorViewTagger>(typeof(LineSeparatorViewTagger), () => new LineSeparatorViewTagger(textView));
		}

		// Token: 0x0600306B RID: 12395 RVA: 0x000C3864 File Offset: 0x000C1A64
		public void SetLineSeparatorCollection(LineSeparatorCollection coll)
		{
			if (this.textView.IsClosed)
			{
				return;
			}
			if (coll == null)
			{
				coll = LineSeparatorCollection.Empty;
			}
			if (this.lineSeparatorCollection == coll)
			{
				return;
			}
			this.lineSeparatorCollection = coll;
			this.RefreshAllTags();
		}

		// Token: 0x0600306C RID: 12396 RVA: 0x000C3898 File Offset: 0x000C1A98
		private void RefreshAllTags()
		{
			ITextSnapshot snapshot = this.textView.TextSnapshot;
			EventHandler<SnapshotSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, new SnapshotSpanEventArgs(new SnapshotSpan(snapshot, 0, snapshot.Length)));
		}

		// Token: 0x0600306D RID: 12397 RVA: 0x000C38D4 File Offset: 0x000C1AD4
		public IEnumerable<ITagSpan<ILineSeparatorTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			if (this.textView.IsClosed)
			{
				yield break;
			}
			if (spans.Count == 0)
			{
				yield break;
			}
			ITextSnapshot snapshot = spans[0].Snapshot;
			foreach (SnapshotSpan span in spans)
			{
				foreach (int pos in this.lineSeparatorCollection.Find(span.Span))
				{
					if (pos > snapshot.Length)
					{
						yield break;
					}
					yield return new TagSpan<ILineSeparatorTag>(new SnapshotSpan(snapshot, pos, 0), LineSeparatorViewTagger.lineSeparatorTag);
				}
				IEnumerator<int> enumerator2 = null;
			}
			IEnumerator<SnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600306E RID: 12398 RVA: 0x000C38EB File Offset: 0x000C1AEB
		private void TextView_Closed(object sender, EventArgs e)
		{
			this.lineSeparatorCollection = LineSeparatorCollection.Empty;
			this.textView.Closed -= this.TextView_Closed;
		}

		// Token: 0x04001286 RID: 4742
		private readonly ITextView textView;

		// Token: 0x04001287 RID: 4743
		private LineSeparatorCollection lineSeparatorCollection;

		// Token: 0x04001288 RID: 4744
		private static readonly ILineSeparatorTag lineSeparatorTag = new LineSeparatorTag(true);
	}
}
