using System;
using System.ComponentModel;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Decompiler
{
	// Token: 0x020006AA RID: 1706
	internal class DecompilerServiceSettings : ViewModelBase, IDecompilerServiceSettings, INotifyPropertyChanged
	{
		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x060033C9 RID: 13257 RVA: 0x000CF685 File Offset: 0x000CD885
		// (set) Token: 0x060033CA RID: 13258 RVA: 0x000CF68D File Offset: 0x000CD88D
		public Guid LanguageGuid
		{
			get
			{
				return this.languageGuid;
			}
			set
			{
				if (this.languageGuid != value)
				{
					this.languageGuid = value;
					base.OnPropertyChanged("LanguageGuid");
				}
			}
		}

		// Token: 0x04001427 RID: 5159
		private Guid languageGuid = DecompilerConstants.LANGUAGE_CSHARP;
	}
}
