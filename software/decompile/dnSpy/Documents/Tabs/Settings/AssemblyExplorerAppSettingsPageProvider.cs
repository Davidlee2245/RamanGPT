using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Documents.TreeView;

namespace dnSpy.Documents.Tabs.Settings
{
	// Token: 0x020005E1 RID: 1505
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class AssemblyExplorerAppSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x06002EA3 RID: 11939 RVA: 0x000BCE05 File Offset: 0x000BB005
		[ImportingConstructor]
		private AssemblyExplorerAppSettingsPageProvider(DocumentTreeViewSettingsImpl documentTreeViewSettings)
		{
			this.documentTreeViewSettings = documentTreeViewSettings;
		}

		// Token: 0x06002EA4 RID: 11940 RVA: 0x000BCE14 File Offset: 0x000BB014
		public IEnumerable<AppSettingsPage> Create()
		{
			yield return new AssemblyExplorerAppSettingsPage(this.documentTreeViewSettings);
			yield break;
		}

		// Token: 0x040011DC RID: 4572
		private readonly DocumentTreeViewSettingsImpl documentTreeViewSettings;
	}
}
