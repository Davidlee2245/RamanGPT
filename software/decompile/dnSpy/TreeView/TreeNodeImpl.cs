using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.TreeView;
using ICSharpCode.TreeView;

namespace dnSpy.TreeView
{
	// Token: 0x0200000B RID: 11
	internal sealed class TreeNodeImpl : ITreeNode
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002918 File Offset: 0x00000B18
		public TreeViewImpl TreeView { get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002920 File Offset: 0x00000B20
		public DsSharpTreeNode Node
		{
			get
			{
				return this.nodeList.Node;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000292D File Offset: 0x00000B2D
		public TreeNodeData Data { get; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002935 File Offset: 0x00000B35
		public IEnumerable<TreeNodeData> DataChildren
		{
			get
			{
				return from a in this.Children
				select a.Data;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002961 File Offset: 0x00000B61
		public IList<ITreeNode> Children
		{
			get
			{
				return this.nodeList;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002969 File Offset: 0x00000B69
		public ITreeNode Parent
		{
			get
			{
				DsSharpTreeNode dsSharpTreeNode = (DsSharpTreeNode)this.nodeList.Node.Parent;
				if (dsSharpTreeNode == null)
				{
					return null;
				}
				return dsSharpTreeNode.TreeNodeImpl;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000048 RID: 72 RVA: 0x0000298B File Offset: 0x00000B8B
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002998 File Offset: 0x00000B98
		public bool LazyLoading
		{
			get
			{
				return this.Node.LazyLoading;
			}
			set
			{
				if (this.Node.LazyLoading != value)
				{
					this.Node.LazyLoading = value;
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000029B4 File Offset: 0x00000BB4
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000029C1 File Offset: 0x00000BC1
		public bool IsExpanded
		{
			get
			{
				return this.Node.IsExpanded;
			}
			set
			{
				this.Node.IsExpanded = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000029CF File Offset: 0x00000BCF
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000029DC File Offset: 0x00000BDC
		public bool IsHidden
		{
			get
			{
				return this.Node.IsHidden;
			}
			set
			{
				this.Node.IsHidden = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000029EA File Offset: 0x00000BEA
		public bool IsVisible
		{
			get
			{
				return this.Node.IsVisible;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000029F7 File Offset: 0x00000BF7
		ITreeView ITreeNode.TreeView
		{
			get
			{
				return this.TreeView;
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000029FF File Offset: 0x00000BFF
		public TreeNodeImpl(TreeViewImpl treeViewImpl, TreeNodeData data)
		{
			this.TreeView = treeViewImpl;
			this.nodeList = new SharpTreeNodeChildrenList(this);
			this.Data = data;
			this.Data.TreeNode = this;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002A2D File Offset: 0x00000C2D
		public void AddChild(ITreeNode node)
		{
			this.TreeView.AddSorted(this, node);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002A3C File Offset: 0x00000C3C
		public IEnumerable<ITreeNode> Descendants()
		{
			return from a in this.Node.Descendants()
			select ((DsSharpTreeNode)a).TreeNodeImpl;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002A6D File Offset: 0x00000C6D
		public IEnumerable<ITreeNode> DescendantsAndSelf()
		{
			return from a in this.Node.DescendantsAndSelf()
			select ((DsSharpTreeNode)a).TreeNodeImpl;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002A9E File Offset: 0x00000C9E
		public void RefreshUI()
		{
			this.Data.OnRefreshUI();
			this.Node.RefreshUI();
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002AB6 File Offset: 0x00000CB6
		public void EnsureChildrenLoaded()
		{
			this.Node.EnsureLazyChildren();
			this.Data.OnEnsureChildrenLoaded();
		}

		// Token: 0x0400000D RID: 13
		private readonly SharpTreeNodeChildrenList nodeList;
	}
}
