using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000460 RID: 1120
	[Export(typeof(HexMouseProcessorProvider))]
	[TextViewRole("hex-Interactive")]
	[Name("Offset Mouse Cursor Provider")]
	internal sealed class OffsetHexMouseProcessorProvider : HexMouseProcessorProvider
	{
		// Token: 0x0600256C RID: 9580 RVA: 0x0009DD0E File Offset: 0x0009BF0E
		[ImportingConstructor]
		private OffsetHexMouseProcessorProvider(OffsetCursorProviderService offsetCursorProviderService)
		{
			this.offsetCursorProviderService = offsetCursorProviderService;
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x0009DD1D File Offset: 0x0009BF1D
		public override HexMouseProcessor GetAssociatedProcessor(WpfHexView wpfHexView)
		{
			return new OffsetHexMouseProcessor(this.offsetCursorProviderService.Get(wpfHexView), wpfHexView);
		}

		// Token: 0x04000E7F RID: 3711
		private readonly OffsetCursorProviderService offsetCursorProviderService;
	}
}
