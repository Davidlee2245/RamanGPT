using System;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.FontCache
{
	// Token: 0x020002CC RID: 716
	internal class FontSourceCollectionFactory : IFontSourceCollectionFactory
	{
		// Token: 0x06001E7E RID: 7806 RVA: 0x000E46E5 File Offset: 0x000E2CE5
		public IFontSourceCollection Create(string uriString)
		{
			return new FontSourceCollection(new Uri(uriString), false);
		}
	}
}
