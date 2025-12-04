using System;
using System.ComponentModel;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Culture
{
	// Token: 0x020006B7 RID: 1719
	internal class CultureSettings : ViewModelBase, ICultureSettings, INotifyPropertyChanged
	{
		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06003418 RID: 13336 RVA: 0x000D0954 File Offset: 0x000CEB54
		// (set) Token: 0x06003419 RID: 13337 RVA: 0x000D095C File Offset: 0x000CEB5C
		public string UIName
		{
			get
			{
				return this.uiName;
			}
			set
			{
				if (this.uiName != value)
				{
					this.uiName = value;
					base.OnPropertyChanged("UIName");
				}
			}
		}

		// Token: 0x0400143C RID: 5180
		private string uiName = string.Empty;
	}
}
