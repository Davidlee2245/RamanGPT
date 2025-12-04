using System;
using System.ComponentModel;

namespace dnSpy.Decompiler
{
	// Token: 0x020006A9 RID: 1705
	internal interface IDecompilerServiceSettings : INotifyPropertyChanged
	{
		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060033C8 RID: 13256
		Guid LanguageGuid { get; }
	}
}
