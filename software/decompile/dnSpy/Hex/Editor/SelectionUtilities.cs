using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000468 RID: 1128
	internal static class SelectionUtilities
	{
		// Token: 0x06002587 RID: 9607 RVA: 0x0009E018 File Offset: 0x0009C218
		public static HexBufferSpan GetLineAnchorSpan(HexSelection selection)
		{
			if (selection == null)
			{
				throw new ArgumentNullException("selection");
			}
			if (selection.IsEmpty)
			{
				return selection.HexView.Caret.ContainingHexViewLine.BufferSpan;
			}
			HexBufferSpan anchorExtent = selection.HexView.GetHexViewLineContainingBufferPosition(selection.AnchorPoint).BufferSpan;
			if (selection.AnchorPoint >= selection.ActivePoint && anchorExtent.Start == selection.AnchorPoint && selection.AnchorPoint > selection.HexView.BufferLines.BufferStart)
			{
				anchorExtent = selection.HexView.GetHexViewLineContainingBufferPosition(selection.AnchorPoint - 1).BufferSpan;
			}
			return anchorExtent;
		}
	}
}
