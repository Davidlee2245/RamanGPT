using System;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.FontCache
{
	// Token: 0x020002CD RID: 717
	internal class FontSourceFactory : IFontSourceFactory
	{
		// Token: 0x06001E80 RID: 7808 RVA: 0x000E46F3 File Offset: 0x000E2CF3
		public IFontSource Create(string uriString)
		{
			return new FontSource(new Uri(uriString), false);
		}
	}
}
