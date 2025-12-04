using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows.Threading;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Utilities;
using dnSpy.Documents.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000572 RID: 1394
	[ExportMenuItem(OwnerGuid = "2C57024A-6226-486B-8DD7-202333BC848A", Group = "0,A8109840-1340-42BB-85C5-D753FD41AA86", Order = 0.0)]
	internal sealed class RecentFilesCommand : MenuItemBase, IMenuItemProvider
	{
		// Token: 0x06002C58 RID: 11352 RVA: 0x000B4B67 File Offset: 0x000B2D67
		[ImportingConstructor]
		private RecentFilesCommand(IDocumentTreeView documentTreeView, AssemblyExplorerMostRecentlyUsedList mruList)
		{
			this.documentTreeView = documentTreeView;
			this.mruList = mruList;
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x000B4B7D File Offset: 0x000B2D7D
		public override void Execute(IMenuItemContext context)
		{
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x000B4B80 File Offset: 0x000B2D80
		private static string GetHeader(int i, string filename)
		{
			string s;
			if (i == 10)
			{
				s = "1_0";
			}
			else if (i > 10)
			{
				s = i.ToString();
			}
			else
			{
				s = string.Format("_{0}", i);
			}
			return s + " " + UIUtilities.EscapeMenuItemHeader(RecentFilesCommand.GetShortFilename(filename));
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x000B4BD0 File Offset: 0x000B2DD0
		private static string GetShortFilename(string filename)
		{
			if (filename.Length > 100)
			{
				filename = "[...]" + filename.Substring(filename.Length - 100);
			}
			return filename;
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x000B4BF8 File Offset: 0x000B2DF8
		public IEnumerable<CreatedMenuItem> Create(IMenuItemContext context)
		{
			string[] files = this.mruList.RecentFiles;
			int num;
			for (int i = 0; i < files.Length; i = num + 1)
			{
				string filename = files[i];
				ExportMenuItemAttribute attr = new ExportMenuItemAttribute
				{
					Header = RecentFilesCommand.GetHeader(i + 1, filename)
				};
				RecentFilesCommand.MyMenuItem item = new RecentFilesCommand.MyMenuItem(delegate(IMenuItemContext ctx)
				{
					this.OpenFile(filename);
				});
				yield return new CreatedMenuItem(attr, item);
				num = i;
			}
			yield break;
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x000B4C08 File Offset: 0x000B2E08
		private void OpenFile(string filename)
		{
			IDsDocument document = this.documentTreeView.DocumentService.TryGetOrCreate(DsDocumentInfo.CreateDocument(filename), false);
			if (document == null)
			{
				return;
			}
			this.mruList.Add(document.Filename);
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				DsDocumentNode node = this.documentTreeView.FindNode(document);
				if (node != null)
				{
					this.documentTreeView.TreeView.SelectItems(new DsDocumentNode[]
					{
						node
					});
				}
			}));
		}

		// Token: 0x04001111 RID: 4369
		private const int MaxFilenameLength = 100;

		// Token: 0x04001112 RID: 4370
		private readonly IDocumentTreeView documentTreeView;

		// Token: 0x04001113 RID: 4371
		private readonly AssemblyExplorerMostRecentlyUsedList mruList;

		// Token: 0x02000B35 RID: 2869
		private sealed class MyMenuItem : MenuItemBase
		{
			// Token: 0x06004729 RID: 18217 RVA: 0x00106F85 File Offset: 0x00105185
			public MyMenuItem(Action<IMenuItemContext> action)
			{
				this.action = action;
			}

			// Token: 0x0600472A RID: 18218 RVA: 0x00106F94 File Offset: 0x00105194
			public override void Execute(IMenuItemContext context)
			{
				this.action(context);
			}

			// Token: 0x04002042 RID: 8258
			private readonly Action<IMenuItemContext> action;
		}
	}
}
