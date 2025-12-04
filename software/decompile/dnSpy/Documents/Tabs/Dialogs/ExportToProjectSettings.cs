using System;
using System.ComponentModel;
using dnSpy.Contracts.MVVM;
using dnSpy.Decompiler.MSBuild;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200065D RID: 1629
	internal class ExportToProjectSettings : ViewModelBase, IExportToProjectSettings, INotifyPropertyChanged
	{
		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06003132 RID: 12594 RVA: 0x000C7174 File Offset: 0x000C5374
		// (set) Token: 0x06003133 RID: 12595 RVA: 0x000C717C File Offset: 0x000C537C
		public ProjectVersion ProjectVersion
		{
			get
			{
				return this.projectVersion;
			}
			set
			{
				if (this.projectVersion != value)
				{
					this.projectVersion = value;
					base.OnPropertyChanged("ProjectVersion");
				}
			}
		}

		// Token: 0x040012E1 RID: 4833
		private ProjectVersion projectVersion = ProjectVersion.VS2010;
	}
}
