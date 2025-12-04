using System;
using System.Text;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000447 RID: 1095
	internal static class HexSelectionExtensions
	{
		// Token: 0x060024CF RID: 9423 RVA: 0x0009B378 File Offset: 0x00099578
		public static string GetText(this HexSelection selection)
		{
			HexBufferLineFormatter bufferLines = selection.HexView.BufferLines;
			HexBufferSpan span = selection.StreamSelectionSpan;
			StringBuilder sb = new StringBuilder();
			HexBufferPoint pos = span.Start;
			do
			{
				HexBufferLine line = bufferLines.GetLineFromPosition(pos);
				sb.AppendLine(line.GetText(span));
				pos = line.BufferEnd;
			}
			while (!(pos >= span.End));
			return sb.ToString();
		}
	}
}
