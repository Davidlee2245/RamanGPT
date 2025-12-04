using System;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.TreeView;
using ICSharpCode.TreeView;

namespace dnSpy.TreeView
{
	// Token: 0x02000008 RID: 8
	internal sealed class DsSharpTreeNode : SharpTreeNode
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x0000227F File Offset: 0x0000047F
		public TreeNodeImpl TreeNodeImpl
		{
			get
			{
				return this.treeNodeImpl;
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002287 File Offset: 0x00000487
		public DsSharpTreeNode(TreeNodeImpl treeNodeImpl)
		{
			this.treeNodeImpl = treeNodeImpl;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002296 File Offset: 0x00000496
		public TreeNodeData Data
		{
			get
			{
				return this.treeNodeImpl.Data;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000022A4 File Offset: 0x000004A4
		public override object ExpandedIcon
		{
			get
			{
				return this.treeNodeImpl.Data.ExpandedIcon ?? this.treeNodeImpl.Data.Icon;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000022E9 File Offset: 0x000004E9
		public override object Icon
		{
			get
			{
				return this.treeNodeImpl.Data.Icon;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002300 File Offset: 0x00000500
		public override bool SingleClickExpandsChildren
		{
			get
			{
				return this.treeNodeImpl.Data.SingleClickExpandsChildren;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002312 File Offset: 0x00000512
		public override object Text
		{
			get
			{
				return this.treeNodeImpl.Data.Text;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002324 File Offset: 0x00000524
		public override object ToolTip
		{
			get
			{
				return this.treeNodeImpl.Data.ToolTip;
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002336 File Offset: 0x00000536
		protected override void LoadChildren()
		{
			this.treeNodeImpl.TreeView.AddChildren(this.treeNodeImpl);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001C RID: 28 RVA: 0x0000234E File Offset: 0x0000054E
		public override bool ShowExpander
		{
			get
			{
				return this.treeNodeImpl.Data.ShowExpander(base.ShowExpander);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002366 File Offset: 0x00000566
		public override Brush Foreground
		{
			get
			{
				return this.treeNodeImpl.TreeView.GetNodeForegroundBrush();
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002378 File Offset: 0x00000578
		public void RefreshUI()
		{
			base.RaisePropertyChanged("Icon");
			base.RaisePropertyChanged("ExpandedIcon");
			base.RaisePropertyChanged("ToolTip");
			base.RaisePropertyChanged("Text");
			base.RaisePropertyChanged("Foreground");
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000023B1 File Offset: 0x000005B1
		public sealed override bool IsCheckable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000023B4 File Offset: 0x000005B4
		public sealed override bool IsEditable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000023B7 File Offset: 0x000005B7
		public override void ActivateItem(RoutedEventArgs e)
		{
			e.Handled = this.treeNodeImpl.Data.Activate();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000023D0 File Offset: 0x000005D0
		protected override void OnChildrenChanged(NotifyCollectionChangedEventArgs e)
		{
			base.OnChildrenChanged(e);
			TreeNodeData[] array;
			if (e.NewItems != null && e.NewItems.Count != 0)
			{
				array = (from a in e.NewItems.OfType<DsSharpTreeNode>()
				select a.TreeNodeImpl.Data).ToArray<TreeNodeData>();
			}
			else
			{
				array = Array.Empty<TreeNodeData>();
			}
			TreeNodeData[] added = array;
			TreeNodeData[] array2;
			if (e.OldItems != null && e.OldItems.Count != 0)
			{
				array2 = (from a in e.OldItems.OfType<DsSharpTreeNode>()
				select a.TreeNodeImpl.Data).ToArray<TreeNodeData>();
			}
			else
			{
				array2 = Array.Empty<TreeNodeData>();
			}
			TreeNodeData[] removed = array2;
			this.treeNodeImpl.Data.OnChildrenChanged(added, removed);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002498 File Offset: 0x00000698
		protected override void OnIsVisibleChanged()
		{
			base.OnIsVisibleChanged();
			this.treeNodeImpl.Data.OnIsVisibleChanged();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000024B0 File Offset: 0x000006B0
		protected override void OnExpanding()
		{
			base.OnExpanding();
			this.treeNodeImpl.Data.OnIsExpandedChanged(true);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000024C9 File Offset: 0x000006C9
		protected override void OnCollapsing()
		{
			base.OnCollapsing();
			this.treeNodeImpl.Data.OnIsExpandedChanged(false);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000024E4 File Offset: 0x000006E4
		public override bool CanDrag(SharpTreeNode[] nodes)
		{
			return this.treeNodeImpl.Data.CanDrag((from a in nodes.OfType<DsSharpTreeNode>()
			select a.TreeNodeImpl.Data).ToArray<TreeNodeData>());
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002530 File Offset: 0x00000730
		public override void StartDrag(DependencyObject dragSource, SharpTreeNode[] nodes)
		{
			this.treeNodeImpl.Data.StartDrag(dragSource, (from a in nodes.OfType<DsSharpTreeNode>()
			select a.TreeNodeImpl.Data).ToArray<TreeNodeData>());
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002580 File Offset: 0x00000780
		public override IDataObject Copy(SharpTreeNode[] nodes)
		{
			return this.treeNodeImpl.Data.Copy((from a in nodes.OfType<DsSharpTreeNode>()
			select a.TreeNodeImpl.Data).ToArray<TreeNodeData>());
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000025CC File Offset: 0x000007CC
		public override bool CanDrop(DragEventArgs e, int index)
		{
			return this.treeNodeImpl.Data.CanDrop(e, index);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000025E0 File Offset: 0x000007E0
		public override void Drop(DragEventArgs e, int index)
		{
			this.treeNodeImpl.Data.Drop(e, index);
		}

		// Token: 0x04000008 RID: 8
		private readonly TreeNodeImpl treeNodeImpl;
	}
}
