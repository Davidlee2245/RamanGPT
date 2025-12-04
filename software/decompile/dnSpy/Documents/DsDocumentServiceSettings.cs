using System;
using System.ComponentModel;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents
{
	// Token: 0x02000507 RID: 1287
	internal class DsDocumentServiceSettings : ViewModelBase, IDsDocumentServiceSettings, INotifyPropertyChanged
	{
		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x060029AD RID: 10669 RVA: 0x000ACFFE File Offset: 0x000AB1FE
		// (set) Token: 0x060029AE RID: 10670 RVA: 0x000AD006 File Offset: 0x000AB206
		public bool UseMemoryMappedIO
		{
			get
			{
				return this.useMemoryMappedIO;
			}
			set
			{
				if (this.useMemoryMappedIO != value)
				{
					this.useMemoryMappedIO = value;
					base.OnPropertyChanged("UseMemoryMappedIO");
				}
			}
		}

		// Token: 0x04001010 RID: 4112
		private bool useMemoryMappedIO;
	}
}
