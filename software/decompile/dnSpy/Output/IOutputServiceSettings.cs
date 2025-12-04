using System;
using System.ComponentModel;

namespace dnSpy.Output
{
	// Token: 0x0200024C RID: 588
	internal interface IOutputServiceSettings : INotifyPropertyChanged
	{
		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x0600160C RID: 5644
		Guid SelectedGuid { get; }
	}
}
