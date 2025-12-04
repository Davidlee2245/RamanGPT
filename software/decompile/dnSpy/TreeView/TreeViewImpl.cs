using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Themes;
using dnSpy.Contracts.TreeView;
using dnSpy.Controls;
using ICSharpCode.TreeView;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.TreeView
{
	// Token: 0x0200000C RID: 12
	internal sealed class TreeViewImpl : ITreeView, IDisposable, IStackedContentChild
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002ACE File Offset: 0x00000CCE
		public ITreeNode Root
		{
			get
			{
				return this.root;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002AD6 File Offset: 0x00000CD6
		public Guid Guid { get; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002ADE File Offset: 0x00000CDE
		public Control UIObject
		{
			get
			{
				return this.sharpTreeView;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002AE6 File Offset: 0x00000CE6
		object IStackedContentChild.UIObject
		{
			get
			{
				return this.sharpTreeView;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002AEE File Offset: 0x00000CEE
		public TreeNodeData SelectedItem
		{
			get
			{
				DsSharpTreeNode dsSharpTreeNode = this.sharpTreeView.SelectedItem as DsSharpTreeNode;
				if (dsSharpTreeNode == null)
				{
					return null;
				}
				return dsSharpTreeNode.TreeNodeImpl.Data;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002B10 File Offset: 0x00000D10
		public TreeNodeData[] SelectedItems
		{
			get
			{
				return TreeViewImpl.Convert(this.sharpTreeView.SelectedItems);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002B22 File Offset: 0x00000D22
		public TreeNodeData[] TopLevelSelection
		{
			get
			{
				return TreeViewImpl.Convert(this.sharpTreeView.GetTopLevelSelection());
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600005D RID: 93 RVA: 0x00002B34 File Offset: 0x00000D34
		// (remove) Token: 0x0600005E RID: 94 RVA: 0x00002B6C File Offset: 0x00000D6C
		public event EventHandler<TreeViewSelectionChangedEventArgs> SelectionChanged;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600005F RID: 95 RVA: 0x00002BA4 File Offset: 0x00000DA4
		// (remove) Token: 0x06000060 RID: 96 RVA: 0x00002BDC File Offset: 0x00000DDC
		public event EventHandler<TreeViewNodeRemovedEventArgs> NodeRemoved;

		// Token: 0x06000061 RID: 97 RVA: 0x00002C14 File Offset: 0x00000E14
		public TreeViewImpl(ITreeViewServiceImpl treeViewService, IThemeService themeService, IClassificationFormatMapService classificationFormatMapService, Guid guid, TreeViewOptions options)
		{
			this.Guid = guid;
			this.treeViewService = treeViewService;
			this.treeViewListener = options.TreeViewListener;
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap("UIMisc");
			this.classificationFormatMap.ClassificationFormatMappingChanged += this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.foregroundBrushResourceKey = (options.ForegroundBrushResourceKey ?? "TreeViewForeground");
			this.sharpTreeView = new SharpTreeView();
			this.sharpTreeView.SelectionChanged += this.SharpTreeView_SelectionChanged;
			this.sharpTreeView.CanDragAndDrop = options.CanDragAndDrop;
			this.sharpTreeView.AllowDrop = options.AllowDrop;
			this.sharpTreeView.AllowDropOrder = options.AllowDrop;
			VirtualizingPanel.SetIsVirtualizing(this.sharpTreeView, options.IsVirtualizing);
			VirtualizingPanel.SetVirtualizationMode(this.sharpTreeView, options.VirtualizationMode);
			AutomationPeerMemoryLeakWorkaround.SetInitialize(this.sharpTreeView, true);
			this.sharpTreeView.SelectionMode = options.SelectionMode;
			this.sharpTreeView.BorderThickness = new Thickness(0.0);
			this.sharpTreeView.ShowRoot = false;
			this.sharpTreeView.ShowLines = false;
			if (options.IsGridView)
			{
				this.sharpTreeView.SetResourceReference(ItemsControl.ItemContainerStyleProperty, SharpGridView.ItemContainerStyleKey);
				this.sharpTreeView.SetResourceReference(FrameworkElement.StyleProperty, "SharpTreeViewGridViewStyle");
			}
			else
			{
				this.sharpTreeView.ClearValue(ItemsControl.ItemContainerStyleProperty);
				this.sharpTreeView.SetResourceReference(FrameworkElement.StyleProperty, typeof(SharpTreeView));
			}
			this.sharpTreeView.GetPreviewInsideTextBackground = (() => themeService.Theme.GetColor(ColorType.SystemColorsHighlight).Background);
			this.sharpTreeView.GetPreviewInsideForeground = (() => themeService.Theme.GetColor(ColorType.SystemColorsHighlightText).Foreground);
			this.root = this.Create(options.RootNode ?? new TreeNodeDataImpl(new Guid("E0D1E8A9-4470-4CB8-8DD7-11708EA6ED44")));
			this.sharpTreeView.Root = this.root.Node;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002E22 File Offset: 0x00001022
		private void ClassificationFormatMap_ClassificationFormatMappingChanged(object sender, EventArgs e)
		{
			this.RefreshAllNodes();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002E2A File Offset: 0x0000102A
		void IDisposable.Dispose()
		{
			this.classificationFormatMap.ClassificationFormatMappingChanged -= this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.sharpTreeView.SelectionChanged -= this.SharpTreeView_SelectionChanged;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002E5A File Offset: 0x0000105A
		private void SharpTreeView_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			EventHandler<TreeViewSelectionChangedEventArgs> selectionChanged = this.SelectionChanged;
			if (selectionChanged == null)
			{
				return;
			}
			selectionChanged(this, TreeViewImpl.Convert(e));
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002E74 File Offset: 0x00001074
		private static TreeViewSelectionChangedEventArgs Convert(SelectionChangedEventArgs e)
		{
			TreeNodeData[] added = null;
			TreeNodeData[] removed = null;
			if (e.AddedItems != null)
			{
				added = TreeViewImpl.Convert(e.AddedItems);
			}
			if (e.RemovedItems != null)
			{
				removed = TreeViewImpl.Convert(e.RemovedItems);
			}
			return new TreeViewSelectionChangedEventArgs(added, removed);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002EB4 File Offset: 0x000010B4
		private static TreeNodeData[] Convert(IEnumerable list)
		{
			return (from DsSharpTreeNode a in list
			select a.TreeNodeImpl.Data).ToArray<TreeNodeData>();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002EE5 File Offset: 0x000010E5
		ITreeNode ITreeView.Create(TreeNodeData data)
		{
			return this.Create(data);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002EF0 File Offset: 0x000010F0
		private TreeNodeImpl Create(TreeNodeData data)
		{
			TreeNodeImpl impl = new TreeNodeImpl(this, data);
			if (this.treeViewListener != null)
			{
				this.treeViewListener.OnEvent(this, new TreeViewListenerEventArgs(TreeViewListenerEvent.NodeCreated, impl));
			}
			data.Initialize();
			if (!impl.LazyLoading)
			{
				this.AddChildren(impl);
			}
			return impl;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002F38 File Offset: 0x00001138
		internal void AddChildren(TreeNodeImpl impl)
		{
			foreach (TreeNodeData data in impl.Data.CreateChildren())
			{
				this.AddSorted(impl, this.Create(data));
			}
			foreach (ITreeNodeDataProvider treeNodeDataProvider in this.treeViewService.GetProviders(impl.Data.Guid))
			{
				TreeNodeDataProviderContext context = new TreeNodeDataProviderContext(impl);
				foreach (TreeNodeData data2 in treeNodeDataProvider.Create(context))
				{
					this.AddSorted(impl, this.Create(data2));
				}
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003024 File Offset: 0x00001224
		internal void AddSorted(TreeNodeImpl owner, ITreeNode node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node.TreeView != this)
			{
				throw new InvalidOperationException("You can only add a ITreeNode to a treeview that created it");
			}
			this.AddSorted(owner, (TreeNodeImpl)node);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003058 File Offset: 0x00001258
		internal void AddSorted(TreeNodeImpl owner, TreeNodeImpl impl)
		{
			ITreeNodeGroup group = impl.Data.TreeNodeGroup;
			if (group == null)
			{
				owner.Children.Add(impl);
				return;
			}
			int index = this.GetInsertIndex(owner, impl, group);
			owner.Children.Insert(index, impl);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003098 File Offset: 0x00001298
		private int GetInsertIndex(TreeNodeImpl owner, TreeNodeImpl impl, ITreeNodeGroup group)
		{
			IList<ITreeNode> children = owner.Children;
			if (children.Count >= 1)
			{
				TreeNodeData lastData = children[children.Count - 1].Data;
				ITreeNodeGroup lastGroup = lastData.TreeNodeGroup;
				if (lastGroup != null && this.Compare(impl.Data, lastData, group, lastGroup) > 0)
				{
					return children.Count;
				}
			}
			int lo = 0;
			int hi = children.Count - 1;
			while (lo <= hi)
			{
				int i = (lo + hi) / 2;
				TreeNodeData otherData = children[i].Data;
				ITreeNodeGroup otherGroup = otherData.TreeNodeGroup;
				int x;
				if (otherGroup == null)
				{
					x = -1;
				}
				else
				{
					x = this.Compare(impl.Data, otherData, group, otherGroup);
				}
				if (x == 0)
				{
					return i;
				}
				if (x < 0)
				{
					hi = i - 1;
				}
				else
				{
					lo = i + 1;
				}
			}
			return hi + 1;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003158 File Offset: 0x00001358
		private int Compare(TreeNodeData a, TreeNodeData b, ITreeNodeGroup ga, ITreeNodeGroup gb)
		{
			if (ga.Order < gb.Order)
			{
				return -1;
			}
			if (ga.Order > gb.Order)
			{
				return 1;
			}
			if (ga.GetType() != gb.GetType())
			{
				return ga.GetType().GetHashCode().CompareTo(gb.GetType().GetHashCode());
			}
			return ga.Compare(a, b);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000031C4 File Offset: 0x000013C4
		public void SelectItems(IEnumerable<TreeNodeData> items)
		{
			if (this.sharpTreeView.SelectionMode == SelectionMode.Single)
			{
				this.sharpTreeView.SelectedItem = null;
			}
			else
			{
				this.sharpTreeView.SelectedItems.Clear();
			}
			TreeNodeImpl[] nodes = (from a in items
			where a != null
			select (TreeNodeImpl)a.TreeNode).ToArray<TreeNodeImpl>();
			if (nodes.Length != 0)
			{
				this.sharpTreeView.FocusNode(nodes[0].Node);
				this.sharpTreeView.SelectedItem = nodes[0].Node;
			}
			foreach (TreeNodeImpl node in nodes)
			{
				if (this.sharpTreeView.SelectionMode == SelectionMode.Single)
				{
					this.sharpTreeView.SelectedItem = node.Node;
					return;
				}
				this.sharpTreeView.SelectedItems.Add(node.Node);
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000032BF File Offset: 0x000014BF
		public void SelectAll()
		{
			this.sharpTreeView.SelectAll();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000032CC File Offset: 0x000014CC
		public void Focus()
		{
			this.Focus2();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000032D4 File Offset: 0x000014D4
		private void Focus2()
		{
			SharpTreeNode node = this.sharpTreeView.SelectedItem as SharpTreeNode;
			if (node != null)
			{
				this.sharpTreeView.FocusNode(node);
				return;
			}
			this.sharpTreeView.Focus();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003310 File Offset: 0x00001510
		public void ScrollIntoView()
		{
			SharpTreeNode node = this.sharpTreeView.SelectedItem as SharpTreeNode;
			if (node != null)
			{
				this.sharpTreeView.ScrollIntoView(node);
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003340 File Offset: 0x00001540
		public void RefreshAllNodes()
		{
			foreach (ITreeNode treeNode in this.Root.Descendants())
			{
				treeNode.RefreshUI();
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003390 File Offset: 0x00001590
		public TreeNodeData FromImplNode(object selectedItem)
		{
			DsSharpTreeNode dsSharpTreeNode = selectedItem as DsSharpTreeNode;
			if (dsSharpTreeNode == null)
			{
				return null;
			}
			return dsSharpTreeNode.TreeNodeImpl.Data;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000033A8 File Offset: 0x000015A8
		public object ToImplNode(TreeNodeData node)
		{
			if (node == null)
			{
				return null;
			}
			TreeNodeImpl treeNodeImpl = node.TreeNode as TreeNodeImpl;
			if (treeNodeImpl == null)
			{
				return null;
			}
			return treeNodeImpl.Node;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000033C5 File Offset: 0x000015C5
		public void OnRemoved(TreeNodeData node)
		{
			EventHandler<TreeViewNodeRemovedEventArgs> nodeRemoved = this.NodeRemoved;
			if (nodeRemoved == null)
			{
				return;
			}
			nodeRemoved(this, new TreeViewNodeRemovedEventArgs(node, true));
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000033E0 File Offset: 0x000015E0
		public void CollapseUnusedNodes()
		{
			HashSet<TreeNodeData> usedNodes = new HashSet<TreeNodeData>(this.TopLevelSelection);
			this.CollapseUnusedNodes(this.Root.DataChildren, usedNodes);
			this.ScrollIntoView();
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003414 File Offset: 0x00001614
		private bool CollapseUnusedNodes(IEnumerable<TreeNodeData> nodes, HashSet<TreeNodeData> usedNodes)
		{
			bool isExpanded = false;
			foreach (TreeNodeData node in nodes)
			{
				ITreeNode tn = node.TreeNode;
				if (usedNodes.Contains(node))
				{
					isExpanded = true;
				}
				if (tn.IsExpanded)
				{
					if (this.CollapseUnusedNodes(tn.DataChildren, usedNodes))
					{
						isExpanded = true;
						tn.IsExpanded = true;
					}
					else
					{
						tn.IsExpanded = false;
					}
				}
			}
			return isExpanded;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003494 File Offset: 0x00001694
		internal Brush GetNodeForegroundBrush()
		{
			return this.sharpTreeView.TryFindResource(this.foregroundBrushResourceKey) as Brush;
		}

		// Token: 0x0400000E RID: 14
		private readonly TreeNodeImpl root;

		// Token: 0x04000010 RID: 16
		private readonly SharpTreeView sharpTreeView;

		// Token: 0x04000011 RID: 17
		private readonly ITreeViewServiceImpl treeViewService;

		// Token: 0x04000012 RID: 18
		private readonly ITreeViewListener treeViewListener;

		// Token: 0x04000013 RID: 19
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x04000014 RID: 20
		private readonly object foregroundBrushResourceKey;
	}
}
