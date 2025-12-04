using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Projection;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000B4 RID: 180
	internal sealed class TextAndAdornmentSequencer : ITextAndAdornmentSequencer
	{
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0001DA12 File Offset: 0x0001BC12
		public IBufferGraph BufferGraph
		{
			get
			{
				return this.textView.BufferGraph;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0001DA1F File Offset: 0x0001BC1F
		public ITextBuffer SourceBuffer
		{
			get
			{
				return this.textView.TextViewModel.EditBuffer;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x0001DA31 File Offset: 0x0001BC31
		public ITextBuffer TopBuffer
		{
			get
			{
				return this.textView.TextViewModel.VisualBuffer;
			}
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001DA44 File Offset: 0x0001BC44
		public TextAndAdornmentSequencer(ITextView textView, ITagAggregator<SpaceNegotiatingAdornmentTag> tagAggregator)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			if (tagAggregator == null)
			{
				throw new ArgumentNullException("tagAggregator");
			}
			this.tagAggregator = tagAggregator;
			textView.Closed += this.TextView_Closed;
			tagAggregator.TagsChanged += this.TagAggregator_TagsChanged;
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x0600068B RID: 1675 RVA: 0x0001DAA8 File Offset: 0x0001BCA8
		// (remove) Token: 0x0600068C RID: 1676 RVA: 0x0001DAE0 File Offset: 0x0001BCE0
		public event EventHandler<TextAndAdornmentSequenceChangedEventArgs> SequenceChanged;

		// Token: 0x0600068D RID: 1677 RVA: 0x0001DB15 File Offset: 0x0001BD15
		private void TagAggregator_TagsChanged(object sender, TagsChangedEventArgs e)
		{
			EventHandler<TextAndAdornmentSequenceChangedEventArgs> sequenceChanged = this.SequenceChanged;
			if (sequenceChanged == null)
			{
				return;
			}
			sequenceChanged(this, new TextAndAdornmentSequenceChangedEventArgs(e.Span));
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001DB34 File Offset: 0x0001BD34
		public ITextAndAdornmentCollection CreateTextAndAdornmentCollection(ITextSnapshotLine topLine, ITextSnapshot sourceTextSnapshot)
		{
			if (topLine == null)
			{
				throw new ArgumentNullException("topLine");
			}
			if (sourceTextSnapshot == null)
			{
				throw new ArgumentNullException("sourceTextSnapshot");
			}
			if (topLine.Snapshot.TextBuffer != this.TopBuffer)
			{
				throw new InvalidOperationException();
			}
			if (sourceTextSnapshot.TextBuffer != this.SourceBuffer)
			{
				throw new InvalidOperationException();
			}
			if (this.SourceBuffer != this.TopBuffer)
			{
				throw new NotSupportedException();
			}
			return this.CreateTextAndAdornmentCollection(topLine.ExtentIncludingLineBreak, sourceTextSnapshot);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0001DBAC File Offset: 0x0001BDAC
		public ITextAndAdornmentCollection CreateTextAndAdornmentCollection(SnapshotSpan topSpan, ITextSnapshot sourceTextSnapshot)
		{
			if (topSpan.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (sourceTextSnapshot == null)
			{
				throw new ArgumentNullException("sourceTextSnapshot");
			}
			if (topSpan.Snapshot.TextBuffer != this.TopBuffer)
			{
				throw new InvalidOperationException();
			}
			if (sourceTextSnapshot.TextBuffer != this.SourceBuffer)
			{
				throw new InvalidOperationException();
			}
			if (this.SourceBuffer != this.TopBuffer)
			{
				throw new NotSupportedException();
			}
			List<TextAndAdornmentSequencer.AdornmentElementAndSpan> adornmentList = null;
			foreach (IMappingTagSpan<SpaceNegotiatingAdornmentTag> tagSpan in this.tagAggregator.GetTags(topSpan))
			{
				if (adornmentList == null)
				{
					adornmentList = new List<TextAndAdornmentSequencer.AdornmentElementAndSpan>();
				}
				NormalizedSnapshotSpanCollection spans = tagSpan.Span.GetSpans(sourceTextSnapshot);
				if (spans.Count == 1)
				{
					adornmentList.Add(new TextAndAdornmentSequencer.AdornmentElementAndSpan(new TextAndAdornmentSequencer.AdornmentElement(tagSpan), spans[0]));
				}
			}
			if (adornmentList == null)
			{
				TextSequenceElement elem = new TextSequenceElement(this.BufferGraph.CreateMappingSpan(topSpan, SpanTrackingMode.EdgeExclusive));
				return new TextAndAdornmentCollection(this, new TextSequenceElement[]
				{
					elem
				});
			}
			List<ISequenceElement> sequenceList = new List<ISequenceElement>();
			adornmentList.Sort(TextAndAdornmentSequencer.AdornmentElementAndSpanComparer.Instance);
			int start = topSpan.Start;
			int end = topSpan.End;
			int curr = start;
			TextAndAdornmentSequencer.AdornmentElementAndSpan? lastAddedAdornment = null;
			for (int i = 0; i < adornmentList.Count; i++)
			{
				TextAndAdornmentSequencer.AdornmentElementAndSpan info = adornmentList[i];
				if (((info.Span.Length == 0 && info.AdornmentElement.Affinity == PositionAffinity.Predecessor) ? (info.Span.Start - 1) : info.Span.Start) >= start)
				{
					if (info.Span.Start > end)
					{
						break;
					}
					SnapshotSpan textSpan = new SnapshotSpan(topSpan.Snapshot, Span.FromBounds(curr, info.Span.Start));
					if (!textSpan.IsEmpty)
					{
						sequenceList.Add(new TextSequenceElement(this.BufferGraph.CreateMappingSpan(textSpan, SpanTrackingMode.EdgeExclusive)));
					}
					if (info.Span.Start != end || (info.Span.Length == 0 && info.AdornmentElement.Affinity == PositionAffinity.Predecessor))
					{
						bool canAppend = true;
						if (lastAddedAdornment != null && lastAddedAdornment.Value.Span.End > info.Span.Start)
						{
							canAppend = false;
						}
						if (canAppend)
						{
							sequenceList.Add(info.AdornmentElement);
							lastAddedAdornment = new TextAndAdornmentSequencer.AdornmentElementAndSpan?(info);
						}
					}
					curr = info.Span.End;
				}
			}
			if (curr < end)
			{
				SnapshotSpan textSpan2 = new SnapshotSpan(topSpan.Snapshot, Span.FromBounds(curr, end));
				sequenceList.Add(new TextSequenceElement(this.BufferGraph.CreateMappingSpan(textSpan2, SpanTrackingMode.EdgeExclusive)));
			}
			return new TextAndAdornmentCollection(this, sequenceList);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001DEA0 File Offset: 0x0001C0A0
		private void TextView_Closed(object sender, EventArgs e)
		{
			this.textView.Properties.RemoveProperty(typeof(ITextAndAdornmentSequencer));
			this.textView.Closed -= this.TextView_Closed;
			this.tagAggregator.TagsChanged -= this.TagAggregator_TagsChanged;
			this.tagAggregator.Dispose();
		}

		// Token: 0x04000213 RID: 531
		private readonly ITextView textView;

		// Token: 0x04000214 RID: 532
		private readonly ITagAggregator<SpaceNegotiatingAdornmentTag> tagAggregator;

		// Token: 0x020007B8 RID: 1976
		private sealed class AdornmentElementAndSpanComparer : IComparer<TextAndAdornmentSequencer.AdornmentElementAndSpan>
		{
			// Token: 0x06003B12 RID: 15122 RVA: 0x000E4B94 File Offset: 0x000E2D94
			public int Compare([AllowNull] TextAndAdornmentSequencer.AdornmentElementAndSpan x, [AllowNull] TextAndAdornmentSequencer.AdornmentElementAndSpan y)
			{
				int c = x.Span.Start - y.Span.Start;
				if (c != 0)
				{
					return c;
				}
				c = x.Span.Length - y.Span.Length;
				if (c != 0)
				{
					return c;
				}
				return ((x.AdornmentElement.Affinity == PositionAffinity.Predecessor) ? 0 : 1) - ((y.AdornmentElement.Affinity == PositionAffinity.Predecessor) ? 0 : 1);
			}

			// Token: 0x040017DF RID: 6111
			public static readonly TextAndAdornmentSequencer.AdornmentElementAndSpanComparer Instance = new TextAndAdornmentSequencer.AdornmentElementAndSpanComparer();
		}

		// Token: 0x020007B9 RID: 1977
		private readonly struct AdornmentElementAndSpan
		{
			// Token: 0x17001013 RID: 4115
			// (get) Token: 0x06003B15 RID: 15125 RVA: 0x000E4C24 File Offset: 0x000E2E24
			public Span Span { get; }

			// Token: 0x17001014 RID: 4116
			// (get) Token: 0x06003B16 RID: 15126 RVA: 0x000E4C2C File Offset: 0x000E2E2C
			public TextAndAdornmentSequencer.AdornmentElement AdornmentElement { get; }

			// Token: 0x06003B17 RID: 15127 RVA: 0x000E4C34 File Offset: 0x000E2E34
			public AdornmentElementAndSpan(TextAndAdornmentSequencer.AdornmentElement adornmentElement, Span span)
			{
				this.AdornmentElement = adornmentElement;
				this.Span = span;
			}
		}

		// Token: 0x020007BA RID: 1978
		private sealed class AdornmentElement : IAdornmentElement, ISequenceElement
		{
			// Token: 0x17001015 RID: 4117
			// (get) Token: 0x06003B18 RID: 15128 RVA: 0x000E4C44 File Offset: 0x000E2E44
			public IMappingSpan Span
			{
				get
				{
					return this.tagSpan.Span;
				}
			}

			// Token: 0x17001016 RID: 4118
			// (get) Token: 0x06003B19 RID: 15129 RVA: 0x000E4C51 File Offset: 0x000E2E51
			public bool ShouldRenderText
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001017 RID: 4119
			// (get) Token: 0x06003B1A RID: 15130 RVA: 0x000E4C54 File Offset: 0x000E2E54
			public double Width
			{
				get
				{
					return this.tagSpan.Tag.Width;
				}
			}

			// Token: 0x17001018 RID: 4120
			// (get) Token: 0x06003B1B RID: 15131 RVA: 0x000E4C66 File Offset: 0x000E2E66
			public double TopSpace
			{
				get
				{
					return this.tagSpan.Tag.TopSpace;
				}
			}

			// Token: 0x17001019 RID: 4121
			// (get) Token: 0x06003B1C RID: 15132 RVA: 0x000E4C78 File Offset: 0x000E2E78
			public double Baseline
			{
				get
				{
					return this.tagSpan.Tag.Baseline;
				}
			}

			// Token: 0x1700101A RID: 4122
			// (get) Token: 0x06003B1D RID: 15133 RVA: 0x000E4C8A File Offset: 0x000E2E8A
			public double TextHeight
			{
				get
				{
					return this.tagSpan.Tag.TextHeight;
				}
			}

			// Token: 0x1700101B RID: 4123
			// (get) Token: 0x06003B1E RID: 15134 RVA: 0x000E4C9C File Offset: 0x000E2E9C
			public double BottomSpace
			{
				get
				{
					return this.tagSpan.Tag.BottomSpace;
				}
			}

			// Token: 0x1700101C RID: 4124
			// (get) Token: 0x06003B1F RID: 15135 RVA: 0x000E4CAE File Offset: 0x000E2EAE
			public object IdentityTag
			{
				get
				{
					return this.tagSpan.Tag.IdentityTag;
				}
			}

			// Token: 0x1700101D RID: 4125
			// (get) Token: 0x06003B20 RID: 15136 RVA: 0x000E4CC0 File Offset: 0x000E2EC0
			public object ProviderTag
			{
				get
				{
					return this.tagSpan.Tag.ProviderTag;
				}
			}

			// Token: 0x1700101E RID: 4126
			// (get) Token: 0x06003B21 RID: 15137 RVA: 0x000E4CD2 File Offset: 0x000E2ED2
			public PositionAffinity Affinity
			{
				get
				{
					return this.tagSpan.Tag.Affinity;
				}
			}

			// Token: 0x06003B22 RID: 15138 RVA: 0x000E4CE4 File Offset: 0x000E2EE4
			public AdornmentElement(IMappingTagSpan<SpaceNegotiatingAdornmentTag> tagSpan)
			{
				if (tagSpan == null)
				{
					throw new ArgumentNullException("tagSpan");
				}
				this.tagSpan = tagSpan;
			}

			// Token: 0x040017E2 RID: 6114
			private readonly IMappingTagSpan<SpaceNegotiatingAdornmentTag> tagSpan;
		}
	}
}
