using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200017F RID: 383
	internal sealed class WpfTextViewLineCollection : IWpfTextViewLineCollection, ITextViewLineCollection, IList<ITextViewLine>, ICollection<ITextViewLine>, IEnumerable<ITextViewLine>, IEnumerable
	{
		// Token: 0x06000CE7 RID: 3303 RVA: 0x0003BD38 File Offset: 0x00039F38
		public WpfTextViewLineCollection(IWpfTextView textView, ITextSnapshot snapshot, IList<IWpfTextViewLine> lines)
		{
			if (lines == null)
			{
				throw new ArgumentNullException("lines");
			}
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			if (snapshot == null)
			{
				throw new ArgumentNullException("snapshot");
			}
			this.snapshot = snapshot;
			this.lines = new ReadOnlyCollection<IWpfTextViewLine>(lines);
			this.IsValid = true;
			if (lines.Count == 0)
			{
				this.formattedSpan = new SnapshotSpan(snapshot, new Span(0, 0));
				return;
			}
			this.formattedSpan = new SnapshotSpan(lines[0].Start, lines[lines.Count - 1].EndIncludingLineBreak);
		}

		// Token: 0x17000330 RID: 816
		public IWpfTextViewLine this[int index]
		{
			get
			{
				return this.lines[index];
			}
		}

		// Token: 0x17000331 RID: 817
		ITextViewLine IList<ITextViewLine>.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x0003BDFC File Offset: 0x00039FFC
		public int Count
		{
			get
			{
				return this.lines.Count;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x0003BE09 File Offset: 0x0003A009
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x0003BE0C File Offset: 0x0003A00C
		public ReadOnlyCollection<IWpfTextViewLine> WpfTextViewLines
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLineCollection");
				}
				return this.lines;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x0003BE27 File Offset: 0x0003A027
		ITextViewLine ITextViewLineCollection.FirstVisibleLine
		{
			get
			{
				return this.FirstVisibleLine;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x0003BE2F File Offset: 0x0003A02F
		ITextViewLine ITextViewLineCollection.LastVisibleLine
		{
			get
			{
				return this.LastVisibleLine;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x0003BE38 File Offset: 0x0003A038
		public IWpfTextViewLine FirstVisibleLine
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLineCollection");
				}
				foreach (IWpfTextViewLine i in this.lines)
				{
					if (i.IsVisible())
					{
						return i;
					}
				}
				return this.lines[0];
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x0003BEAC File Offset: 0x0003A0AC
		public IWpfTextViewLine LastVisibleLine
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLineCollection");
				}
				for (int i = this.lines.Count - 1; i >= 0; i--)
				{
					IWpfTextViewLine j = this.lines[i];
					if (j.IsVisible())
					{
						return j;
					}
				}
				return this.lines[this.lines.Count - 1];
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0003BF13 File Offset: 0x0003A113
		public SnapshotSpan FormattedSpan
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLineCollection");
				}
				return this.formattedSpan;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x0003BF2E File Offset: 0x0003A12E
		// (set) Token: 0x06000CF4 RID: 3316 RVA: 0x0003BF36 File Offset: 0x0003A136
		public bool IsValid { get; private set; }

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0003BF40 File Offset: 0x0003A140
		public bool ContainsBufferPosition(SnapshotPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLineCollection");
			}
			if (bufferPosition.Snapshot != this.snapshot)
			{
				throw new ArgumentException();
			}
			return this.FormattedSpan.Contains(bufferPosition) || (this.lines.Count > 0 && this.lines[this.lines.Count - 1].ContainsBufferPosition(bufferPosition));
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0003BFBC File Offset: 0x0003A1BC
		public bool IntersectsBufferSpan(SnapshotSpan bufferSpan)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLineCollection");
			}
			if (bufferSpan.Snapshot != this.snapshot)
			{
				throw new ArgumentException();
			}
			return this.FormattedSpan.IntersectsWith(bufferSpan) || (this.lines.Count > 0 && this.lines[this.lines.Count - 1].IntersectsBufferSpan(bufferSpan));
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0003C038 File Offset: 0x0003A238
		public TextBounds GetCharacterBounds(SnapshotPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLineCollection");
			}
			if (bufferPosition.Snapshot != this.snapshot)
			{
				throw new ArgumentException();
			}
			IWpfTextViewLine textViewLineContainingBufferPosition = this.GetTextViewLineContainingBufferPosition(bufferPosition);
			if (textViewLineContainingBufferPosition == null)
			{
				throw new ArgumentOutOfRangeException("bufferPosition");
			}
			return textViewLineContainingBufferPosition.GetCharacterBounds(bufferPosition);
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0003C088 File Offset: 0x0003A288
		public int GetIndexOfTextLine(ITextViewLine textLine)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLineCollection");
			}
			if (textLine == null)
			{
				throw new ArgumentNullException("textLine");
			}
			for (int i = 0; i < this.lines.Count; i++)
			{
				if (this.lines[i] == textLine)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0003C0DE File Offset: 0x0003A2DE
		public Geometry GetLineMarkerGeometry(SnapshotSpan bufferSpan)
		{
			return this.GetMarkerGeometry(bufferSpan, false, MarkerHelper.LineMarkerPadding, true);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0003C0EE File Offset: 0x0003A2EE
		public Geometry GetLineMarkerGeometry(SnapshotSpan bufferSpan, bool clipToViewport, Thickness padding)
		{
			return this.GetMarkerGeometry(bufferSpan, clipToViewport, padding, true);
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0003C0FA File Offset: 0x0003A2FA
		public Geometry GetTextMarkerGeometry(SnapshotSpan bufferSpan)
		{
			return this.GetMarkerGeometry(bufferSpan, false, MarkerHelper.TextMarkerPadding, false);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0003C10A File Offset: 0x0003A30A
		public Geometry GetTextMarkerGeometry(SnapshotSpan bufferSpan, bool clipToViewport, Thickness padding)
		{
			return this.GetMarkerGeometry(bufferSpan, clipToViewport, padding, false);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0003C118 File Offset: 0x0003A318
		private Geometry GetMarkerGeometry(SnapshotSpan bufferSpan, bool clipToViewport, Thickness padding, bool isLineGeometry)
		{
			if (bufferSpan.Snapshot != this.snapshot)
			{
				throw new ArgumentException();
			}
			bool createOutlinedPath = false;
			PathGeometry geo = null;
			Collection<TextBounds> textBounds = this.GetNormalizedTextBounds(bufferSpan);
			MarkerHelper.AddGeometries(this.textView, textBounds, isLineGeometry, clipToViewport, padding, 0.0, ref geo, ref createOutlinedPath);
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

		// Token: 0x06000CFE RID: 3326 RVA: 0x0003C17F File Offset: 0x0003A37F
		public Geometry GetMarkerGeometry(SnapshotSpan bufferSpan)
		{
			if (bufferSpan.Snapshot != this.snapshot)
			{
				throw new ArgumentException();
			}
			if (MarkerHelper.IsMultiLineSpan(this.textView, bufferSpan))
			{
				return this.GetLineMarkerGeometry(bufferSpan);
			}
			return this.GetTextMarkerGeometry(bufferSpan);
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0003C1B3 File Offset: 0x0003A3B3
		public Geometry GetMarkerGeometry(SnapshotSpan bufferSpan, bool clipToViewport, Thickness padding)
		{
			if (bufferSpan.Snapshot != this.snapshot)
			{
				throw new ArgumentException();
			}
			if (MarkerHelper.IsMultiLineSpan(this.textView, bufferSpan))
			{
				return this.GetLineMarkerGeometry(bufferSpan, clipToViewport, padding);
			}
			return this.GetTextMarkerGeometry(bufferSpan, clipToViewport, padding);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0003C1EC File Offset: 0x0003A3EC
		public Collection<TextBounds> GetNormalizedTextBounds(SnapshotSpan bufferSpan)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLineCollection");
			}
			if (bufferSpan.Snapshot != this.snapshot)
			{
				throw new ArgumentException();
			}
			SnapshotSpan? span = this.FormattedSpan.Overlap(bufferSpan);
			List<TextBounds> list = new List<TextBounds>();
			if (span == null)
			{
				return new Collection<TextBounds>(list);
			}
			bool found = false;
			for (int i = 0; i < this.lines.Count; i++)
			{
				IWpfTextViewLine line = this.lines[i];
				if (line.IntersectsBufferSpan(span.Value))
				{
					found = true;
					if (line.Start >= span.Value.Start && line.EndIncludingLineBreak <= span.Value.End)
					{
						list.Add(new TextBounds(line.Left, line.Top, line.Width, line.Height, line.TextTop, line.TextHeight));
					}
					else
					{
						list.AddRange(line.GetNormalizedTextBounds(span.Value));
					}
				}
				else if (found)
				{
					break;
				}
			}
			return new Collection<TextBounds>(list);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0003C328 File Offset: 0x0003A528
		public SnapshotSpan GetTextElementSpan(SnapshotPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLineCollection");
			}
			if (bufferPosition.Snapshot != this.snapshot)
			{
				throw new ArgumentException();
			}
			IWpfTextViewLine textViewLineContainingBufferPosition = this.GetTextViewLineContainingBufferPosition(bufferPosition);
			if (textViewLineContainingBufferPosition == null)
			{
				throw new ArgumentOutOfRangeException("bufferPosition");
			}
			return textViewLineContainingBufferPosition.GetTextElementSpan(bufferPosition);
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0003C378 File Offset: 0x0003A578
		ITextViewLine ITextViewLineCollection.GetTextViewLineContainingBufferPosition(SnapshotPoint bufferPosition)
		{
			return this.GetTextViewLineContainingBufferPosition(bufferPosition);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0003C384 File Offset: 0x0003A584
		public IWpfTextViewLine GetTextViewLineContainingBufferPosition(SnapshotPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLineCollection");
			}
			if (bufferPosition.Snapshot != this.snapshot)
			{
				throw new ArgumentException();
			}
			foreach (IWpfTextViewLine line in this.lines)
			{
				if (line.ContainsBufferPosition(bufferPosition))
				{
					return line;
				}
			}
			return null;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0003C404 File Offset: 0x0003A604
		public ITextViewLine GetTextViewLineContainingYCoordinate(double y)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLineCollection");
			}
			if (double.IsNaN(y))
			{
				throw new ArgumentOutOfRangeException("y");
			}
			foreach (IWpfTextViewLine line in this.lines)
			{
				if (line.Top <= y && y < line.Bottom)
				{
					return line;
				}
			}
			return null;
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0003C48C File Offset: 0x0003A68C
		public Collection<ITextViewLine> GetTextViewLinesIntersectingSpan(SnapshotSpan bufferSpan)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLineCollection");
			}
			if (bufferSpan.Snapshot != this.snapshot)
			{
				throw new ArgumentException();
			}
			Collection<ITextViewLine> coll = new Collection<ITextViewLine>();
			for (int i = 0; i < this.lines.Count; i++)
			{
				IWpfTextViewLine line = this.lines[i];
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

		// Token: 0x06000D06 RID: 3334 RVA: 0x0003C508 File Offset: 0x0003A708
		public void CopyTo(ITextViewLine[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			for (int i = 0; i < this.lines.Count; i++)
			{
				array[arrayIndex + i] = this.lines[i];
			}
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0003C54A File Offset: 0x0003A74A
		public bool Contains(ITextViewLine item)
		{
			return this.IndexOf(item) >= 0;
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0003C559 File Offset: 0x0003A759
		public int IndexOf(ITextViewLine item)
		{
			return this.lines.IndexOf(item as IWpfTextViewLine);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0003C56C File Offset: 0x0003A76C
		public void Add(ITextViewLine item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0003C573 File Offset: 0x0003A773
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0003C57A File Offset: 0x0003A77A
		public void Insert(int index, ITextViewLine item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0003C581 File Offset: 0x0003A781
		public bool Remove(ITextViewLine item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0003C588 File Offset: 0x0003A788
		public void RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0003C58F File Offset: 0x0003A78F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0003C597 File Offset: 0x0003A797
		public IEnumerator<ITextViewLine> GetEnumerator()
		{
			return this.lines.GetEnumerator();
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0003C5A4 File Offset: 0x0003A7A4
		public void Invalidate()
		{
			this.IsValid = false;
		}

		// Token: 0x0400048E RID: 1166
		private readonly IWpfTextView textView;

		// Token: 0x0400048F RID: 1167
		private readonly ReadOnlyCollection<IWpfTextViewLine> lines;

		// Token: 0x04000490 RID: 1168
		private readonly ITextSnapshot snapshot;

		// Token: 0x04000491 RID: 1169
		private readonly SnapshotSpan formattedSpan;
	}
}
