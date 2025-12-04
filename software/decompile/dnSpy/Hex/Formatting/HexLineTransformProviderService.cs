using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x0200039D RID: 925
	internal abstract class HexLineTransformProviderService
	{
		// Token: 0x06001F82 RID: 8066
		public abstract HexLineTransformProvider Create(WpfHexView hexView, bool removeExtraTextLineVerticalPixels);
	}
}
