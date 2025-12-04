using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000C5 RID: 197
	internal readonly struct BoxSelectionHelper
	{
		// Token: 0x06000738 RID: 1848 RVA: 0x000213A8 File Offset: 0x0001F5A8
		public BoxSelectionHelper(ITextSelection textSelection)
		{
			this.textSelection = textSelection;
			this.textSnapshot = textSelection.TextView.TextSnapshot;
			ITextViewLine anchorLine = textSelection.TextView.GetTextViewLineContainingBufferPosition(textSelection.AnchorPoint.Position);
			ITextViewLine textViewLineContainingBufferPosition = textSelection.TextView.GetTextViewLineContainingBufferPosition(textSelection.ActivePoint.Position);
			TextBounds anchorBounds = anchorLine.GetExtendedCharacterBounds(textSelection.AnchorPoint);
			TextBounds activeBounds = textViewLineContainingBufferPosition.GetExtendedCharacterBounds(textSelection.ActivePoint);
			if (anchorBounds.Left < activeBounds.Right)
			{
				this.xLeft = anchorBounds.Left;
				this.xRight = Math.Max(this.xLeft, activeBounds.Left);
				return;
			}
			this.xLeft = activeBounds.Left;
			this.xRight = Math.Max(this.xLeft, anchorBounds.Left);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00021474 File Offset: 0x0001F674
		public VirtualSnapshotSpan GetSpan(ITextViewLine line)
		{
			if (this.textSelection.TextView.TextSnapshot != this.textSnapshot)
			{
				throw new InvalidOperationException();
			}
			VirtualSnapshotPoint start = line.GetInsertionBufferPositionFromXCoordinate(this.xLeft);
			VirtualSnapshotPoint end = line.GetInsertionBufferPositionFromXCoordinate(this.xRight);
			if (start <= end)
			{
				return new VirtualSnapshotSpan(start, end);
			}
			return new VirtualSnapshotSpan(end, start);
		}

		// Token: 0x04000264 RID: 612
		private readonly ITextSelection textSelection;

		// Token: 0x04000265 RID: 613
		private readonly ITextSnapshot textSnapshot;

		// Token: 0x04000266 RID: 614
		private readonly double xLeft;

		// Token: 0x04000267 RID: 615
		private readonly double xRight;
	}
}
