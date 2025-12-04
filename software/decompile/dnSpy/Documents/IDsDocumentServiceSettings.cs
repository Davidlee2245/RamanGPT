using System;
using System.ComponentModel;

namespace dnSpy.Documents
{
	// Token: 0x02000506 RID: 1286
	internal interface IDsDocumentServiceSettings : INotifyPropertyChanged
	{
		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x060029AB RID: 10667
		// (set) Token: 0x060029AC RID: 10668
		bool UseMemoryMappedIO { get; set; }
	}
}
