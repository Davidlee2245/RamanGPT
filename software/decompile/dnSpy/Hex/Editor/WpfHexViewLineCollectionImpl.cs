using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000473 RID: 1139
	internal sealed class WpfHexViewLineCollectionImpl : WpfHexViewLineCollection
	{
		// Token: 0x06002642 RID: 9794 RVA: 0x000A196C File Offset: 0x0009FB6C
		public WpfHexViewLineCollectionImpl(WpfHexView hexView, IList<WpfHexViewLine> lines)
		{
			if (lines == null)
			{
				throw new ArgumentNullException("lines");
			}
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			this.lines = new ReadOnlyCollection<WpfHexViewLine>(lines);
			this.isValid = true;
			if (lines.Count == 0)
			{
				this.formattedSpan = new HexBufferSpan(hexView.Buffer, new HexSpan(HexPosition.Zero, 0UL));
				return;
			}
			this.formattedSpan = new HexBufferSpan(lines[0].BufferStart, lines[lines.Count - 1].BufferEnd);
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x000A1A06 File Offset: 0x0009FC06
		public override WpfHexViewLine GetWpfHexViewLine(int index)
		{
			return this.lines[index];
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06002644 RID: 9796 RVA: 0x000A1A14 File Offset: 0x0009FC14
		public override int Count
		{
			get
			{
				return this.lines.Count;
			}
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x000A1A21 File Offset: 0x0009FC21
		public override IEnumerator<HexViewLine> GetEnumerator()
		{
			return this.lines.GetEnumerator();
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06002646 RID: 9798 RVA: 0x000A1A2E File Offset: 0x0009FC2E
		public override ReadOnlyCollection<WpfHexViewLine> WpfHexViewLines
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfHexViewLineCollectionImpl");
				}
				return this.lines;
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06002647 RID: 9799 RVA: 0x000A1A4C File Offset: 0x0009FC4C
		public override WpfHexViewLine FirstVisibleWpfLine
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfHexViewLineCollectionImpl");
				}
				foreach (WpfHexViewLine i in this.lines)
				{
					if (i.IsVisible())
					{
						return i;
					}
				}
				return this.lines[0];
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06002648 RID: 9800 RVA: 0x000A1AC0 File Offset: 0x0009FCC0
		public override WpfHexViewLine LastVisibleWpfLine
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfHexViewLineCollectionImpl");
				}
				for (int i = this.lines.Count - 1; i >= 0; i--)
				{
					WpfHexViewLine j = this.lines[i];
					if (j.IsVisible())
					{
						return j;
					}
				}
				return this.lines[this.lines.Count - 1];
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06002649 RID: 9801 RVA: 0x000A1B27 File Offset: 0x0009FD27
		public override HexBufferSpan FormattedSpan
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfHexViewLineCollectionImpl");
				}
				return this.formattedSpan;
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x0600264A RID: 9802 RVA: 0x000A1B42 File Offset: 0x0009FD42
		public override bool IsValid
		{
			get
			{
				return this.isValid;
			}
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x000A1B4C File Offset: 0x0009FD4C
		public override bool ContainsBufferPosition(HexBufferPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfHexViewLineCollectionImpl");
			}
			if (bufferPosition.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			return this.FormattedSpan.Contains(bufferPosition) || (this.lines.Count > 0 && this.lines[this.lines.Count - 1].ContainsBufferPosition(bufferPosition));
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x000A1BCC File Offset: 0x0009FDCC
		public override bool IntersectsBufferSpan(HexBufferSpan bufferSpan)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfHexViewLineCollectionImpl");
			}
			if (bufferSpan.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			return this.FormattedSpan.IntersectsWith(bufferSpan) || (this.lines.Count > 0 && this.lines[this.lines.Count - 1].IntersectsBufferSpan(bufferSpan));
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x000A1C4A File Offset: 0x0009FE4A
		public override Geometry GetLineMarkerGeometry(WpfHexViewLine line, Span span)
		{
			return this.GetMarkerGeometry(line, span, false, HexMarkerHelper.LineMarkerPadding, true);
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x000A1C5B File Offset: 0x0009FE5B
		public override Geometry GetLineMarkerGeometry(WpfHexViewLine line, Span span, bool clipToViewport, Thickness padding)
		{
			return this.GetMarkerGeometry(line, span, clipToViewport, padding, true);
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x000A1C69 File Offset: 0x0009FE69
		public override Geometry GetTextMarkerGeometry(WpfHexViewLine line, Span span)
		{
			return this.GetMarkerGeometry(line, span, false, HexMarkerHelper.TextMarkerPadding, false);
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x000A1C7A File Offset: 0x0009FE7A
		public override Geometry GetTextMarkerGeometry(WpfHexViewLine line, Span span, bool clipToViewport, Thickness padding)
		{
			return this.GetMarkerGeometry(line, span, clipToViewport, padding, false);
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x000A1C88 File Offset: 0x0009FE88
		private Geometry GetMarkerGeometry(WpfHexViewLine line, Span span, bool clipToViewport, Thickness padding, bool isLineGeometry)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			if (!this.lines.Contains(line))
			{
				throw new ArgumentException();
			}
			bool createOutlinedPath = false;
			PathGeometry geo = null;
			Collection<TextBounds> textBounds = line.GetNormalizedTextBounds(span);
			HexMarkerHelper.AddGeometries(this.hexView, textBounds, isLineGeometry, clipToViewport, padding, 0.0, ref geo, ref createOutlinedPath);
			if (createOutlinedPath)
			{
				geo = geo.GetOutlinedPathGeometry();
			}
			if (geo != null && geo.CanFreeze)
			{
				geo.Freeze();
			}
			return geo;
		}

		// Token: 0x06002652 RID: 9810 RVA: 0x000A1CFD File Offset: 0x0009FEFD
		public override Geometry GetLineMarkerGeometry(HexBufferSpan bufferSpan, HexSpanSelectionFlags flags)
		{
			return this.GetMarkerGeometry(bufferSpan, flags, false, HexMarkerHelper.LineMarkerPadding, true);
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x000A1D0E File Offset: 0x0009FF0E
		public override Geometry GetLineMarkerGeometry(HexBufferSpan bufferSpan, HexSpanSelectionFlags flags, bool clipToViewport, Thickness padding)
		{
			return this.GetMarkerGeometry(bufferSpan, flags, clipToViewport, padding, true);
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x000A1D1C File Offset: 0x0009FF1C
		public override Geometry GetTextMarkerGeometry(HexBufferSpan bufferSpan, HexSpanSelectionFlags flags)
		{
			return this.GetMarkerGeometry(bufferSpan, flags, false, HexMarkerHelper.TextMarkerPadding, false);
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x000A1D2D File Offset: 0x0009FF2D
		public override Geometry GetTextMarkerGeometry(HexBufferSpan bufferSpan, HexSpanSelectionFlags flags, bool clipToViewport, Thickness padding)
		{
			return this.GetMarkerGeometry(bufferSpan, flags, clipToViewport, padding, false);
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x000A1D3C File Offset: 0x0009FF3C
		private Geometry GetMarkerGeometry(HexBufferSpan bufferSpan, HexSpanSelectionFlags flags, bool clipToViewport, Thickness padding, bool isLineGeometry)
		{
			if (bufferSpan.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			bool createOutlinedPath = false;
			PathGeometry geo = null;
			Collection<TextBounds> textBounds = this.GetNormalizedTextBounds(bufferSpan, flags);
			HexMarkerHelper.AddGeometries(this.hexView, textBounds, isLineGeometry, clipToViewport, padding, 0.0, ref geo, ref createOutlinedPath);
			if (createOutlinedPath)
			{
				geo = geo.GetOutlinedPathGeometry();
			}
			if (geo != null && geo.CanFreeze)
			{
				geo.Freeze();
			}
			return geo;
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x000A1DAA File Offset: 0x0009FFAA
		public override Geometry GetMarkerGeometry(HexBufferSpan bufferSpan, HexSpanSelectionFlags flags)
		{
			if (bufferSpan.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			if (HexMarkerHelper.IsMultiLineSpan(this.hexView, bufferSpan))
			{
				return this.GetLineMarkerGeometry(bufferSpan, flags);
			}
			return this.GetTextMarkerGeometry(bufferSpan, flags);
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x000A1DE8 File Offset: 0x0009FFE8
		public override Geometry GetMarkerGeometry(HexBufferSpan bufferSpan, HexSpanSelectionFlags flags, bool clipToViewport, Thickness padding)
		{
			if (bufferSpan.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			if (HexMarkerHelper.IsMultiLineSpan(this.hexView, bufferSpan))
			{
				return this.GetLineMarkerGeometry(bufferSpan, flags, clipToViewport, padding);
			}
			return this.GetTextMarkerGeometry(bufferSpan, flags, clipToViewport, padding);
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x000A1E34 File Offset: 0x000A0034
		public override Collection<TextBounds> GetNormalizedTextBounds(HexBufferSpan bufferSpan, HexSpanSelectionFlags flags)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfHexViewLineCollectionImpl");
			}
			if (bufferSpan.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			HexBufferSpan? span = this.FormattedSpan.Overlap(bufferSpan);
			List<TextBounds> list = new List<TextBounds>();
			if (span == null)
			{
				return new Collection<TextBounds>(list);
			}
			bool found = false;
			for (int i = 0; i < this.lines.Count; i++)
			{
				WpfHexViewLine line = this.lines[i];
				if (line.IntersectsBufferSpan(span.Value))
				{
					found = true;
					list.AddRange(line.GetNormalizedTextBounds(span.Value, flags));
				}
				else if (found)
				{
					break;
				}
			}
			return new Collection<TextBounds>(list);
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x000A1EF1 File Offset: 0x000A00F1
		public override HexViewLine GetHexViewLineContainingBufferPosition(HexBufferPoint bufferPosition)
		{
			return this.GetWpfHexViewLineContainingBufferPosition(bufferPosition);
		}

		// Token: 0x0600265B RID: 9819 RVA: 0x000A1EFC File Offset: 0x000A00FC
		public override WpfHexViewLine GetWpfHexViewLineContainingBufferPosition(HexBufferPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfHexViewLineCollectionImpl");
			}
			if (bufferPosition.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			foreach (WpfHexViewLine line in this.lines)
			{
				if (line.ContainsBufferPosition(bufferPosition))
				{
					return line;
				}
			}
			return null;
		}

		// Token: 0x0600265C RID: 9820 RVA: 0x000A1F80 File Offset: 0x000A0180
		public override HexViewLine GetHexViewLineContainingYCoordinate(double y)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfHexViewLineCollectionImpl");
			}
			if (double.IsNaN(y))
			{
				throw new ArgumentOutOfRangeException("y");
			}
			foreach (WpfHexViewLine line in this.lines)
			{
				if (line.Top <= y && y < line.Bottom)
				{
					return line;
				}
			}
			return null;
		}

		// Token: 0x0600265D RID: 9821 RVA: 0x000A2008 File Offset: 0x000A0208
		public override Collection<HexViewLine> GetHexViewLinesIntersectingSpan(HexBufferSpan bufferSpan)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfHexViewLineCollectionImpl");
			}
			if (bufferSpan.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			Collection<HexViewLine> coll = new Collection<HexViewLine>();
			for (int i = 0; i < this.lines.Count; i++)
			{
				WpfHexViewLine line = this.lines[i];
				if (line.IntersectsBufferSpan(bufferSpan))
				{
					coll.Add(line);
				}
				else if (coll.Count > 0)
				{
					break;
				}
			}
			return coll;
		}

		// Token: 0x0600265E RID: 9822 RVA: 0x000A2087 File Offset: 0x000A0287
		public void Invalidate()
		{
			this.isValid = false;
		}

		// Token: 0x04000EE7 RID: 3815
		private readonly WpfHexView hexView;

		// Token: 0x04000EE8 RID: 3816
		private readonly ReadOnlyCollection<WpfHexViewLine> lines;

		// Token: 0x04000EE9 RID: 3817
		private readonly HexBufferSpan formattedSpan;

		// Token: 0x04000EEA RID: 3818
		private bool isValid;
	}
}
