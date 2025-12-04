using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000EC RID: 236
	internal sealed class EditorPositionState
	{
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00024558 File Offset: 0x00022758
		public PositionAffinity CaretAffinity { get; }

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x00024560 File Offset: 0x00022760
		public int CaretVirtualSpaces { get; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x00024568 File Offset: 0x00022768
		public int CaretPosition { get; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x00024570 File Offset: 0x00022770
		public double ViewportLeft { get; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00024578 File Offset: 0x00022778
		public int TopLinePosition { get; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x00024580 File Offset: 0x00022780
		public double TopLineVerticalDistance { get; }

		// Token: 0x06000817 RID: 2071 RVA: 0x00024588 File Offset: 0x00022788
		public EditorPositionState(ITextView textView)
		{
			this.CaretAffinity = textView.Caret.Position.Affinity;
			this.CaretVirtualSpaces = textView.Caret.Position.VirtualBufferPosition.VirtualSpaces;
			this.CaretPosition = textView.Caret.Position.VirtualBufferPosition.Position;
			this.ViewportLeft = textView.ViewportLeft;
			ITextViewLine line = textView.TextViewLines.FirstVisibleLine;
			this.TopLinePosition = line.Start;
			this.TopLineVerticalDistance = line.Top - textView.ViewportTop;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00024637 File Offset: 0x00022837
		public EditorPositionState(PositionAffinity caretAffinity, int caretVirtualSpaces, int caretPosition, double viewportLeft, int topLinePosition, double topLineVerticalDistance)
		{
			this.CaretAffinity = caretAffinity;
			this.CaretVirtualSpaces = caretVirtualSpaces;
			this.CaretPosition = caretPosition;
			this.ViewportLeft = viewportLeft;
			this.TopLinePosition = topLinePosition;
			this.TopLineVerticalDistance = topLineVerticalDistance;
		}
	}
}
