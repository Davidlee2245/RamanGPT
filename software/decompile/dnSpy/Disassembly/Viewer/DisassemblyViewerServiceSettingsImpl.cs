using System;
using dnSpy.Contracts.Disassembly.Viewer;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x0200069C RID: 1692
	internal sealed class DisassemblyViewerServiceSettingsImpl : DisassemblyViewerServiceSettings
	{
		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x0600338C RID: 13196 RVA: 0x000CD890 File Offset: 0x000CBA90
		// (set) Token: 0x0600338D RID: 13197 RVA: 0x000CD898 File Offset: 0x000CBA98
		public override bool OpenNewTab
		{
			get
			{
				return this.openNewTab;
			}
			set
			{
				if (this.openNewTab != value)
				{
					this.openNewTab = value;
					base.OnPropertyChanged("OpenNewTab");
				}
			}
		}

		// Token: 0x040013EE RID: 5102
		private bool openNewTab = true;
	}
}
