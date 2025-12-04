using System;
using System.IO;
using System.Linq;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200067D RID: 1661
	internal sealed class TabVM : ViewModelBase
	{
		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x0600322E RID: 12846 RVA: 0x000C9641 File Offset: 0x000C7841
		public IDocumentTab Tab { get; }

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x0600322F RID: 12847 RVA: 0x000C9649 File Offset: 0x000C7849
		public object NameObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06003230 RID: 12848 RVA: 0x000C964C File Offset: 0x000C784C
		public object ModuleObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06003231 RID: 12849 RVA: 0x000C964F File Offset: 0x000C784F
		public object PathObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06003232 RID: 12850 RVA: 0x000C9652 File Offset: 0x000C7852
		public string Name
		{
			get
			{
				return this.Tab.Content.Title;
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06003233 RID: 12851 RVA: 0x000C9664 File Offset: 0x000C7864
		public TabsVM Owner { get; }

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06003234 RID: 12852 RVA: 0x000C966C File Offset: 0x000C786C
		public string Module
		{
			get
			{
				if (this.document == null)
				{
					return string.Empty;
				}
				return System.IO.Path.GetFileName(this.document.Filename);
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06003235 RID: 12853 RVA: 0x000C968C File Offset: 0x000C788C
		public string Path
		{
			get
			{
				if (this.document == null)
				{
					return string.Empty;
				}
				return this.document.Filename;
			}
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x000C96A8 File Offset: 0x000C78A8
		public TabVM(TabsVM owner, IDocumentTab tab)
		{
			this.Owner = owner;
			this.Tab = tab;
			DsDocumentNode node = tab.Content.Nodes.FirstOrDefault<DocumentTreeNodeData>().GetDocumentNode();
			this.document = ((node != null) ? node.Document : null);
		}

		// Token: 0x04001350 RID: 4944
		private readonly IDsDocument document;
	}
}
