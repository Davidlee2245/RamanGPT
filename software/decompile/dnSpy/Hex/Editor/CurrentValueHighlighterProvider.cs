using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200041B RID: 1051
	internal abstract class CurrentValueHighlighterProvider
	{
		// Token: 0x060022E9 RID: 8937
		public abstract CurrentValueHighlighter Get(WpfHexView wpfHexView);
	}
}
