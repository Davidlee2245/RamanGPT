using System;
using System.Collections.Generic;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000617 RID: 1559
	internal sealed class DocumentViewerHighlightReferencesTagger : ITagger<ITextMarkerTag>
	{
		// Token: 0x140000D6 RID: 214
		// (add) Token: 0x06002FD7 RID: 12247 RVA: 0x000C1AAC File Offset: 0x000BFCAC
		// (remove) Token: 0x06002FD8 RID: 12248 RVA: 0x000C1AE4 File Offset: 0x000BFCE4
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x06002FD9 RID: 12249 RVA: 0x000C1B1C File Offset: 0x000BFD1C
		private DocumentViewerHighlightReferencesTagger(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			this.spanReferenceCollection = SpanDataCollection<ReferenceAndId>.Empty;
			textView.Closed += this.TextView_Closed;
			textView.Options.OptionChanged += this.Options_OptionChanged;
			textView.Caret.PositionChanged += this.Caret_PositionChanged;
			this.UpdateReferenceHighlighting();
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x000C1B96 File Offset: 0x000BFD96
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "ITextView/ReferenceHighlighting")
			{
				this.UpdateReferenceHighlighting();
			}
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x000C1BB0 File Offset: 0x000BFDB0
		private void UpdateReferenceHighlighting()
		{
			this.canHighlightReferences = this.textView.Options.IsReferenceHighlightingEnabled();
			this.currentReference = this.GetCurrentReference();
			this.RefreshAllTags();
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x000C1BDC File Offset: 0x000BFDDC
		public static DocumentViewerHighlightReferencesTagger GetOrCreate(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return textView.TextBuffer.Properties.GetOrCreateSingletonProperty<DocumentViewerHighlightReferencesTagger>(typeof(DocumentViewerHighlightReferencesTagger), () => new DocumentViewerHighlightReferencesTagger(textView));
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x000C1C34 File Offset: 0x000BFE34
		public static void ClearMarkedReferences(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			DocumentViewerHighlightReferencesTagger.GetOrCreate(textView).ClearMarkedReferences();
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x000C1C50 File Offset: 0x000BFE50
		private void ClearMarkedReferences()
		{
			if (this.documentViewer == null)
			{
				return;
			}
			SpanData<ReferenceInfo>? spanData = this.currentReference;
			if (spanData == null)
			{
				SpanData<ReferenceAndId>? spanData2 = this.currentSpanReference;
				if (spanData2 == null)
				{
					return;
				}
			}
			this.currentReference = null;
			this.currentSpanReference = null;
			this.RefreshAllTags();
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x000C1CA5 File Offset: 0x000BFEA5
		public static void OnDocumentViewerCreated(IDocumentViewer documentViewer, Dictionary<string, Lazy<IDocumentViewerReferenceEnablerProvider, IDocumentViewerReferenceEnablerProviderMetadata>> documentViewerReferenceEnablerProviders)
		{
			if (documentViewer == null)
			{
				throw new ArgumentNullException("documentViewer");
			}
			DocumentViewerHighlightReferencesTagger.GetOrCreate(documentViewer.TextView).SetDocumentViewer(documentViewer, documentViewerReferenceEnablerProviders);
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x000C1CC8 File Offset: 0x000BFEC8
		private void SetDocumentViewer(IDocumentViewer documentViewer, Dictionary<string, Lazy<IDocumentViewerReferenceEnablerProvider, IDocumentViewerReferenceEnablerProviderMetadata>> documentViewerReferenceEnablerProviders)
		{
			if (this.documentViewer != null)
			{
				throw new InvalidOperationException();
			}
			if (documentViewer == null)
			{
				throw new ArgumentNullException("documentViewer");
			}
			this.documentViewer = documentViewer;
			if (documentViewerReferenceEnablerProviders == null)
			{
				throw new ArgumentNullException("documentViewerReferenceEnablerProviders");
			}
			this.documentViewerReferenceEnablerProviders = documentViewerReferenceEnablerProviders;
			this.documentViewerReferenceEnablers = new Dictionary<string, IDocumentViewerReferenceEnabler>(documentViewerReferenceEnablerProviders.Count, StringComparer.Ordinal);
			documentViewer.GotNewContent += this.DocumentViewer_GotNewContent;
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x000C1D38 File Offset: 0x000BFF38
		private void DocumentViewer_GotNewContent(object sender, DocumentViewerGotNewContentEventArgs e)
		{
			IDocumentViewer documentViewer = this.documentViewer;
			this.spanReferenceCollection = (((documentViewer != null) ? documentViewer.Content.GetCustomData<SpanDataCollection<ReferenceAndId>>("SpanReference-Content") : null) ?? SpanDataCollection<ReferenceAndId>.Empty);
			this.currentReference = this.GetCurrentReference();
			this.currentSpanReference = this.GetCurrentSpanReference();
		}

		// Token: 0x06002FE2 RID: 12258 RVA: 0x000C1D88 File Offset: 0x000BFF88
		private SpanData<ReferenceInfo>? GetCurrentReference()
		{
			if (!this.canHighlightReferences)
			{
				return null;
			}
			IDocumentViewer documentViewer = this.documentViewer;
			if (documentViewer == null)
			{
				return null;
			}
			return documentViewer.SelectedReference;
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x000C1DC0 File Offset: 0x000BFFC0
		private SpanData<ReferenceAndId>? GetCurrentSpanReference()
		{
			if (this.documentViewer == null)
			{
				return null;
			}
			SpanData<ReferenceAndId>? spanData = SpanDataCollectionUtilities.GetCurrentSpanReference<ReferenceAndId>(this.spanReferenceCollection, this.documentViewer.TextView);
			if (((spanData != null) ? spanData.GetValueOrDefault().Data.Reference : null) != null)
			{
				return spanData;
			}
			return null;
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x000C1E28 File Offset: 0x000C0028
		private ITextMarkerTag TryGetTextMarkerTag(SpanData<ReferenceInfo> spanData)
		{
			if (spanData.Data.Reference == null)
			{
				return null;
			}
			if (spanData.Data.IsDefinition)
			{
				return DocumentViewerHighlightReferencesTagger.HighlightedDefinitionTag;
			}
			if (!spanData.Data.IsWrite)
			{
				return DocumentViewerHighlightReferencesTagger.HighlightedReferenceTag;
			}
			return DocumentViewerHighlightReferencesTagger.HighlightedWrittenReferenceTag;
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x000C1E7C File Offset: 0x000C007C
		private bool IsEnabled(string id)
		{
			if (id == null)
			{
				return true;
			}
			IDocumentViewerReferenceEnabler refChecker;
			if (!this.documentViewerReferenceEnablers.TryGetValue(id, out refChecker))
			{
				Lazy<IDocumentViewerReferenceEnablerProvider, IDocumentViewerReferenceEnablerProviderMetadata> lazy;
				if (this.documentViewerReferenceEnablerProviders.TryGetValue(id, out lazy))
				{
					refChecker = lazy.Value.Create(this.documentViewer);
					if (refChecker != null)
					{
						refChecker.IsEnabledChanged += this.DocumentViewerReferenceEnabler_IsEnabledChanged;
					}
				}
				else
				{
					refChecker = null;
				}
				this.documentViewerReferenceEnablers.Add(id, refChecker);
			}
			return refChecker == null || refChecker.IsEnabled;
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x000C1EF1 File Offset: 0x000C00F1
		private void DocumentViewerReferenceEnabler_IsEnabledChanged(object sender, EventArgs e)
		{
			if (this.documentViewer == null || this.documentViewer.TextView.IsClosed)
			{
				return;
			}
			this.RefreshAllTags();
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x000C1F14 File Offset: 0x000C0114
		public IEnumerable<ITagSpan<ITextMarkerTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			if (this.documentViewer == null)
			{
				yield break;
			}
			if (this.documentViewer.TextView.IsClosed)
			{
				yield break;
			}
			SpanData<ReferenceAndId>? spanData3 = this.currentSpanReference;
			if (spanData3 != null)
			{
				if (spans.Count == 0)
				{
					yield break;
				}
				ITextSnapshot snapshot = spans[0].Snapshot;
				SpanData<ReferenceAndId> theRef = this.currentSpanReference.Value;
				foreach (SnapshotSpan span in spans)
				{
					foreach (SpanData<ReferenceAndId> spanData in this.spanReferenceCollection.Find(span.Span))
					{
						if (spanData.Span.End <= snapshot.Length && this.IsEnabled(spanData.Data.Id) && spanData.Data.Reference != null && object.Equals(spanData.Data.Reference, theRef.Data.Reference))
						{
							yield return new TagSpan<ITextMarkerTag>(new SnapshotSpan(snapshot, spanData.Span), DocumentViewerHighlightReferencesTagger.HighlightedReferenceTag);
						}
					}
					IEnumerator<SpanData<ReferenceAndId>> enumerator2 = null;
				}
				IEnumerator<SnapshotSpan> enumerator = null;
				snapshot = null;
				theRef = default(SpanData<ReferenceAndId>);
			}
			SpanData<ReferenceInfo>? spanData4 = this.currentReference;
			if (spanData4 != null)
			{
				if (spans.Count == 0)
				{
					yield break;
				}
				ITextSnapshot snapshot = spans[0].Snapshot;
				SpanData<ReferenceInfo> theRef2 = this.currentReference.Value;
				foreach (SnapshotSpan span2 in spans)
				{
					foreach (SpanData<ReferenceInfo> spanData2 in this.documentViewer.Content.ReferenceCollection.Find(span2.Span))
					{
						if (spanData2.Span.End <= snapshot.Length && !spanData2.Data.IsHidden && !spanData2.Data.NoFollow)
						{
							ITextMarkerTag tag = this.TryGetTextMarkerTag(spanData2);
							if (tag != null && SpanDataReferenceInfoExtensions.CompareReferences(spanData2.Data, theRef2.Data))
							{
								yield return new TagSpan<ITextMarkerTag>(new SnapshotSpan(snapshot, spanData2.Span), tag);
							}
						}
					}
					IEnumerator<SpanData<ReferenceInfo>> enumerator3 = null;
				}
				IEnumerator<SnapshotSpan> enumerator = null;
				snapshot = null;
				theRef2 = default(SpanData<ReferenceInfo>);
			}
			yield break;
			yield break;
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x000C1F2C File Offset: 0x000C012C
		private static bool IsSameReference(SpanData<ReferenceInfo>? a, SpanData<ReferenceInfo>? b)
		{
			return (a == null && b == null) || (a != null && b != null && SpanDataReferenceInfoExtensions.CompareReferences(a.Value.Data, b.Value.Data));
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x000C1F84 File Offset: 0x000C0184
		private static bool IsSameReference(SpanData<ReferenceAndId>? a, SpanData<ReferenceAndId>? b)
		{
			return (a == null && b == null) || (a != null && b != null && object.Equals(a.Value.Data.Reference, b.Value.Data.Reference));
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x000C1FEC File Offset: 0x000C01EC
		private void Caret_PositionChanged(object sender, CaretPositionChangedEventArgs e)
		{
			if (this.documentViewer == null)
			{
				return;
			}
			bool refresh = false;
			SpanData<ReferenceInfo>? newRef = this.GetCurrentReference();
			if (newRef != null && !DocumentViewerHighlightReferencesTagger.IsSameReference(newRef, this.currentReference))
			{
				refresh = true;
			}
			SpanData<ReferenceAndId>? newSpanRef = this.GetCurrentSpanReference();
			if (newSpanRef != null && !DocumentViewerHighlightReferencesTagger.IsSameReference(newSpanRef, this.currentSpanReference))
			{
				refresh = true;
			}
			SpanData<ReferenceInfo>? spanData = this.currentReference;
			if (spanData == null == (newRef == null))
			{
				SpanData<ReferenceAndId>? spanData2 = this.currentSpanReference;
				if (spanData2 == null == (newSpanRef == null))
				{
					goto IL_88;
				}
			}
			refresh = true;
			IL_88:
			if (refresh)
			{
				this.currentReference = newRef;
				this.currentSpanReference = newSpanRef;
				this.RefreshAllTags();
			}
		}

		// Token: 0x06002FEB RID: 12267 RVA: 0x000C2098 File Offset: 0x000C0298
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

		// Token: 0x06002FEC RID: 12268 RVA: 0x000C20D4 File Offset: 0x000C02D4
		private void TextView_Closed(object sender, EventArgs e)
		{
			if (this.documentViewerReferenceEnablers != null)
			{
				foreach (IDocumentViewerReferenceEnabler v in this.documentViewerReferenceEnablers.Values)
				{
					if (v != null)
					{
						v.IsEnabledChanged -= this.DocumentViewerReferenceEnabler_IsEnabledChanged;
						v.Dispose();
					}
				}
			}
			this.documentViewerReferenceEnablers = null;
			this.documentViewerReferenceEnablerProviders = null;
			this.currentReference = null;
			this.currentSpanReference = null;
			this.spanReferenceCollection = SpanDataCollection<ReferenceAndId>.Empty;
			this.textView.Closed -= this.TextView_Closed;
			this.textView.Options.OptionChanged -= this.Options_OptionChanged;
			this.textView.Caret.PositionChanged -= this.Caret_PositionChanged;
			if (this.documentViewer != null)
			{
				this.documentViewer.GotNewContent -= this.DocumentViewer_GotNewContent;
			}
		}

		// Token: 0x04001248 RID: 4680
		private readonly ITextView textView;

		// Token: 0x04001249 RID: 4681
		private SpanData<ReferenceInfo>? currentReference;

		// Token: 0x0400124A RID: 4682
		private SpanData<ReferenceAndId>? currentSpanReference;

		// Token: 0x0400124B RID: 4683
		private SpanDataCollection<ReferenceAndId> spanReferenceCollection;

		// Token: 0x0400124C RID: 4684
		private IDocumentViewer documentViewer;

		// Token: 0x0400124D RID: 4685
		private Dictionary<string, Lazy<IDocumentViewerReferenceEnablerProvider, IDocumentViewerReferenceEnablerProviderMetadata>> documentViewerReferenceEnablerProviders;

		// Token: 0x0400124E RID: 4686
		private Dictionary<string, IDocumentViewerReferenceEnabler> documentViewerReferenceEnablers;

		// Token: 0x0400124F RID: 4687
		private bool canHighlightReferences;

		// Token: 0x04001250 RID: 4688
		private static readonly ITextMarkerTag HighlightedDefinitionTag = new TextMarkerTag("MarkerFormatDefinition/HighlightedDefinition");

		// Token: 0x04001251 RID: 4689
		private static readonly ITextMarkerTag HighlightedWrittenReferenceTag = new TextMarkerTag("MarkerFormatDefinition/HighlightedWrittenReference");

		// Token: 0x04001252 RID: 4690
		private static readonly ITextMarkerTag HighlightedReferenceTag = new TextMarkerTag("MarkerFormatDefinition/HighlightedReference");
	}
}
