using System;
using System.Collections.Generic;
using System.Windows;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000629 RID: 1577
	internal sealed class DocumentViewerUIElementService : IDocumentViewerUIElementService
	{
		// Token: 0x06003046 RID: 12358 RVA: 0x000C31FC File Offset: 0x000C13FC
		public DocumentViewerUIElementService(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			this.cachedUIElements = new Dictionary<int, UIElement>();
			this.collection = DocumentViewerUIElementCollection.Empty;
			this.textVersionNumber = -1;
		}

		// Token: 0x06003047 RID: 12359 RVA: 0x000C3238 File Offset: 0x000C1438
		public void SetData(DocumentViewerUIElementCollection collection)
		{
			this.textVersionNumber = this.textView.TextSnapshot.Version.VersionNumber;
			DocumentViewerUIElementCollection newCollection = collection ?? DocumentViewerUIElementCollection.Empty;
			if (newCollection.Count == 0)
			{
				newCollection = DocumentViewerUIElementCollection.Empty;
			}
			if (this.collection == newCollection)
			{
				return;
			}
			this.collection = newCollection;
			this.cachedUIElements.Clear();
			IDocumentViewerUIElementTagger documentViewerUIElementTagger = this.tagger;
			if (documentViewerUIElementTagger == null)
			{
				return;
			}
			documentViewerUIElementTagger.RefreshSpans(new SnapshotSpanEventArgs(new SnapshotSpan(this.textView.TextSnapshot, 0, this.textView.TextSnapshot.Length)));
		}

		// Token: 0x06003048 RID: 12360 RVA: 0x000C32CB File Offset: 0x000C14CB
		public void RegisterTagger(IDocumentViewerUIElementTagger tagger)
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

		// Token: 0x06003049 RID: 12361 RVA: 0x000C32F1 File Offset: 0x000C14F1
		public unsafe IEnumerable<ITagSpan<IntraTextAdornmentTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			if (spans.Count == 0)
			{
				yield break;
			}
			if (this.textVersionNumber != this.textView.TextSnapshot.Version.VersionNumber)
			{
				yield break;
			}
			ITextSnapshot snapshot = spans[0].Snapshot;
			foreach (SnapshotSpan span in spans)
			{
				int index = this.collection.GetStartIndex(span.Start.Position);
				if (index >= 0)
				{
					while (index < this.collection.Count)
					{
						DocumentViewerUIElement info = *this.collection[index];
						if (info.Position > snapshot.Length)
						{
							yield break;
						}
						if (info.Position > span.End)
						{
							break;
						}
						UIElement uiElem;
						if (!this.cachedUIElements.TryGetValue(index, out uiElem))
						{
							uiElem = info.CreateElement();
							this.cachedUIElements.Add(index, uiElem);
							if (uiElem != null)
							{
								uiElem.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
							}
						}
						if (uiElem != null)
						{
							double textHeight = Math.Ceiling(uiElem.DesiredSize.Height);
							IntraTextAdornmentTag tag = new IntraTextAdornmentTag(uiElem, null, new double?(0.0), new double?(textHeight), new double?(textHeight), new double?(0.0), new PositionAffinity?(PositionAffinity.Successor));
							yield return new TagSpan<IntraTextAdornmentTag>(new SnapshotSpan(snapshot, info.Position, 0), tag);
							int num = index;
							index = num + 1;
						}
					}
					span = default(SnapshotSpan);
				}
			}
			IEnumerator<SnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x04001274 RID: 4724
		private readonly ITextView textView;

		// Token: 0x04001275 RID: 4725
		private readonly Dictionary<int, UIElement> cachedUIElements;

		// Token: 0x04001276 RID: 4726
		private DocumentViewerUIElementCollection collection;

		// Token: 0x04001277 RID: 4727
		private IDocumentViewerUIElementTagger tagger;

		// Token: 0x04001278 RID: 4728
		private int textVersionNumber;
	}
}
