using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000462 RID: 1122
	[Export(typeof(HexCursorProviderFactory))]
	[TextViewRole("hex-Interactive")]
	internal sealed class OffsetHexCursorProviderFactory : HexCursorProviderFactory
	{
		// Token: 0x06002575 RID: 9589 RVA: 0x0009DE1D File Offset: 0x0009C01D
		[ImportingConstructor]
		private OffsetHexCursorProviderFactory(OffsetCursorProviderService offsetCursorProviderService)
		{
			this.offsetCursorProviderService = offsetCursorProviderService;
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x0009DE2C File Offset: 0x0009C02C
		public override HexCursorProvider Create(WpfHexView wpfHexView)
		{
			return new OffsetHexCursorProvider(this.offsetCursorProviderService.Get(wpfHexView));
		}

		// Token: 0x04000E82 RID: 3714
		private readonly OffsetCursorProviderService offsetCursorProviderService;
	}
}
