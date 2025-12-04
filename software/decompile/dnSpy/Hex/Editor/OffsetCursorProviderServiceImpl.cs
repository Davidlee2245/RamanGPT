using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000465 RID: 1125
	[Export(typeof(OffsetCursorProviderService))]
	internal sealed class OffsetCursorProviderServiceImpl : OffsetCursorProviderService
	{
		// Token: 0x0600257E RID: 9598 RVA: 0x0009DF0A File Offset: 0x0009C10A
		public override OffsetCursorProvider Get(WpfHexView wpfHexView)
		{
			return wpfHexView.Properties.GetOrCreateSingletonProperty<OffsetCursorProvider>(typeof(OffsetCursorProvider), () => new OffsetCursorProvider());
		}
	}
}
