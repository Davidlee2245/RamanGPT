using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000437 RID: 1079
	internal abstract class HexIntraTextAdornmentServiceProvider
	{
		// Token: 0x0600242F RID: 9263
		public abstract HexIntraTextAdornmentService Get(WpfHexView wpfHexView);
	}
}
