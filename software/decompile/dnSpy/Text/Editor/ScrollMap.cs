using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200014B RID: 331
	internal sealed class ScrollMap : IScrollMap, IVerticalFractionMap, IDisposable
	{
		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06000AB8 RID: 2744 RVA: 0x00031EB0 File Offset: 0x000300B0
		// (remove) Token: 0x06000AB9 RID: 2745 RVA: 0x00031EE8 File Offset: 0x000300E8
		public event EventHandler MappingChanged;

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x00031F1D File Offset: 0x0003011D
		public ITextView TextView { get; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x00031F25 File Offset: 0x00030125
		public bool AreElisionsExpanded { get; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x00031F2D File Offset: 0x0003012D
		public double Start
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00031F38 File Offset: 0x00030138
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x00031F40 File Offset: 0x00030140
		public double End { get; private set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00031F49 File Offset: 0x00030149
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x00031F51 File Offset: 0x00030151
		public double ThumbSize { get; private set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x00031F5A File Offset: 0x0003015A
		private bool IsWordWrap
		{
			get
			{
				return (this.TextView.Options.WordWrapStyle() & WordWrapStyles.WordWrap) > WordWrapStyles.None;
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00031F74 File Offset: 0x00030174
		public ScrollMap(ITextView textView, bool areElisionsExpanded)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.TextView = textView;
			this.AreElisionsExpanded = areElisionsExpanded;
			this.TextView.Options.OptionChanged += this.Options_OptionChanged;
			this.TextView.TextBuffer.ChangedLowPriority += this.TextBuffer_ChangedLowPriority;
			this.TextView.LayoutChanged += this.TextView_LayoutChanged;
			this.TextView.Closed += this.TextView_Closed;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0003200C File Offset: 0x0003020C
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			bool update = false;
			if (e.OldViewState.ViewportHeight != e.NewViewState.ViewportHeight)
			{
				update = true;
			}
			if (this.IsWordWrap && e.OldViewState.ViewportWidth != e.NewViewState.ViewportWidth)
			{
				update = true;
			}
			if (update)
			{
				this.UpdateCachedState();
			}
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00032060 File Offset: 0x00030260
		private void TextView_Closed(object sender, EventArgs e)
		{
			this.Dispose();
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00032068 File Offset: 0x00030268
		private void TextBuffer_ChangedLowPriority(object sender, TextContentChangedEventArgs e)
		{
			this.UpdateCachedState();
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00032070 File Offset: 0x00030270
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextView/WordWrapStyle")
			{
				this.UpdateCachedState();
			}
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0003208C File Offset: 0x0003028C
		private void UpdateCachedState()
		{
			this.End = this.GetCoordinateAtBufferPosition(new SnapshotPoint(this.TextView.TextSnapshot, this.TextView.TextSnapshot.Length));
			this.ThumbSize = this.TextView.ViewportHeight / this.TextView.LineHeight;
			EventHandler mappingChanged = this.MappingChanged;
			if (mappingChanged == null)
			{
				return;
			}
			mappingChanged(this, EventArgs.Empty);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x000320F8 File Offset: 0x000302F8
		public SnapshotPoint GetBufferPositionAtCoordinate(double coordinate)
		{
			coordinate -= this.Start;
			if (coordinate < 0.0)
			{
				coordinate = 0.0;
			}
			int lineNumber = (int)Math.Min(2147483647.0, coordinate);
			if (lineNumber >= this.TextView.TextSnapshot.LineCount)
			{
				lineNumber = this.TextView.TextSnapshot.LineCount - 1;
			}
			ITextSnapshotLine line = this.TextView.TextSnapshot.GetLineFromLineNumber(lineNumber);
			if (!this.IsWordWrap)
			{
				return line.Start;
			}
			double num = coordinate - (double)((int)coordinate);
			ITextViewLine viewLine = this.TextView.GetTextViewLineContainingBufferPosition(line.Start);
			int logicalLineNumber;
			int logicalLines = this.GetNumberOfLogicalLines(viewLine, out logicalLineNumber);
			logicalLineNumber = (int)Math.Round(num * (double)logicalLines, MidpointRounding.AwayFromZero);
			while (!viewLine.IsLastTextViewLineForSnapshotLine && logicalLineNumber-- > 0)
			{
				viewLine = this.TextView.GetTextViewLineContainingBufferPosition(viewLine.GetPointAfterLineBreak());
			}
			return viewLine.Start;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000321D8 File Offset: 0x000303D8
		public double GetCoordinateAtBufferPosition(SnapshotPoint bufferPosition)
		{
			if (bufferPosition.Snapshot != this.TextView.TextSnapshot)
			{
				throw new ArgumentException();
			}
			ITextSnapshotLine line;
			if (!this.IsWordWrap)
			{
				line = bufferPosition.GetContainingLine();
				return this.Start + (double)line.LineNumber;
			}
			ITextViewLine viewLine = this.TextView.GetTextViewLineContainingBufferPosition(bufferPosition);
			int logicalLineNumber;
			int logicalLines = this.GetNumberOfLogicalLines(viewLine, out logicalLineNumber);
			double fraction = (double)logicalLineNumber / (double)logicalLines;
			line = viewLine.Start.GetContainingLine();
			return this.Start + (double)line.LineNumber + fraction;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00032260 File Offset: 0x00030460
		private int GetNumberOfLogicalLines(ITextViewLine line, out int logicalLineNumber)
		{
			int count = 1;
			logicalLineNumber = 0;
			ITextViewLine i = line;
			while (!i.IsFirstTextViewLineForSnapshotLine)
			{
				i = this.TextView.GetTextViewLineContainingBufferPosition(i.Start - 1);
				count++;
				logicalLineNumber++;
			}
			i = line;
			while (!i.IsLastTextViewLineForSnapshotLine)
			{
				i = this.TextView.GetTextViewLineContainingBufferPosition(i.GetPointAfterLineBreak());
				count++;
			}
			return count;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x000322C4 File Offset: 0x000304C4
		public SnapshotPoint GetBufferPositionAtFraction(double fraction)
		{
			if (fraction < 0.0 || fraction > 1.0)
			{
				throw new ArgumentOutOfRangeException("fraction");
			}
			double length = this.End - this.Start;
			double coord = this.Start + fraction * length;
			return this.GetBufferPositionAtCoordinate(coord);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00032314 File Offset: 0x00030514
		public double GetFractionAtBufferPosition(SnapshotPoint bufferPosition)
		{
			if (bufferPosition.Snapshot != this.TextView.TextSnapshot)
			{
				throw new ArgumentException();
			}
			double length = this.End - this.Start;
			if (length == 0.0)
			{
				return 0.0;
			}
			double coord = this.GetCoordinateAtBufferPosition(bufferPosition);
			return Math.Min(Math.Max(0.0, (coord - this.Start) / length), 1.0);
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00032390 File Offset: 0x00030590
		public void Dispose()
		{
			this.TextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.TextView.TextBuffer.ChangedLowPriority -= this.TextBuffer_ChangedLowPriority;
			this.TextView.LayoutChanged -= this.TextView_LayoutChanged;
			this.TextView.Closed -= this.TextView_Closed;
		}
	}
}
