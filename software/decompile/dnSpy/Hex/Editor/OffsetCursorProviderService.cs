using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000464 RID: 1124
	internal abstract class OffsetCursorProviderService
	{
		// Token: 0x0600257C RID: 9596
		public abstract OffsetCursorProvider Get(WpfHexView wpfHexView);
	}
}
