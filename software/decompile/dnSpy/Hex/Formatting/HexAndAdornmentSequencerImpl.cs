using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x02000394 RID: 916
	internal sealed class HexAndAdornmentSequencerImpl : HexAndAdornmentSequencer
	{
		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06001F0C RID: 7948 RVA: 0x00078C4A File Offset: 0x00076E4A
		public override HexBuffer Buffer
		{
			get
			{
				return this.hexView.Buffer;
			}
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x00078C58 File Offset: 0x00076E58
		public HexAndAdornmentSequencerImpl(HexView hexView, HexTagAggregator<HexSpaceNegotiatingAdornmentTag> hexTagAggregator)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			if (hexTagAggregator == null)
			{
				throw new ArgumentNullException("hexTagAggregator");
			}
			this.hexTagAggregator = hexTagAggregator;
			hexView.Closed += this.HexView_Closed;
			hexTagAggregator.TagsChanged += this.HexTagAggregator_TagsChanged;
		}

		// Token: 0x14000097 RID: 151
		// (add) Token: 0x06001F0E RID: 7950 RVA: 0x00078CBC File Offset: 0x00076EBC
		// (remove) Token: 0x06001F0F RID: 7951 RVA: 0x00078CF4 File Offset: 0x00076EF4
		public override event EventHandler<HexAndAdornmentSequenceChangedEventArgs> SequenceChanged;

		// Token: 0x06001F10 RID: 7952 RVA: 0x00078D29 File Offset: 0x00076F29
		private void HexTagAggregator_TagsChanged(object sender, HexTagsChangedEventArgs e)
		{
			EventHandler<HexAndAdornmentSequenceChangedEventArgs> sequenceChanged = this.SequenceChanged;
			if (sequenceChanged == null)
			{
				return;
			}
			sequenceChanged(this, new HexAndAdornmentSequenceChangedEventArgs(e.Span));
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x00078D48 File Offset: 0x00076F48
		public override HexAndAdornmentCollection CreateHexAndAdornmentCollection(HexBufferPoint position)
		{
			HexBufferLine line = this.hexView.BufferLines.GetLineFromPosition(position);
			return this.CreateHexAndAdornmentCollection(line);
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x00078D70 File Offset: 0x00076F70
		public override HexAndAdornmentCollection CreateHexAndAdornmentCollection(HexBufferLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			if (line.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			Span lineSpan = line.TextSpan;
			List<HexAndAdornmentSequencerImpl.AdornmentElementAndSpan> adornmentList = null;
			foreach (IHexTextTagSpan<HexSpaceNegotiatingAdornmentTag> tagSpan in this.hexTagAggregator.GetAllTags(new HexTaggerContext(line, lineSpan)))
			{
				if (adornmentList == null)
				{
					adornmentList = new List<HexAndAdornmentSequencerImpl.AdornmentElementAndSpan>();
				}
				adornmentList.Add(new HexAndAdornmentSequencerImpl.AdornmentElementAndSpan(new HexAndAdornmentSequencerImpl.HexAdornmentElementImpl(tagSpan), tagSpan.Span));
			}
			if (adornmentList == null)
			{
				HexAndAdornmentSequencerImpl.HexSequenceElementImpl elem = new HexAndAdornmentSequencerImpl.HexSequenceElementImpl(lineSpan);
				HexSequenceElement[] elements = new HexAndAdornmentSequencerImpl.HexSequenceElementImpl[]
				{
					elem
				};
				return new HexAndAdornmentSequencerImpl.HexAndAdornmentCollectionImpl(this, elements);
			}
			List<HexSequenceElement> sequenceList = new List<HexSequenceElement>();
			adornmentList.Sort(HexAndAdornmentSequencerImpl.AdornmentElementAndSpanComparer.Instance);
			int start = lineSpan.Start;
			int end = lineSpan.End;
			int curr = start;
			HexAndAdornmentSequencerImpl.AdornmentElementAndSpan? lastAddedAdornment = null;
			for (int i = 0; i < adornmentList.Count; i++)
			{
				HexAndAdornmentSequencerImpl.AdornmentElementAndSpan info = adornmentList[i];
				if (((info.Span.Length == 0 && info.AdornmentElement.Affinity == PositionAffinity.Predecessor) ? (info.Span.Start - 1) : info.Span.Start) >= start)
				{
					if (info.Span.Start > end)
					{
						break;
					}
					Span textSpan = Span.FromBounds(curr, info.Span.Start);
					if (!textSpan.IsEmpty)
					{
						sequenceList.Add(new HexAndAdornmentSequencerImpl.HexSequenceElementImpl(textSpan));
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
							lastAddedAdornment = new HexAndAdornmentSequencerImpl.AdornmentElementAndSpan?(info);
						}
					}
					curr = info.Span.End;
				}
			}
			if (curr < end)
			{
				Span textSpan2 = Span.FromBounds(curr, end);
				sequenceList.Add(new HexAndAdornmentSequencerImpl.HexSequenceElementImpl(textSpan2));
			}
			return new HexAndAdornmentSequencerImpl.HexAndAdornmentCollectionImpl(this, sequenceList.ToArray());
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x00078FE4 File Offset: 0x000771E4
		private void HexView_Closed(object sender, EventArgs e)
		{
			this.hexView.Properties.RemoveProperty(typeof(HexAndAdornmentSequencer));
			this.hexView.Closed -= this.HexView_Closed;
			this.hexTagAggregator.TagsChanged -= this.HexTagAggregator_TagsChanged;
			this.hexTagAggregator.Dispose();
		}

		// Token: 0x04000B5B RID: 2907
		private readonly HexTagAggregator<HexSpaceNegotiatingAdornmentTag> hexTagAggregator;

		// Token: 0x04000B5C RID: 2908
		private readonly HexView hexView;

		// Token: 0x02000A48 RID: 2632
		private sealed class AdornmentElementAndSpanComparer : IComparer<HexAndAdornmentSequencerImpl.AdornmentElementAndSpan>
		{
			// Token: 0x060042AC RID: 17068 RVA: 0x000F996C File Offset: 0x000F7B6C
			public int Compare([AllowNull] HexAndAdornmentSequencerImpl.AdornmentElementAndSpan x, [AllowNull] HexAndAdornmentSequencerImpl.AdornmentElementAndSpan y)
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

			// Token: 0x04001CEC RID: 7404
			public static readonly HexAndAdornmentSequencerImpl.AdornmentElementAndSpanComparer Instance = new HexAndAdornmentSequencerImpl.AdornmentElementAndSpanComparer();
		}

		// Token: 0x02000A49 RID: 2633
		private readonly struct AdornmentElementAndSpan
		{
			// Token: 0x1700115E RID: 4446
			// (get) Token: 0x060042AF RID: 17071 RVA: 0x000F99FC File Offset: 0x000F7BFC
			public Span Span { get; }

			// Token: 0x1700115F RID: 4447
			// (get) Token: 0x060042B0 RID: 17072 RVA: 0x000F9A04 File Offset: 0x000F7C04
			public HexAndAdornmentSequencerImpl.HexAdornmentElementImpl AdornmentElement { get; }

			// Token: 0x060042B1 RID: 17073 RVA: 0x000F9A0C File Offset: 0x000F7C0C
			public AdornmentElementAndSpan(HexAndAdornmentSequencerImpl.HexAdornmentElementImpl adornmentElement, Span span)
			{
				this.AdornmentElement = adornmentElement;
				this.Span = span;
			}
		}

		// Token: 0x02000A4A RID: 2634
		private sealed class HexAdornmentElementImpl : HexAdornmentElement
		{
			// Token: 0x17001160 RID: 4448
			// (get) Token: 0x060042B2 RID: 17074 RVA: 0x000F9A1C File Offset: 0x000F7C1C
			public override Span Span
			{
				get
				{
					return this.tagSpan.Span;
				}
			}

			// Token: 0x17001161 RID: 4449
			// (get) Token: 0x060042B3 RID: 17075 RVA: 0x000F9A29 File Offset: 0x000F7C29
			public override bool ShouldRenderText
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001162 RID: 4450
			// (get) Token: 0x060042B4 RID: 17076 RVA: 0x000F9A2C File Offset: 0x000F7C2C
			public override double Width
			{
				get
				{
					return this.tagSpan.Tag.Width;
				}
			}

			// Token: 0x17001163 RID: 4451
			// (get) Token: 0x060042B5 RID: 17077 RVA: 0x000F9A3E File Offset: 0x000F7C3E
			public override double TopSpace
			{
				get
				{
					return this.tagSpan.Tag.TopSpace;
				}
			}

			// Token: 0x17001164 RID: 4452
			// (get) Token: 0x060042B6 RID: 17078 RVA: 0x000F9A50 File Offset: 0x000F7C50
			public override double Baseline
			{
				get
				{
					return this.tagSpan.Tag.Baseline;
				}
			}

			// Token: 0x17001165 RID: 4453
			// (get) Token: 0x060042B7 RID: 17079 RVA: 0x000F9A62 File Offset: 0x000F7C62
			public override double TextHeight
			{
				get
				{
					return this.tagSpan.Tag.TextHeight;
				}
			}

			// Token: 0x17001166 RID: 4454
			// (get) Token: 0x060042B8 RID: 17080 RVA: 0x000F9A74 File Offset: 0x000F7C74
			public override double BottomSpace
			{
				get
				{
					return this.tagSpan.Tag.BottomSpace;
				}
			}

			// Token: 0x17001167 RID: 4455
			// (get) Token: 0x060042B9 RID: 17081 RVA: 0x000F9A86 File Offset: 0x000F7C86
			public override object IdentityTag
			{
				get
				{
					return this.tagSpan.Tag.IdentityTag;
				}
			}

			// Token: 0x17001168 RID: 4456
			// (get) Token: 0x060042BA RID: 17082 RVA: 0x000F9A98 File Offset: 0x000F7C98
			public override object ProviderTag
			{
				get
				{
					return this.tagSpan.Tag.ProviderTag;
				}
			}

			// Token: 0x17001169 RID: 4457
			// (get) Token: 0x060042BB RID: 17083 RVA: 0x000F9AAA File Offset: 0x000F7CAA
			public override PositionAffinity Affinity
			{
				get
				{
					return this.tagSpan.Tag.Affinity;
				}
			}

			// Token: 0x060042BC RID: 17084 RVA: 0x000F9ABC File Offset: 0x000F7CBC
			public HexAdornmentElementImpl(IHexTextTagSpan<HexSpaceNegotiatingAdornmentTag> tagSpan)
			{
				if (tagSpan == null)
				{
					throw new ArgumentNullException("tagSpan");
				}
				this.tagSpan = tagSpan;
			}

			// Token: 0x04001CEF RID: 7407
			private readonly IHexTextTagSpan<HexSpaceNegotiatingAdornmentTag> tagSpan;
		}

		// Token: 0x02000A4B RID: 2635
		private sealed class HexSequenceElementImpl : HexSequenceElement
		{
			// Token: 0x1700116A RID: 4458
			// (get) Token: 0x060042BD RID: 17085 RVA: 0x000F9ADA File Offset: 0x000F7CDA
			public override bool ShouldRenderText
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700116B RID: 4459
			// (get) Token: 0x060042BE RID: 17086 RVA: 0x000F9ADD File Offset: 0x000F7CDD
			public override Span Span { get; }

			// Token: 0x060042BF RID: 17087 RVA: 0x000F9AE5 File Offset: 0x000F7CE5
			public HexSequenceElementImpl(Span span)
			{
				this.Span = span;
			}
		}

		// Token: 0x02000A4C RID: 2636
		private sealed class HexAndAdornmentCollectionImpl : HexAndAdornmentCollection
		{
			// Token: 0x1700116C RID: 4460
			// (get) Token: 0x060042C0 RID: 17088 RVA: 0x000F9AF4 File Offset: 0x000F7CF4
			public override HexAndAdornmentSequencer Sequencer { get; }

			// Token: 0x1700116D RID: 4461
			// (get) Token: 0x060042C1 RID: 17089 RVA: 0x000F9AFC File Offset: 0x000F7CFC
			public override int Count
			{
				get
				{
					return this.elements.Length;
				}
			}

			// Token: 0x1700116E RID: 4462
			public override HexSequenceElement this[int index]
			{
				get
				{
					return this.elements[index];
				}
			}

			// Token: 0x060042C3 RID: 17091 RVA: 0x000F9B10 File Offset: 0x000F7D10
			public HexAndAdornmentCollectionImpl(HexAndAdornmentSequencer sequencer, HexSequenceElement[] elements)
			{
				if (sequencer == null)
				{
					throw new ArgumentNullException("sequencer");
				}
				this.Sequencer = sequencer;
				if (elements == null)
				{
					throw new ArgumentNullException("elements");
				}
				this.elements = elements;
			}

			// Token: 0x04001CF2 RID: 7410
			private readonly HexSequenceElement[] elements;
		}
	}
}
