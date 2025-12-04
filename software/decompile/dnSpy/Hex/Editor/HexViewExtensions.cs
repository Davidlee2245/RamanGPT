using System;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000453 RID: 1107
	internal static class HexViewExtensions
	{
		// Token: 0x06002534 RID: 9524 RVA: 0x0009C869 File Offset: 0x0009AA69
		public static HexViewLine GetFirstFullyVisibleLine(this HexView hexView)
		{
			return hexView.HexViewLines.FirstOrDefault((HexViewLine a) => a.VisibilityState == VisibilityState.FullyVisible) ?? hexView.HexViewLines.FirstVisibleLine;
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x0009C8A4 File Offset: 0x0009AAA4
		public static HexViewLine GetLastFullyVisibleLine(this HexView hexView)
		{
			return hexView.HexViewLines.LastOrDefault((HexViewLine a) => a.VisibilityState == VisibilityState.FullyVisible) ?? hexView.HexViewLines.LastVisibleLine;
		}
	}
}
