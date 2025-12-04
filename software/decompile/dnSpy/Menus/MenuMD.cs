using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Menus
{
	// Token: 0x0200026D RID: 621
	internal sealed class MenuMD
	{
		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06001672 RID: 5746 RVA: 0x0005953E File Offset: 0x0005773E
		public IMenu Menu
		{
			get
			{
				return this.lazy.Value;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06001673 RID: 5747 RVA: 0x0005954B File Offset: 0x0005774B
		public IMenuMetadata Metadata
		{
			get
			{
				return this.lazy.Metadata;
			}
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x00059558 File Offset: 0x00057758
		public MenuMD(Lazy<IMenu, IMenuMetadata> lazy)
		{
			this.lazy = lazy;
		}

		// Token: 0x04000851 RID: 2129
		private readonly Lazy<IMenu, IMenuMetadata> lazy;
	}
}
