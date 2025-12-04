using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x0200048A RID: 1162
	internal abstract class HexViewSearchServiceProvider
	{
		// Token: 0x0600275D RID: 10077
		public abstract HexViewSearchService Get(WpfHexView wpfHexView);
	}
}
