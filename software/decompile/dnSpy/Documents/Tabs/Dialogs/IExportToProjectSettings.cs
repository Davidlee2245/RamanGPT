using System;
using System.ComponentModel;
using dnSpy.Decompiler.MSBuild;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200065C RID: 1628
	internal interface IExportToProjectSettings : INotifyPropertyChanged
	{
		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06003130 RID: 12592
		// (set) Token: 0x06003131 RID: 12593
		ProjectVersion ProjectVersion { get; set; }
	}
}
