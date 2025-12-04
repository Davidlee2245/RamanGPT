using System;
using System.ComponentModel;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200058F RID: 1423
	internal class DocumentTabServiceSettings : ViewModelBase, IDocumentTabServiceSettings, INotifyPropertyChanged
	{
		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06002D18 RID: 11544 RVA: 0x000B7D69 File Offset: 0x000B5F69
		// (set) Token: 0x06002D19 RID: 11545 RVA: 0x000B7D71 File Offset: 0x000B5F71
		public bool RestoreTabs
		{
			get
			{
				return this.restoreTabs;
			}
			set
			{
				if (this.restoreTabs != value)
				{
					this.restoreTabs = value;
					base.OnPropertyChanged("RestoreTabs");
				}
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06002D1A RID: 11546 RVA: 0x000B7D8E File Offset: 0x000B5F8E
		// (set) Token: 0x06002D1B RID: 11547 RVA: 0x000B7D96 File Offset: 0x000B5F96
		public bool DecompileFullType
		{
			get
			{
				return this.decompileFullType;
			}
			set
			{
				if (this.decompileFullType != value)
				{
					this.decompileFullType = value;
					base.OnPropertyChanged("DecompileFullType");
				}
			}
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x000B7DB3 File Offset: 0x000B5FB3
		public DocumentTabServiceSettings Clone()
		{
			return this.CopyTo(new DocumentTabServiceSettings());
		}

		// Token: 0x06002D1D RID: 11549 RVA: 0x000B7DC0 File Offset: 0x000B5FC0
		public DocumentTabServiceSettings CopyTo(DocumentTabServiceSettings other)
		{
			other.RestoreTabs = this.RestoreTabs;
			other.DecompileFullType = this.DecompileFullType;
			return other;
		}

		// Token: 0x04001154 RID: 4436
		private bool restoreTabs = true;

		// Token: 0x04001155 RID: 4437
		private bool decompileFullType = true;
	}
}
