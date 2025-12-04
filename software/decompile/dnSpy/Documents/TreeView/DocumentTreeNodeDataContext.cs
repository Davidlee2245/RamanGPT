using System;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.TreeView.Text;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200051D RID: 1309
	internal sealed class DocumentTreeNodeDataContext : IDocumentTreeNodeDataContext
	{
		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06002A20 RID: 10784 RVA: 0x000AE3FF File Offset: 0x000AC5FF
		// (set) Token: 0x06002A21 RID: 10785 RVA: 0x000AE407 File Offset: 0x000AC607
		public IDocumentTreeView DocumentTreeView { get; private set; }

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06002A22 RID: 10786 RVA: 0x000AE410 File Offset: 0x000AC610
		// (set) Token: 0x06002A23 RID: 10787 RVA: 0x000AE418 File Offset: 0x000AC618
		public IDecompiler Decompiler { get; internal set; }

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06002A24 RID: 10788 RVA: 0x000AE421 File Offset: 0x000AC621
		// (set) Token: 0x06002A25 RID: 10789 RVA: 0x000AE429 File Offset: 0x000AC629
		public IResourceNodeFactory ResourceNodeFactory { get; private set; }

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06002A26 RID: 10790 RVA: 0x000AE432 File Offset: 0x000AC632
		// (set) Token: 0x06002A27 RID: 10791 RVA: 0x000AE43A File Offset: 0x000AC63A
		public IDocumentTreeNodeFilter Filter { get; private set; }

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x06002A28 RID: 10792 RVA: 0x000AE443 File Offset: 0x000AC643
		// (set) Token: 0x06002A29 RID: 10793 RVA: 0x000AE44B File Offset: 0x000AC64B
		public ITreeViewNodeTextElementProvider TreeViewNodeTextElementProvider { get; private set; }

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x06002A2A RID: 10794 RVA: 0x000AE454 File Offset: 0x000AC654
		// (set) Token: 0x06002A2B RID: 10795 RVA: 0x000AE45C File Offset: 0x000AC65C
		public int FilterVersion { get; set; }

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06002A2C RID: 10796 RVA: 0x000AE465 File Offset: 0x000AC665
		// (set) Token: 0x06002A2D RID: 10797 RVA: 0x000AE46D File Offset: 0x000AC66D
		public bool SyntaxHighlight { get; internal set; }

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06002A2E RID: 10798 RVA: 0x000AE476 File Offset: 0x000AC676
		// (set) Token: 0x06002A2F RID: 10799 RVA: 0x000AE47E File Offset: 0x000AC67E
		public bool SingleClickExpandsChildren { get; internal set; }

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x06002A30 RID: 10800 RVA: 0x000AE487 File Offset: 0x000AC687
		// (set) Token: 0x06002A31 RID: 10801 RVA: 0x000AE48F File Offset: 0x000AC68F
		public bool ShowAssemblyVersion { get; internal set; }

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06002A32 RID: 10802 RVA: 0x000AE498 File Offset: 0x000AC698
		// (set) Token: 0x06002A33 RID: 10803 RVA: 0x000AE4A0 File Offset: 0x000AC6A0
		public bool ShowAssemblyPublicKeyToken { get; internal set; }

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x06002A34 RID: 10804 RVA: 0x000AE4A9 File Offset: 0x000AC6A9
		// (set) Token: 0x06002A35 RID: 10805 RVA: 0x000AE4B1 File Offset: 0x000AC6B1
		public bool ShowToken { get; internal set; }

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x06002A36 RID: 10806 RVA: 0x000AE4BA File Offset: 0x000AC6BA
		// (set) Token: 0x06002A37 RID: 10807 RVA: 0x000AE4C2 File Offset: 0x000AC6C2
		public bool DeserializeResources { get; internal set; }

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06002A38 RID: 10808 RVA: 0x000AE4CB File Offset: 0x000AC6CB
		// (set) Token: 0x06002A39 RID: 10809 RVA: 0x000AE4D3 File Offset: 0x000AC6D3
		public bool CanDragAndDrop { get; set; }

		// Token: 0x06002A3A RID: 10810 RVA: 0x000AE4DC File Offset: 0x000AC6DC
		public DocumentTreeNodeDataContext(IDocumentTreeView documentTreeView, IResourceNodeFactory resourceNodeFactory, IDocumentTreeNodeFilter filter, ITreeViewNodeTextElementProvider treeViewNodeTextElementProvider)
		{
			this.DocumentTreeView = documentTreeView;
			this.ResourceNodeFactory = resourceNodeFactory;
			this.Filter = filter;
			this.TreeViewNodeTextElementProvider = treeViewNodeTextElementProvider;
			this.FilterVersion = 1;
			this.CanDragAndDrop = true;
			this.Decompiler = null;
		}

		// Token: 0x06002A3B RID: 10811 RVA: 0x000AE516 File Offset: 0x000AC716
		public void Clear()
		{
			this.DocumentTreeView = null;
			this.Decompiler = null;
			this.ResourceNodeFactory = null;
			this.Filter = null;
			this.TreeViewNodeTextElementProvider = null;
		}
	}
}
