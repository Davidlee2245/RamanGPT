using System;
using System.ComponentModel;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200058E RID: 1422
	internal interface IDocumentTabServiceSettings : INotifyPropertyChanged
	{
		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06002D14 RID: 11540
		// (set) Token: 0x06002D15 RID: 11541
		bool RestoreTabs { get; set; }

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06002D16 RID: 11542
		// (set) Token: 0x06002D17 RID: 11543
		bool DecompileFullType { get; set; }
	}
}
