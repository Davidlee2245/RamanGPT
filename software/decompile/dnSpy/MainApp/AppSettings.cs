using System;
using dnSpy.Contracts.MVVM;

namespace dnSpy.MainApp
{
	// Token: 0x0200027C RID: 636
	internal class AppSettings : ViewModelBase
	{
		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060016F1 RID: 5873 RVA: 0x0005C691 File Offset: 0x0005A891
		// (set) Token: 0x060016F2 RID: 5874 RVA: 0x0005C699 File Offset: 0x0005A899
		public bool AllowMoreThanOneInstance
		{
			get
			{
				return this.allowMoreThanOneInstance;
			}
			set
			{
				if (this.allowMoreThanOneInstance != value)
				{
					this.allowMoreThanOneInstance = value;
					base.OnPropertyChanged("AllowMoreThanOneInstance");
				}
			}
		}

		// Token: 0x04000897 RID: 2199
		private bool allowMoreThanOneInstance = true;
	}
}
