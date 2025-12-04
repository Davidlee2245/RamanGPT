using System;
using dnSpy.Contracts.MVVM;

namespace dnSpy.MainApp.Settings
{
	// Token: 0x020002C4 RID: 708
	internal sealed class FontCollection : ViewModelBase
	{
		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x0600183F RID: 6207 RVA: 0x0006078F File Offset: 0x0005E98F
		// (set) Token: 0x06001840 RID: 6208 RVA: 0x00060797 File Offset: 0x0005E997
		public FontFamilyVM[] FontFamilies
		{
			get
			{
				return this.fontFamilies;
			}
			set
			{
				if (this.fontFamilies != value)
				{
					this.fontFamilies = value;
					base.OnPropertyChanged("FontFamilies");
				}
			}
		}

		// Token: 0x04000929 RID: 2345
		private FontFamilyVM[] fontFamilies;
	}
}
