using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000579 RID: 1401
	[ExportMenuItem(Header = "res:OpenContainingFolderCommand", Group = "11000,15776535-8A1D-4255-8C3D-331163324C7C", Order = 30.0)]
	internal sealed class OpenContainingFolderCtxMenuCommand : MenuItemBase
	{
		// Token: 0x06002C6E RID: 11374 RVA: 0x000B4DD4 File Offset: 0x000B2FD4
		public override bool IsVisible(IMenuItemContext context)
		{
			return OpenContainingFolderCtxMenuCommand.GetFilename(context) != null;
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x000B4DE0 File Offset: 0x000B2FE0
		private static string GetFilename(IMenuItemContext context)
		{
			if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_DOCUMENTS_TREEVIEW_GUID))
			{
				return null;
			}
			TreeNodeData[] nodes = context.Find<TreeNodeData[]>();
			if (nodes == null || nodes.Length != 1)
			{
				return null;
			}
			DsDocumentNode dsDocumentNode = nodes[0] as DsDocumentNode;
			string text;
			if (dsDocumentNode == null)
			{
				text = null;
			}
			else
			{
				IDsDocument document = dsDocumentNode.Document;
				text = ((document != null) ? document.Filename : null);
			}
			string filename = text;
			if (!File.Exists(filename))
			{
				return null;
			}
			return filename;
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x000B4E54 File Offset: 0x000B3054
		public override void Execute(IMenuItemContext context)
		{
			string filename = OpenContainingFolderCtxMenuCommand.GetFilename(context);
			if (filename == null)
			{
				return;
			}
			string args = "/select," + filename;
			try
			{
				Process.Start(new ProcessStartInfo("explorer.exe", args)
				{
					UseShellExecute = false
				});
			}
			catch (IOException)
			{
			}
			catch (Win32Exception)
			{
			}
		}
	}
}
