using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Threading;
using dnSpy.Contracts.Text.Tagging;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Projection;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Tagging
{
	// Token: 0x0200004F RID: 79
	internal abstract class TagAggregatorBase<T> : ISynchronousTagAggregator<T>, ITagAggregator<T>, IDisposable where T : ITag
	{
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00010055 File Offset: 0x0000E255
		public IBufferGraph BufferGraph { get; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0001005D File Offset: 0x0000E25D
		protected ITextBuffer TextBuffer { get; }

		// Token: 0x060002C1 RID: 705 RVA: 0x00010068 File Offset: 0x0000E268
		protected TagAggregatorBase(IBufferGraph bufferGraph, ITextBuffer textBuffer, TagAggregatorOptions options)
		{
			this.dispatcher = Dispatcher.CurrentDispatcher;
			this.batchedTagsChangedList = new List<IMappingSpan>();
			this.lockObj = new object();
			if (bufferGraph == null)
			{
				throw new ArgumentNullException("bufferGraph");
			}
			this.BufferGraph = bufferGraph;
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.TextBuffer = textBuffer;
			this.TextBuffer.ContentTypeChanged += this.TextBuffer_ContentTypeChanged;
			this.taggers = Array.Empty<ITagger<T>>();
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x000100EA File Offset: 0x0000E2EA
		protected void Initialize()
		{
			this.RecreateTaggers();
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x060002C3 RID: 707 RVA: 0x000100F4 File Offset: 0x0000E2F4
		// (remove) Token: 0x060002C4 RID: 708 RVA: 0x0001012C File Offset: 0x0000E32C
		public event EventHandler<BatchedTagsChangedEventArgs> BatchedTagsChanged;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x060002C5 RID: 709 RVA: 0x00010164 File Offset: 0x0000E364
		// (remove) Token: 0x060002C6 RID: 710 RVA: 0x0001019C File Offset: 0x0000E39C
		public event EventHandler<TagsChangedEventArgs> TagsChanged;

		// Token: 0x060002C7 RID: 711 RVA: 0x000101D1 File Offset: 0x0000E3D1
		public IEnumerable<IMappingTagSpan<T>> GetTags(NormalizedSnapshotSpanCollection snapshotSpans)
		{
			if (snapshotSpans == null)
			{
				throw new ArgumentNullException("snapshotSpans");
			}
			if (snapshotSpans.Count == 0)
			{
				yield break;
			}
			ITextSnapshot snapshotSpansSnapshot = snapshotSpans[0].Snapshot;
			foreach (ITagger<T> tagger in this.taggers)
			{
				foreach (ITagSpan<T> tagSpan in tagger.GetTags(snapshotSpans))
				{
					SnapshotSpan newSpan = tagSpan.Span.TranslateTo(snapshotSpansSnapshot, SpanTrackingMode.EdgeExclusive);
					if (snapshotSpans.IntersectsWith(newSpan))
					{
						yield return new MappingTagSpan<T>(this.BufferGraph.CreateMappingSpan(tagSpan.Span, SpanTrackingMode.EdgeExclusive), tagSpan.Tag);
					}
				}
				IEnumerator<ITagSpan<T>> enumerator = null;
			}
			ITagger<T>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000101E8 File Offset: 0x0000E3E8
		public IEnumerable<IMappingTagSpan<T>> GetTags(IMappingSpan span)
		{
			if (span == null)
			{
				throw new ArgumentNullException("span");
			}
			return this.GetTags(span.GetSpans(this.TextBuffer));
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0001020A File Offset: 0x0000E40A
		public IEnumerable<IMappingTagSpan<T>> GetTags(SnapshotSpan span)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			return this.GetTags(new NormalizedSnapshotSpanCollection(span));
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00010227 File Offset: 0x0000E427
		public IEnumerable<IMappingTagSpan<T>> GetTags(NormalizedSnapshotSpanCollection snapshotSpans, CancellationToken cancellationToken)
		{
			if (snapshotSpans == null)
			{
				throw new ArgumentNullException("snapshotSpans");
			}
			if (snapshotSpans.Count == 0)
			{
				yield break;
			}
			ITextSnapshot snapshotSpansSnapshot = snapshotSpans[0].Snapshot;
			foreach (ITagger<T> tagger in this.taggers)
			{
				ISynchronousTagger<T> syncTagger = tagger as ISynchronousTagger<T>;
				IEnumerable<ITagSpan<T>> enumerable;
				if (syncTagger == null)
				{
					enumerable = tagger.GetTags(snapshotSpans);
				}
				else
				{
					IEnumerable<ITagSpan<T>> tags2 = syncTagger.GetTags(snapshotSpans, cancellationToken);
					enumerable = tags2;
				}
				IEnumerable<ITagSpan<T>> tags = enumerable;
				cancellationToken.ThrowIfCancellationRequested();
				foreach (ITagSpan<T> tagSpan in tags)
				{
					SnapshotSpan newSpan = tagSpan.Span.TranslateTo(snapshotSpansSnapshot, SpanTrackingMode.EdgeExclusive);
					if (snapshotSpans.IntersectsWith(newSpan))
					{
						yield return new MappingTagSpan<T>(this.BufferGraph.CreateMappingSpan(tagSpan.Span, SpanTrackingMode.EdgeExclusive), tagSpan.Tag);
					}
				}
				IEnumerator<ITagSpan<T>> enumerator = null;
			}
			ITagger<T>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00010245 File Offset: 0x0000E445
		public IEnumerable<IMappingTagSpan<T>> GetTags(IMappingSpan span, CancellationToken cancellationToken)
		{
			if (span == null)
			{
				throw new ArgumentNullException("span");
			}
			return this.GetTags(span.GetSpans(this.TextBuffer), cancellationToken);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00010268 File Offset: 0x0000E468
		public IEnumerable<IMappingTagSpan<T>> GetTags(SnapshotSpan span, CancellationToken cancellationToken)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			return this.GetTags(new NormalizedSnapshotSpanCollection(span), cancellationToken);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00010286 File Offset: 0x0000E486
		private void TextBuffer_ContentTypeChanged(object sender, ContentTypeChangedEventArgs e)
		{
			this.RecreateTaggers();
			this.RaiseTagsChanged(new SnapshotSpan(this.TextBuffer.CurrentSnapshot, 0, this.TextBuffer.CurrentSnapshot.Length), null);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000102B8 File Offset: 0x0000E4B8
		private void RecreateTaggers()
		{
			this.DisposeTaggers();
			this.taggers = this.CreateTaggers().ToArray<ITagger<T>>();
			ITagger<T>[] array = this.taggers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].TagsChanged += this.Tagger_TagsChanged;
			}
		}

		// Token: 0x060002CF RID: 719
		protected abstract IEnumerable<ITagger<T>> CreateTaggers();

		// Token: 0x060002D0 RID: 720 RVA: 0x00010308 File Offset: 0x0000E508
		private void DisposeTaggers()
		{
			foreach (ITagger<T> tagger in this.taggers)
			{
				IDisposable disposable = tagger as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
				tagger.TagsChanged -= this.Tagger_TagsChanged;
			}
			this.taggers = Array.Empty<ITagger<T>>();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0001035A File Offset: 0x0000E55A
		private void Tagger_TagsChanged(object sender, SnapshotSpanEventArgs e)
		{
			this.RaiseTagsChanged(e.Span, sender);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0001036C File Offset: 0x0000E56C
		private void RaiseTagsChanged(SnapshotSpan span, object sender = null)
		{
			if (this.IsDisposed)
			{
				return;
			}
			IMappingSpan mappingSpan = null;
			EventHandler<TagsChangedEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged != null)
			{
				tagsChanged(sender ?? this, new TagsChangedEventArgs(mappingSpan = this.BufferGraph.CreateMappingSpan(span, SpanTrackingMode.EdgeExclusive)));
			}
			if (this.BatchedTagsChanged != null)
			{
				object obj = this.lockObj;
				lock (obj)
				{
					this.batchedTagsChangedList.Add(mappingSpan ?? this.BufferGraph.CreateMappingSpan(span, SpanTrackingMode.EdgeExclusive));
					if (this.batchedTagsChangedList.Count == 1)
					{
						this.dispatcher.BeginInvoke(new Action(this.RaiseOnUIThread), DispatcherPriority.Normal, Array.Empty<object>());
					}
				}
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x00010430 File Offset: 0x0000E630
		protected virtual bool CanRaiseBatchedTagsChanged
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00010434 File Offset: 0x0000E634
		private void RaiseOnUIThread()
		{
			if (this.IsDisposed)
			{
				return;
			}
			if (!this.CanRaiseBatchedTagsChanged)
			{
				this.dispatcher.BeginInvoke(new Action(this.RaiseOnUIThread), DispatcherPriority.Normal, Array.Empty<object>());
				return;
			}
			object obj = this.lockObj;
			List<IMappingSpan> list;
			lock (obj)
			{
				list = new List<IMappingSpan>(this.batchedTagsChangedList);
				this.batchedTagsChangedList.Clear();
			}
			EventHandler<BatchedTagsChangedEventArgs> batchedTagsChanged = this.BatchedTagsChanged;
			if (batchedTagsChanged == null)
			{
				return;
			}
			batchedTagsChanged(this, new BatchedTagsChangedEventArgs(list));
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x000104D0 File Offset: 0x0000E6D0
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x000104D8 File Offset: 0x0000E6D8
		private protected bool IsDisposed { protected get; private set; }

		// Token: 0x060002D7 RID: 727 RVA: 0x000104E1 File Offset: 0x0000E6E1
		public virtual void Dispose()
		{
			this.IsDisposed = true;
			this.TextBuffer.ContentTypeChanged -= this.TextBuffer_ContentTypeChanged;
			this.DisposeTaggers();
		}

		// Token: 0x040000F3 RID: 243
		private readonly Dispatcher dispatcher;

		// Token: 0x040000F4 RID: 244
		private readonly List<IMappingSpan> batchedTagsChangedList;

		// Token: 0x040000F5 RID: 245
		private readonly object lockObj;

		// Token: 0x040000F6 RID: 246
		private ITagger<T>[] taggers;
	}
}
