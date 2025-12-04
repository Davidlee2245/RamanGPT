using System;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000411 RID: 1041
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-BottomRightCorner")]
	[Name("BottomRightCornerMargin")]
	[TextViewRole("hex-Interactive")]
	[GridCellLength(1.0)]
	[GridUnitType(GridUnitType.Star)]
	internal sealed class BottomRightCornerMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x060022AD RID: 8877 RVA: 0x0008EFB6 File Offset: 0x0008D1B6
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new BottomRightCornerMargin(wpfHexViewHost);
		}
	}
}
