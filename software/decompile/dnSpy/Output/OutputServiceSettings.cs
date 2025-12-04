using System;
using System.ComponentModel;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Output
{
	// Token: 0x0200024D RID: 589
	internal class OutputServiceSettings : ViewModelBase, IOutputServiceSettings, INotifyPropertyChanged
	{
		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x00058931 File Offset: 0x00056B31
		// (set) Token: 0x0600160E RID: 5646 RVA: 0x00058939 File Offset: 0x00056B39
		public Guid SelectedGuid
		{
			get
			{
				return this.selectedGuid;
			}
			set
			{
				if (this.selectedGuid != value)
				{
					this.selectedGuid = value;
					base.OnPropertyChanged("SelectedGuid");
				}
			}
		}

		// Token: 0x0400082A RID: 2090
		private Guid selectedGuid = Guid.Empty;
	}
}
