using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200046D RID: 1133
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-VerticalScrollBarContainer")]
	[Name("hex-VerticalScrollBar")]
	[TextViewRole("hex-Interactive")]
	internal sealed class VerticalScrollBarMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x06002599 RID: 9625 RVA: 0x0009E3F9 File Offset: 0x0009C5F9
		[ImportingConstructor]
		private VerticalScrollBarMarginProvider(HexScrollMapFactoryService scrollMapFactoryService)
		{
			this.scrollMapFactoryService = scrollMapFactoryService;
		}

		// Token: 0x0600259A RID: 9626 RVA: 0x0009E408 File Offset: 0x0009C608
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new VerticalScrollBarMargin(this.scrollMapFactoryService, wpfHexViewHost);
		}

		// Token: 0x04000E90 RID: 3728
		private readonly HexScrollMapFactoryService scrollMapFactoryService;
	}
}
