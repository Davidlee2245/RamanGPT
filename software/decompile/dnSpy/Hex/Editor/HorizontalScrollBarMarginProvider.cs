using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000459 RID: 1113
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-HorizontalScrollBarContainer")]
	[Name("hex-HorizontalScrollBar")]
	[TextViewRole("hex-Interactive")]
	internal sealed class HorizontalScrollBarMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x0600254D RID: 9549 RVA: 0x0009D65E File Offset: 0x0009B85E
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new HorizontalScrollBarMargin(wpfHexViewHost);
		}
	}
}
