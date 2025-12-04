using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Documents.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000571 RID: 1393
	[ExportMenuItem(OwnerGuid = "DC3B8109-21BB-40E8-9999-FC6526C3DD15", Guid = "2C57024A-6226-486B-8DD7-202333BC848A", Header = "res:RecentFilesCommand", Group = "1000,636D9C45-00A9-461F-8947-E01755929A5B", Order = 30.0)]
	internal sealed class RecentFilesCommandItem : MenuItemBase
	{
		// Token: 0x06002C55 RID: 11349 RVA: 0x000B4B45 File Offset: 0x000B2D45
		[ImportingConstructor]
		private RecentFilesCommandItem(AssemblyExplorerMostRecentlyUsedList mruList)
		{
			this.mruList = mruList;
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x000B4B54 File Offset: 0x000B2D54
		public override void Execute(IMenuItemContext context)
		{
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x000B4B56 File Offset: 0x000B2D56
		public override bool IsEnabled(IMenuItemContext context)
		{
			return this.mruList.RecentFiles.Length != 0;
		}

		// Token: 0x0400110F RID: 4367
		public const string Guid = "2C57024A-6226-486B-8DD7-202333BC848A";

		// Token: 0x04001110 RID: 4368
		private readonly AssemblyExplorerMostRecentlyUsedList mruList;
	}
}
