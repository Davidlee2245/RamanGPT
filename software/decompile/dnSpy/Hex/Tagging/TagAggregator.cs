using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Hex.Tagging
{
	// Token: 0x02000347 RID: 839
	internal abstract class TagAggregator<T> where T : HexTag
	{
		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001CB4 RID: 7348 RVA: 0x000705D4 File Offset: 0x0006E7D4
		internal HexTagAggregator<T> HexTagAggregator
		{
			get
			{
				return this.hexTagAggregatorProxy;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001CB5 RID: 7349 RVA: 0x000705DC File Offset: 0x0006E7DC
		protected HexBuffer Buffer { get; }

		// Token: 0x06001CB6 RID: 7350 RVA: 0x000705E4 File Offset: 0x0006E7E4
		protected TagAggregator(HexBuffer buffer)
		{
			this.dispatcher = Dispatcher.CurrentDispatcher;
			this.batchedTagsChangedList = new List<HexBufferSpan>();
			this.lockObj = new object();
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.Buffer = buffer;
			this.taggers = Array.Empty<IHexTagger<T>>();
			this.hexTagAggregatorProxy = new TagAggregator<T>.HexTagAggregatorProxy(this);
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00070645 File Offset: 0x0006E845
		protected void Initialize()
		{
			this.RecreateTaggers();
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x0007064D File Offset: 0x0006E84D
		private IEnumerable<IHexTagSpan<T>> GetTags(NormalizedHexBufferSpanCollection spans)
		{
			if (spans == null)
			{
				throw new ArgumentNullException("spans");
			}
			if (spans.Count == 0)
			{
				yield break;
			}
			foreach (IHexTagger<T> tagger in this.taggers)
			{
				foreach (IHexTagSpan<T> tagSpan in tagger.GetTags(spans))
				{
					if (spans.IntersectsWith(tagSpan.Span))
					{
						yield return tagSpan;
					}
				}
				IEnumerator<IHexTagSpan<T>> enumerator = null;
			}
			IHexTagger<T>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x00070664 File Offset: 0x0006E864
		private IEnumerable<IHexTagSpan<T>> GetTags(NormalizedHexBufferSpanCollection spans, CancellationToken cancellationToken)
		{
			if (spans == null)
			{
				throw new ArgumentNullException("spans");
			}
			if (spans.Count == 0)
			{
				yield break;
			}
			foreach (IHexTagger<T> tagger in this.taggers)
			{
				cancellationToken.ThrowIfCancellationRequested();
				foreach (IHexTagSpan<T> tagSpan in tagger.GetTags(spans, cancellationToken))
				{
					if (spans.IntersectsWith(tagSpan.Span))
					{
						yield return tagSpan;
					}
				}
				IEnumerator<IHexTagSpan<T>> enumerator = null;
			}
			IHexTagger<T>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x00070682 File Offset: 0x0006E882
		private IEnumerable<IHexTextTagSpan<T>> GetLineTags(HexTaggerContext context)
		{
			foreach (IHexTagger<T> tagger in this.taggers)
			{
				foreach (IHexTextTagSpan<T> tagSpan in tagger.GetTags(context))
				{
					yield return tagSpan;
				}
				IEnumerator<IHexTextTagSpan<T>> enumerator = null;
			}
			IHexTagger<T>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x00070699 File Offset: 0x0006E899
		private IEnumerable<IHexTextTagSpan<T>> GetLineTags(HexTaggerContext context, CancellationToken cancellationToken)
		{
			foreach (IHexTagger<T> tagger in this.taggers)
			{
				foreach (IHexTextTagSpan<T> tagSpan in tagger.GetTags(context, cancellationToken))
				{
					yield return tagSpan;
				}
				IEnumerator<IHexTextTagSpan<T>> enumerator = null;
			}
			IHexTagger<T>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x000706B7 File Offset: 0x0006E8B7
		private IEnumerable<IHexTextTagSpan<T>> GetAllTags(HexTaggerContext context, CancellationToken? cancellationToken)
		{
			if (context.IsDefault)
			{
				throw new ArgumentException();
			}
			HexBufferSpan span = context.Line.BufferSpan;
			NormalizedHexBufferSpanCollection spans = new NormalizedHexBufferSpanCollection(span);
			Span textSpan = context.LineSpan;
			foreach (IHexTagger<T> tagger in this.taggers)
			{
				IEnumerable<IHexTagSpan<T>> tags = (cancellationToken != null) ? tagger.GetTags(spans, cancellationToken.Value) : tagger.GetTags(spans);
				foreach (IHexTagSpan<T> tagSpan in tags)
				{
					HexBufferSpan? intersection = span.Intersection(tagSpan.Span);
					if (intersection != null)
					{
						foreach (TextAndHexSpan info in context.Line.GetSpans(intersection.Value, tagSpan.Flags))
						{
							Span? vs = textSpan.Intersection(info.TextSpan);
							if (vs != null)
							{
								yield return new HexTextTagSpan<T>(vs.Value, tagSpan.Tag);
							}
						}
						IEnumerator<TextAndHexSpan> enumerator2 = null;
						tagSpan = null;
					}
				}
				IEnumerator<IHexTagSpan<T>> enumerator = null;
				IEnumerable<IHexTextTagSpan<T>> textTags = (cancellationToken != null) ? tagger.GetTags(context, cancellationToken.Value) : tagger.GetTags(context);
				foreach (IHexTextTagSpan<T> tagSpan2 in textTags)
				{
					Span? intersection2 = textSpan.Intersection(tagSpan2.Span);
					if (intersection2 != null)
					{
						yield return new HexTextTagSpan<T>(intersection2.Value, tagSpan2.Tag);
					}
				}
				IEnumerator<IHexTextTagSpan<T>> enumerator3 = null;
				tagger = null;
			}
			IHexTagger<T>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x000706D8 File Offset: 0x0006E8D8
		private void RecreateTaggers()
		{
			this.DisposeTaggers();
			this.taggers = this.CreateTaggers().ToArray<IHexTagger<T>>();
			IHexTagger<T>[] array = this.taggers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].TagsChanged += this.Tagger_TagsChanged;
			}
		}

		// Token: 0x06001CBE RID: 7358
		protected abstract IEnumerable<IHexTagger<T>> CreateTaggers();

		// Token: 0x06001CBF RID: 7359 RVA: 0x00070728 File Offset: 0x0006E928
		private void DisposeTaggers()
		{
			foreach (IHexTagger<T> hexTagger in this.taggers)
			{
				IDisposable disposable = hexTagger as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
				hexTagger.TagsChanged -= this.Tagger_TagsChanged;
			}
			this.taggers = Array.Empty<IHexTagger<T>>();
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x0007077A File Offset: 0x0006E97A
		private void Tagger_TagsChanged(object sender, HexBufferSpanEventArgs e)
		{
			this.RaiseTagsChanged(e.Span, sender);
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x0007078C File Offset: 0x0006E98C
		private void RaiseTagsChanged(HexBufferSpan span, object sender = null)
		{
			if (this.IsDisposed)
			{
				return;
			}
			this.hexTagAggregatorProxy.RaiseTagsChanged(sender ?? this.taggers, new HexTagsChangedEventArgs(span));
			if (this.hexTagAggregatorProxy.IsBatchedTagsChangedHooked)
			{
				object obj = this.lockObj;
				lock (obj)
				{
					this.batchedTagsChangedList.Add(span);
					if (this.batchedTagsChangedList.Count == 1)
					{
						this.dispatcher.BeginInvoke(new Action(this.RaiseOnUIThread), DispatcherPriority.Normal, Array.Empty<object>());
					}
				}
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001CC2 RID: 7362 RVA: 0x00070834 File Offset: 0x0006EA34
		protected virtual bool CanRaiseBatchedTagsChanged
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x00070838 File Offset: 0x0006EA38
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
			List<HexBufferSpan> list;
			lock (obj)
			{
				list = new List<HexBufferSpan>(this.batchedTagsChangedList);
				this.batchedTagsChangedList.Clear();
			}
			this.hexTagAggregatorProxy.RaiseBatchedTagsChanged(this.hexTagAggregatorProxy, new HexBatchedTagsChangedEventArgs(list));
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001CC4 RID: 7364 RVA: 0x000708D4 File Offset: 0x0006EAD4
		// (set) Token: 0x06001CC5 RID: 7365 RVA: 0x000708DC File Offset: 0x0006EADC
		private protected bool IsDisposed { protected get; private set; }

		// Token: 0x06001CC6 RID: 7366 RVA: 0x000708E5 File Offset: 0x0006EAE5
		public virtual void Dispose()
		{
			this.IsDisposed = true;
			this.DisposeTaggers();
		}

		// Token: 0x04000AAC RID: 2732
		private readonly Dispatcher dispatcher;

		// Token: 0x04000AAD RID: 2733
		private readonly List<HexBufferSpan> batchedTagsChangedList;

		// Token: 0x04000AAE RID: 2734
		private readonly object lockObj;

		// Token: 0x04000AAF RID: 2735
		private readonly TagAggregator<T>.HexTagAggregatorProxy hexTagAggregatorProxy;

		// Token: 0x04000AB0 RID: 2736
		private IHexTagger<T>[] taggers;

		// Token: 0x02000A1A RID: 2586
		private sealed class HexTagAggregatorProxy : HexTagAggregator<T>
		{
			// Token: 0x1700112C RID: 4396
			// (get) Token: 0x06004179 RID: 16761 RVA: 0x000F41F3 File Offset: 0x000F23F3
			public override HexBuffer Buffer
			{
				get
				{
					return this.owner.Buffer;
				}
			}

			// Token: 0x140000F1 RID: 241
			// (add) Token: 0x0600417A RID: 16762 RVA: 0x000F4200 File Offset: 0x000F2400
			// (remove) Token: 0x0600417B RID: 16763 RVA: 0x000F4238 File Offset: 0x000F2438
			public override event EventHandler<HexBatchedTagsChangedEventArgs> BatchedTagsChanged;

			// Token: 0x140000F2 RID: 242
			// (add) Token: 0x0600417C RID: 16764 RVA: 0x000F4270 File Offset: 0x000F2470
			// (remove) Token: 0x0600417D RID: 16765 RVA: 0x000F42A8 File Offset: 0x000F24A8
			public override event EventHandler<HexTagsChangedEventArgs> TagsChanged;

			// Token: 0x0600417E RID: 16766 RVA: 0x000F42DD File Offset: 0x000F24DD
			public HexTagAggregatorProxy(TagAggregator<T> owner)
			{
				this.owner = owner;
			}

			// Token: 0x0600417F RID: 16767 RVA: 0x000F42EC File Offset: 0x000F24EC
			public override IEnumerable<IHexTagSpan<T>> GetTags(NormalizedHexBufferSpanCollection spans)
			{
				return this.owner.GetTags(spans);
			}

			// Token: 0x06004180 RID: 16768 RVA: 0x000F42FA File Offset: 0x000F24FA
			public override IEnumerable<IHexTagSpan<T>> GetTags(NormalizedHexBufferSpanCollection spans, CancellationToken cancellationToken)
			{
				return this.owner.GetTags(spans, cancellationToken);
			}

			// Token: 0x06004181 RID: 16769 RVA: 0x000F4309 File Offset: 0x000F2509
			public override IEnumerable<IHexTextTagSpan<T>> GetLineTags(HexTaggerContext context)
			{
				return this.owner.GetLineTags(context);
			}

			// Token: 0x06004182 RID: 16770 RVA: 0x000F4317 File Offset: 0x000F2517
			public override IEnumerable<IHexTextTagSpan<T>> GetLineTags(HexTaggerContext context, CancellationToken cancellationToken)
			{
				return this.owner.GetLineTags(context, cancellationToken);
			}

			// Token: 0x06004183 RID: 16771 RVA: 0x000F4328 File Offset: 0x000F2528
			public override IEnumerable<IHexTextTagSpan<T>> GetAllTags(HexTaggerContext context)
			{
				return this.owner.GetAllTags(context, null);
			}

			// Token: 0x06004184 RID: 16772 RVA: 0x000F434A File Offset: 0x000F254A
			public override IEnumerable<IHexTextTagSpan<T>> GetAllTags(HexTaggerContext context, CancellationToken cancellationToken)
			{
				return this.owner.GetAllTags(context, new CancellationToken?(cancellationToken));
			}

			// Token: 0x1700112D RID: 4397
			// (get) Token: 0x06004185 RID: 16773 RVA: 0x000F435E File Offset: 0x000F255E
			public bool IsBatchedTagsChangedHooked
			{
				get
				{
					return this.BatchedTagsChanged != null;
				}
			}

			// Token: 0x06004186 RID: 16774 RVA: 0x000F4369 File Offset: 0x000F2569
			public void RaiseTagsChanged(object sender, HexTagsChangedEventArgs e)
			{
				EventHandler<HexTagsChangedEventArgs> tagsChanged = this.TagsChanged;
				if (tagsChanged == null)
				{
					return;
				}
				tagsChanged(sender, e);
			}

			// Token: 0x06004187 RID: 16775 RVA: 0x000F437D File Offset: 0x000F257D
			public void RaiseBatchedTagsChanged(object sender, HexBatchedTagsChangedEventArgs e)
			{
				EventHandler<HexBatchedTagsChangedEventArgs> batchedTagsChanged = this.BatchedTagsChanged;
				if (batchedTagsChanged == null)
				{
					return;
				}
				batchedTagsChanged(sender, e);
			}

			// Token: 0x06004188 RID: 16776 RVA: 0x000F4391 File Offset: 0x000F2591
			protected override void DisposeCore()
			{
				this.owner.Dispose();
			}

			// Token: 0x04001BC7 RID: 7111
			private readonly TagAggregator<T> owner;
		}
	}
}
