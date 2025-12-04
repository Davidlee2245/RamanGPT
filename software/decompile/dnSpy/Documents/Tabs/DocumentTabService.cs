using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using dnlib.DotNet;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Tabs;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;
using dnSpy.Documents.TreeView;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200058C RID: 1420
	[Export]
	[Export(typeof(IDocumentTabService))]
	internal sealed class DocumentTabService : IDocumentTabService
	{
		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06002CD4 RID: 11476 RVA: 0x000B6AD0 File Offset: 0x000B4CD0
		IDocumentTreeView IDocumentTabService.DocumentTreeView
		{
			get
			{
				return this.DocumentTreeView;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06002CD5 RID: 11477 RVA: 0x000B6AD8 File Offset: 0x000B4CD8
		public DocumentTreeView DocumentTreeView { get; }

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06002CD6 RID: 11478 RVA: 0x000B6AE0 File Offset: 0x000B4CE0
		public ITabGroupService TabGroupService { get; }

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06002CD7 RID: 11479 RVA: 0x000B6AE8 File Offset: 0x000B4CE8
		private IEnumerable<TabContentImpl> AllTabContentImpls
		{
			get
			{
				foreach (ITabGroup g in this.TabGroupService.TabGroups)
				{
					foreach (ITabContent tabContent in g.TabContents)
					{
						TabContentImpl impl = (TabContentImpl)tabContent;
						yield return impl;
					}
					IEnumerator<ITabContent> enumerator2 = null;
				}
				IEnumerator<ITabGroup> enumerator = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06002CD8 RID: 11480 RVA: 0x000B6AF8 File Offset: 0x000B4CF8
		private ITabGroup SafeActiveTabGroup
		{
			get
			{
				ITabGroup g = this.TabGroupService.ActiveTabGroup;
				if (g != null)
				{
					return g;
				}
				return this.TabGroupService.Create();
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06002CD9 RID: 11481 RVA: 0x000B6B21 File Offset: 0x000B4D21
		private TabContentImpl ActiveTabContentImpl
		{
			get
			{
				ITabGroup activeTabGroup = this.TabGroupService.ActiveTabGroup;
				return (TabContentImpl)((activeTabGroup != null) ? activeTabGroup.ActiveTabContent : null);
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06002CDA RID: 11482 RVA: 0x000B6B40 File Offset: 0x000B4D40
		private TabContentImpl SafeActiveTabContentImpl
		{
			get
			{
				ITabGroup g = this.SafeActiveTabGroup;
				TabContentImpl impl = (TabContentImpl)g.ActiveTabContent;
				if (impl != null)
				{
					return impl;
				}
				return this.CreateNewTab(g);
			}
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000B6B6C File Offset: 0x000B4D6C
		private TabContentImpl CreateNewTab(ITabGroup tabGroup)
		{
			TabContentImpl impl = new TabContentImpl(this, this.documentTabUIContextLocatorProvider.Create(), this.referenceDocumentTabContentProviders, this.defaultDocumentTabContentProviders, this.referenceHandlers);
			tabGroup.Add(impl);
			return impl;
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06002CDC RID: 11484 RVA: 0x000B6BA5 File Offset: 0x000B4DA5
		// (set) Token: 0x06002CDD RID: 11485 RVA: 0x000B6BB0 File Offset: 0x000B4DB0
		IDocumentTab IDocumentTabService.ActiveTab
		{
			get
			{
				return this.ActiveTabContentImpl;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				TabContentImpl impl = value as TabContentImpl;
				if (impl == null)
				{
					throw new InvalidOperationException();
				}
				ITabGroup g = this.GetTabGroup(impl);
				if (g == null)
				{
					throw new InvalidOperationException();
				}
				g.ActiveTabContent = impl;
				this.TabGroupService.ActiveTabGroup = g;
			}
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x000B6C00 File Offset: 0x000B4E00
		private ITabGroup GetTabGroup(TabContentImpl impl)
		{
			foreach (ITabGroup g in this.TabGroupService.TabGroups)
			{
				if (g.TabContents.Contains(impl))
				{
					return g;
				}
			}
			return null;
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x000B6C60 File Offset: 0x000B4E60
		IDocumentTab IDocumentTabService.GetOrCreateActiveTab()
		{
			return this.SafeActiveTabContentImpl;
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06002CE0 RID: 11488 RVA: 0x000B6C68 File Offset: 0x000B4E68
		public IEnumerable<IDocumentTab> SortedTabs
		{
			get
			{
				ITabGroup[] groups = this.TabGroupService.TabGroups.ToArray<ITabGroup>();
				if (groups.Length == 0)
				{
					yield break;
				}
				int startGroupIndex = Array.IndexOf<ITabGroup>(groups, this.TabGroupService.ActiveTabGroup);
				int num;
				for (int i = 0; i < groups.Length; i = num + 1)
				{
					ITabGroup g = groups[(startGroupIndex + i) % groups.Length];
					TabContentImpl[] contents = g.TabContents.Cast<TabContentImpl>().ToArray<TabContentImpl>();
					if (contents.Length != 0)
					{
						ITabContent[] array = contents;
						int startContentIndex = Array.IndexOf<ITabContent>(array, g.ActiveTabContent);
						for (int j = 0; j < contents.Length; j = num + 1)
						{
							TabContentImpl c = contents[(startContentIndex + j) % contents.Length];
							yield return c;
							num = j;
						}
						contents = null;
					}
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x000B6C78 File Offset: 0x000B4E78
		public IEnumerable<IDocumentTab> VisibleFirstTabs
		{
			get
			{
				HashSet<IDocumentTab> hash = new HashSet<IDocumentTab>();
				foreach (ITabGroup tabGroup in this.TabGroupService.TabGroups)
				{
					TabContentImpl c = (TabContentImpl)tabGroup.ActiveTabContent;
					if (c != null)
					{
						hash.Add(c);
						yield return c;
					}
				}
				IEnumerator<ITabGroup> enumerator = null;
				foreach (IDocumentTab c2 in this.SortedTabs)
				{
					if (!hash.Contains(c2))
					{
						yield return c2;
					}
				}
				IEnumerator<IDocumentTab> enumerator2 = null;
				yield break;
				yield break;
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06002CE2 RID: 11490 RVA: 0x000B6C88 File Offset: 0x000B4E88
		public IDocumentTabServiceSettings Settings { get; }

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000B6C90 File Offset: 0x000B4E90
		[ImportingConstructor]
		private DocumentTabService(IDocumentTabUIContextLocatorProvider documentTabUIContextLocatorProvider, DocumentTreeView documentTreeView, ITabServiceProvider tabServiceProvider, IDocumentTabContentFactoryService documentTabContentFactoryService, IDocumentTabServiceSettings documentTabServiceSettings, IWpfFocusService wpfFocusService, IDecompilationCache decompilationCache, [ImportMany] IEnumerable<Lazy<IReferenceDocumentTabContentProvider, IReferenceDocumentTabContentProviderMetadata>> referenceDocumentTabContentProviders, [ImportMany] IEnumerable<Lazy<IDefaultDocumentTabContentProvider, IDefaultDocumentTabContentProviderMetadata>> defaultDocumentTabContentProviders, [ImportMany] IEnumerable<Lazy<IReferenceHandler, IReferenceHandlerMetadata>> referenceHandlers)
		{
			this.Settings = documentTabServiceSettings;
			this.documentTabUIContextLocatorProvider = documentTabUIContextLocatorProvider;
			this.documentTabContentFactoryService = documentTabContentFactoryService;
			this.wpfFocusService = wpfFocusService;
			this.decompilationCache = decompilationCache;
			this.referenceDocumentTabContentProviders = (from a in referenceDocumentTabContentProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IReferenceDocumentTabContentProvider, IReferenceDocumentTabContentProviderMetadata>>();
			this.defaultDocumentTabContentProviders = (from a in defaultDocumentTabContentProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDefaultDocumentTabContentProvider, IDefaultDocumentTabContentProviderMetadata>>();
			this.referenceHandlers = (from a in referenceHandlers
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IReferenceHandler, IReferenceHandlerMetadata>>();
			Control tvElem = documentTreeView.TreeView.UIObject;
			tvElem.IsVisibleChanged += this.TreeView_IsVisibleChanged;
			this.isTreeViewVisible = tvElem.IsVisible;
			this.DocumentTreeView = documentTreeView;
			this.DocumentTreeView.DocumentService.CollectionChanged += this.DocumentService_CollectionChanged;
			this.DocumentTreeView.SelectionChanged += this.DocumentTreeView_SelectionChanged;
			this.DocumentTreeView.NodesTextChanged += this.DocumentTreeView_NodesTextChanged;
			this.DocumentTreeView.NodeActivated += this.DocumentTreeView_NodeActivated;
			this.DocumentTreeView.TreeView.NodeRemoved += this.TreeView_NodeRemoved;
			this.tabService = tabServiceProvider.Create();
			this.TabGroupService = this.tabService.Create(new TabGroupServiceOptions(MenuConstants.GUIDOBJ_DOCUMENTS_TABCONTROL_GUID));
			this.TabGroupService.TabSelectionChanged += this.TabGroupService_TabSelectionChanged;
			this.TabGroupService.TabGroupSelectionChanged += this.TabGroupService_TabGroupSelectionChanged;
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000B6E68 File Offset: 0x000B5068
		private void TreeView_NodeRemoved(object sender, TreeViewNodeRemovedEventArgs e)
		{
			if (!e.Removed)
			{
				return;
			}
			DsDocumentNode documentNode = e.Node as DsDocumentNode;
			if (documentNode == null)
			{
				return;
			}
			this.OnNodeRemoved(documentNode);
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000B6E98 File Offset: 0x000B5098
		private void OnNodeRemoved(DsDocumentNode node)
		{
			HashSet<DsDocumentNode> hash = DocumentTabService.GetSelfAndDsDocumentNodeChildren(node, null);
			foreach (IDocumentTab documentTab in this.VisibleFirstTabs)
			{
				((TabContentImpl)documentTab).OnNodesRemoved(hash, () => this.CreateTabContent(Array.Empty<DocumentTreeNodeData>()));
			}
			this.decompilationCache.Clear(new HashSet<IDsDocument>(from a in hash
			select a.Document));
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x000B6F34 File Offset: 0x000B5134
		private static HashSet<DsDocumentNode> GetSelfAndDsDocumentNodeChildren(DsDocumentNode node, HashSet<DsDocumentNode> hash = null)
		{
			if (hash == null)
			{
				hash = new HashSet<DsDocumentNode>();
			}
			hash.Add(node);
			foreach (TreeNodeData treeNodeData in node.TreeNode.DataChildren)
			{
				DsDocumentNode documentNode = treeNodeData as DsDocumentNode;
				if (documentNode != null)
				{
					DocumentTabService.GetSelfAndDsDocumentNodeChildren(documentNode, hash);
				}
			}
			return hash;
		}

		// Token: 0x140000D1 RID: 209
		// (add) Token: 0x06002CE7 RID: 11495 RVA: 0x000B6FA4 File Offset: 0x000B51A4
		// (remove) Token: 0x06002CE8 RID: 11496 RVA: 0x000B6FDC File Offset: 0x000B51DC
		public event EventHandler<NotifyDocumentCollectionChangedEventArgs> DocumentCollectionChanged;

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000B7011 File Offset: 0x000B5211
		private void DocumentService_CollectionChanged(object sender, NotifyDocumentCollectionChangedEventArgs e)
		{
			this.CallDocumentCollectionChanged(e);
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000B701A File Offset: 0x000B521A
		private void CallDocumentCollectionChanged(NotifyDocumentCollectionChangedEventArgs e)
		{
			if (this.disable_DocumentCollectionChanged)
			{
				return;
			}
			EventHandler<NotifyDocumentCollectionChangedEventArgs> documentCollectionChanged = this.DocumentCollectionChanged;
			if (documentCollectionChanged == null)
			{
				return;
			}
			documentCollectionChanged(this, e);
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000B7038 File Offset: 0x000B5238
		private void TabGroupService_TabGroupSelectionChanged(object sender, TabGroupSelectedEventArgs e)
		{
			if (e.Unselected != null)
			{
				TabContentImpl impl = (TabContentImpl)e.Unselected.ActiveTabContent;
				if (impl != null)
				{
					impl.OnUnselected();
				}
			}
			if (e.Selected != null)
			{
				TabContentImpl impl2 = (TabContentImpl)e.Selected.ActiveTabContent;
				if (impl2 != null)
				{
					impl2.OnSelected();
					this.OnNewTabContentShown(impl2);
				}
			}
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x000B7090 File Offset: 0x000B5290
		private void TabGroupService_TabSelectionChanged(object sender, TabSelectedEventArgs e)
		{
			if (e.Unselected != null)
			{
				((TabContentImpl)e.Unselected).OnUnselected();
			}
			if (e.Selected != null)
			{
				e.TabGroup.SetFocus(e.Selected);
				TabContentImpl impl = (TabContentImpl)e.Selected;
				impl.OnSelected();
				this.OnNewTabContentShown(impl);
			}
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x000B70E8 File Offset: 0x000B52E8
		private void DocumentTreeView_NodeActivated(object sender, DocumentTreeNodeActivatedEventArgs e)
		{
			e.Handled = true;
			AssemblyReferenceNode asmRefNode = e.Node as AssemblyReferenceNode;
			if (asmRefNode != null)
			{
				IDsDocument asm = this.DocumentTreeView.DocumentService.Resolve(asmRefNode.AssemblyRef, asmRefNode.GetModule());
				Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
				{
					DsDocumentNode asmNode = this.DocumentTreeView.FindNode(asm);
					if (asmNode != null)
					{
						this.DocumentTreeView.TreeView.SelectItems(new DsDocumentNode[]
						{
							asmNode
						});
					}
				}));
				return;
			}
			DerivedTypeNode derivedTypeNode = e.Node as DerivedTypeNode;
			if (derivedTypeNode != null)
			{
				TypeDef td = derivedTypeNode.TypeDef;
				this.SelectType(td);
				return;
			}
			BaseTypeNode baseTypeNode = e.Node as BaseTypeNode;
			if (baseTypeNode != null)
			{
				ITypeDefOrRef typeDefOrRef = baseTypeNode.TypeDefOrRef;
				TypeDef td2 = (typeDefOrRef != null) ? typeDefOrRef.GetScopeType().ResolveTypeDef() : null;
				this.SelectType(td2);
				return;
			}
			TypeReferenceNode typeRefNode = e.Node as TypeReferenceNode;
			if (typeRefNode != null)
			{
				this.SelectType(typeRefNode.TypeRef.ResolveTypeDef());
				return;
			}
			MethodReferenceNode methodRefNode = e.Node as MethodReferenceNode;
			if (methodRefNode != null)
			{
				this.SelectMethod(methodRefNode.MethodRef.ResolveMethodDef());
				return;
			}
			PropertyReferenceNode propertyRefNode = e.Node as PropertyReferenceNode;
			if (propertyRefNode != null)
			{
				this.SelectMethod(propertyRefNode.PropertyRef.ResolveMethodDef());
				return;
			}
			EventReferenceNode eventRefNode = e.Node as EventReferenceNode;
			if (eventRefNode != null)
			{
				this.SelectMethod(eventRefNode.EventRef.ResolveMethodDef());
				return;
			}
			FieldReferenceNode fieldRefNode = e.Node as FieldReferenceNode;
			if (fieldRefNode != null)
			{
				this.SelectField(fieldRefNode.FieldRef.ResolveField());
				return;
			}
			TabContentImpl tab = this.ActiveTabContentImpl;
			if (tab == null)
			{
				return;
			}
			this.SetFocus(tab);
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x000B7270 File Offset: 0x000B5470
		private void SelectType(TypeDef td)
		{
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				TypeNode typeNode = this.DocumentTreeView.FindNode(td);
				if (typeNode != null)
				{
					this.DocumentTreeView.TreeView.SelectItems(new TypeNode[]
					{
						typeNode
					});
				}
			}));
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x000B72AC File Offset: 0x000B54AC
		private void SelectMethod(MethodDef md)
		{
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				MethodNode methodNode = this.DocumentTreeView.FindNode(md);
				if (methodNode != null)
				{
					this.DocumentTreeView.TreeView.SelectItems(new MethodNode[]
					{
						methodNode
					});
				}
			}));
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x000B72E8 File Offset: 0x000B54E8
		private void SelectField(FieldDef fd)
		{
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				FieldNode fieldNode = this.DocumentTreeView.FindNode(fd);
				if (fieldNode != null)
				{
					this.DocumentTreeView.TreeView.SelectItems(new FieldNode[]
					{
						fieldNode
					});
				}
			}));
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x000B7324 File Offset: 0x000B5524
		private void DocumentTreeView_NodesTextChanged(object sender, EventArgs e)
		{
			foreach (TabContentImpl tabContentImpl in this.AllTabContentImpls)
			{
				tabContentImpl.UpdateTitleAndToolTip();
			}
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x000B7370 File Offset: 0x000B5570
		private void DocumentTreeView_SelectionChanged(object sender, TreeViewSelectionChangedEventArgs e)
		{
			if (this.disableSelectionChangedEventCounter > 0)
			{
				return;
			}
			DocumentTreeNodeData[] nodes = ((IDocumentTreeView)sender).TreeView.TopLevelSelection.OfType<DocumentTreeNodeData>().ToArray<DocumentTreeNodeData>();
			if (nodes.Length == 0 && this.ActiveTabContentImpl == null)
			{
				return;
			}
			if (nodes.Length != 0 || this.inEmptySelectionHack)
			{
				this.ignoreEmptySelection = true;
				this.ShowNodes(nodes);
				return;
			}
			this.inEmptySelectionHack = true;
			this.ignoreEmptySelection = false;
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Send, new Action(delegate()
			{
				bool flag = this.ignoreEmptySelection;
				this.inEmptySelectionHack = false;
				this.ignoreEmptySelection = false;
				if (!flag)
				{
					this.ShowNodes(nodes);
				}
			}));
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x000B7414 File Offset: 0x000B5614
		private void ShowNodes(DocumentTreeNodeData[] nodes)
		{
			DocumentTabContent tabContent = this.CreateTabContent(nodes);
			this.disableSelectTreeNodes++;
			try
			{
				this.SafeActiveTabContentImpl.Show(tabContent, null, null);
			}
			finally
			{
				this.disableSelectTreeNodes--;
			}
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x000B7468 File Offset: 0x000B5668
		public DocumentTabContent TryCreateContent(DocumentTreeNodeData[] nodes)
		{
			return this.documentTabContentFactoryService.CreateTabContent(nodes);
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x000B7476 File Offset: 0x000B5676
		private DocumentTabContent CreateTabContent(DocumentTreeNodeData[] nodes)
		{
			return this.TryCreateContent(nodes) ?? new NullDocumentTabContent();
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x000B7488 File Offset: 0x000B5688
		internal void Add(ITabGroup group, DocumentTabContent tabContent, object uiState, Action<ShowTabContentEventArgs> onShown)
		{
			this.OpenEmptyTab(group).Show(tabContent, uiState, onShown);
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x000B749A File Offset: 0x000B569A
		public IDocumentTab OpenEmptyTab()
		{
			return this.OpenEmptyTab(this.SafeActiveTabGroup);
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x000B74A8 File Offset: 0x000B56A8
		private IDocumentTab OpenEmptyTab(ITabGroup g)
		{
			TabContentImpl impl = this.CreateNewTab(g);
			g.ActiveTabContent = impl;
			return impl;
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x000B74C8 File Offset: 0x000B56C8
		internal void OnNewTabContentShown(IDocumentTab documentTab)
		{
			if (documentTab == null)
			{
				return;
			}
			if (!this.isTreeViewVisible)
			{
				return;
			}
			if (!this.tabsLoaded)
			{
				return;
			}
			if (this.disableSelectTreeNodes > 0)
			{
				return;
			}
			if (documentTab != this.ActiveTabContentImpl)
			{
				return;
			}
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				if (documentTab == this.ActiveTabContentImpl)
				{
					this.OnNewTabContentShownDelay(documentTab);
				}
			}));
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x000B7538 File Offset: 0x000B5738
		private void OnNewTabContentShownDelay(IDocumentTab documentTab)
		{
			DocumentTreeNodeData[] newNodes = documentTab.Content.Nodes.ToArray<DocumentTreeNodeData>();
			TreeNodeData[] selectedItems = this.DocumentTreeView.TreeView.SelectedItems;
			TreeNodeData[] b = newNodes;
			if (DocumentTabService.Equals(selectedItems, b))
			{
				return;
			}
			IInputElement focusedElem = Keyboard.FocusedElement;
			if (this.DocumentTreeView.TreeView.UIObject.IsKeyboardFocusWithin)
			{
				focusedElem = null;
			}
			bool tabGroupHasFocus = this.TabGroupService.TabGroups.Any((ITabGroup a) => a.IsKeyboardFocusWithin);
			this.disableSelectionChangedEventCounter++;
			try
			{
				this.DocumentTreeView.TreeView.SelectItems(newNodes);
			}
			finally
			{
				this.disableSelectionChangedEventCounter--;
			}
			if (focusedElem != null && Keyboard.FocusedElement != focusedElem)
			{
				if (tabGroupHasFocus)
				{
					TabContentImpl tab = this.ActiveTabContentImpl;
					if (tab != null)
					{
						tab.TrySetFocus();
						return;
					}
				}
				else
				{
					this.wpfFocusService.Focus(focusedElem);
				}
			}
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x000B7630 File Offset: 0x000B5830
		private void TreeView_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if ((bool)e.NewValue)
			{
				this.isTreeViewVisible = true;
				this.OnNewTabContentShown(this.ActiveTabContentImpl);
				return;
			}
			this.isTreeViewVisible = false;
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x000B765C File Offset: 0x000B585C
		private static bool Equals(TreeNodeData[] a, TreeNodeData[] b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x000B769C File Offset: 0x000B589C
		public void SetFocus(IDocumentTab tab)
		{
			if (tab == null)
			{
				throw new ArgumentNullException("tab");
			}
			TabContentImpl impl = tab as TabContentImpl;
			if (impl == null)
			{
				throw new InvalidOperationException();
			}
			ITabGroup tabGroup = this.GetTabGroup(impl);
			if (tabGroup == null)
			{
				throw new InvalidOperationException();
			}
			tabGroup.SetFocus(impl);
		}

		// Token: 0x06002CFE RID: 11518 RVA: 0x000B76E0 File Offset: 0x000B58E0
		public void Refresh(IEnumerable<IDocumentTab> tabs)
		{
			if (tabs == null)
			{
				throw new ArgumentNullException("tabs");
			}
			IDocumentTab[] array = tabs.ToArray<IDocumentTab>();
			for (int i = 0; i < array.Length; i++)
			{
				TabContentImpl tabContentImpl = array[i] as TabContentImpl;
				if (tabContentImpl == null)
				{
					throw new InvalidOperationException();
				}
				tabContentImpl.Refresh();
			}
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x000B7726 File Offset: 0x000B5926
		public bool Owns(ITabGroup tabGroup)
		{
			return this.TabGroupService.TabGroups.Contains(tabGroup);
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x000B773C File Offset: 0x000B593C
		internal void OnTabsLoaded()
		{
			this.tabsLoaded = true;
			TabContentImpl impl = this.ActiveTabContentImpl;
			if (impl != null)
			{
				impl.OnTabsLoaded();
				this.OnNewTabContentShown(impl);
			}
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x000B7768 File Offset: 0x000B5968
		public void Close(IDocumentTab tab)
		{
			if (tab == null)
			{
				throw new ArgumentNullException("tab");
			}
			TabContentImpl impl = tab as TabContentImpl;
			if (impl == null)
			{
				throw new InvalidOperationException();
			}
			ITabGroup tabGroup = this.GetTabGroup(impl);
			if (tabGroup == null)
			{
				throw new InvalidOperationException();
			}
			tabGroup.Close(impl);
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x000B77AC File Offset: 0x000B59AC
		public IDocumentTab TryGetDocumentTab(ITabContent content)
		{
			TabContentImpl impl = content as TabContentImpl;
			if (impl == null)
			{
				return null;
			}
			if (this.GetTabGroup(impl) != null)
			{
				return impl;
			}
			return null;
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000B77D4 File Offset: 0x000B59D4
		public void CloseAll()
		{
			foreach (TabContentImpl impl in this.AllTabContentImpls.ToArray<TabContentImpl>())
			{
				this.Close(impl);
			}
			this.DocumentTreeView.TreeView.SelectItems(Array.Empty<TreeNodeData>());
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000B781B File Offset: 0x000B5A1B
		internal void OnRemoved(TabContentImpl impl)
		{
			if (this.ActiveTabContentImpl == null)
			{
				this.DocumentTreeView.TreeView.SelectItems(Array.Empty<TreeNodeData>());
			}
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x000B783A File Offset: 0x000B5A3A
		public void Refresh<T>() where T : DocumentTreeNodeData
		{
			this.Refresh((DocumentTreeNodeData a) => a is T);
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x000B7864 File Offset: 0x000B5A64
		public void Refresh(Predicate<DocumentTreeNodeData> pred)
		{
			List<DocumentTreeNodeData> list = new List<DocumentTreeNodeData>(from a in this.DocumentTreeView.TreeView.Root.Data.Descendants().OfType<DocumentTreeNodeData>()
			where pred(a)
			select a);
			HashSet<DsDocumentNode> hash = new HashSet<DsDocumentNode>();
			foreach (DocumentTreeNodeData self in list)
			{
				DsDocumentNode i = self.GetAncestorOrSelf<DsDocumentNode>();
				if (i != null)
				{
					hash.Add(i);
				}
			}
			if (hash.Count == 0)
			{
				return;
			}
			this.decompilationCache.Clear(new HashSet<IDsDocument>(from a in hash
			select a.Document));
			List<IDocumentTab> tabs = new List<IDocumentTab>();
			Func<DocumentTreeNodeData, bool> <>9__2;
			foreach (IDocumentTab tab in this.VisibleFirstTabs)
			{
				IEnumerable<DocumentTreeNodeData> nodes = tab.Content.Nodes;
				Func<DocumentTreeNodeData, bool> predicate;
				if ((predicate = <>9__2) == null)
				{
					predicate = (<>9__2 = ((DocumentTreeNodeData a) => hash.Contains(a.GetAncestorOrSelf<DsDocumentNode>())));
				}
				if (nodes.Any(predicate))
				{
					tabs.Add(tab);
				}
			}
			this.Refresh(tabs);
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x000B79D8 File Offset: 0x000B5BD8
		private HashSet<IDsDocument> GetModifiedDocuments(IDsDocument document)
		{
			HashSet<IDsDocument> documentsHash = new HashSet<IDsDocument>();
			documentsHash.Add(document);
			DsDocumentNode node = this.DocumentTreeView.FindNode(document);
			if (node is ModuleDocumentNode)
			{
				if (node.Document.AssemblyDef != null && node.Document.AssemblyDef.ManifestModule == node.Document.ModuleDef)
				{
					AssemblyDocumentNode asmNode = node.GetAssemblyNode();
					if (asmNode != null)
					{
						documentsHash.Add(asmNode.Document);
					}
				}
			}
			else if (node is AssemblyDocumentNode)
			{
				node.TreeNode.EnsureChildrenLoaded();
				ModuleDocumentNode manifestModNode = node.TreeNode.DataChildren.FirstOrDefault<TreeNodeData>() as ModuleDocumentNode;
				if (manifestModNode != null)
				{
					documentsHash.Add(manifestModNode.Document);
				}
			}
			return documentsHash;
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x000B7A88 File Offset: 0x000B5C88
		public void RefreshModifiedDocument(IDsDocument document)
		{
			HashSet<IDsDocument> documentsHash = this.GetModifiedDocuments(document);
			this.decompilationCache.Clear(documentsHash);
			List<IDocumentTab> tabs = new List<IDocumentTab>();
			foreach (IDocumentTab tab in this.VisibleFirstTabs)
			{
				if (this.MustRefresh(tab, documentsHash))
				{
					tabs.Add(tab);
				}
			}
			if (tabs.Count > 0)
			{
				this.Refresh(tabs);
			}
			EventHandler<DocumentModifiedEventArgs> documentModified = this.DocumentModified;
			if (documentModified == null)
			{
				return;
			}
			documentModified(this, new DocumentModifiedEventArgs(documentsHash.ToArray<IDsDocument>()));
		}

		// Token: 0x140000D2 RID: 210
		// (add) Token: 0x06002D09 RID: 11529 RVA: 0x000B7B28 File Offset: 0x000B5D28
		// (remove) Token: 0x06002D0A RID: 11530 RVA: 0x000B7B60 File Offset: 0x000B5D60
		public event EventHandler<DocumentModifiedEventArgs> DocumentModified;

		// Token: 0x06002D0B RID: 11531 RVA: 0x000B7B98 File Offset: 0x000B5D98
		private bool MustRefresh(IDocumentTab tab, IEnumerable<IDsDocument> documents)
		{
			HashSet<IDsDocument> modules = new HashSet<IDsDocument>(documents);
			if (InModifiedModuleHelper.IsInModifiedModule(modules, tab.Content.Nodes))
			{
				return true;
			}
			IDocumentViewer documentViewer = tab.TryGetDocumentViewer();
			if (documentViewer != null)
			{
				if (InModifiedModuleHelper.IsInModifiedModule(this.DocumentTreeView.DocumentService, modules, from a in documentViewer.Content.ReferenceCollection
				select a.Data.Reference))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x000B7C10 File Offset: 0x000B5E10
		public void FollowReference(object @ref, bool newTab, bool setFocus, Action<ShowTabContentEventArgs> onShown)
		{
			if (@ref == null)
			{
				return;
			}
			IDocumentTab tab = this.ActiveTabContentImpl;
			IDocumentTab sourceTab = tab;
			if (tab == null)
			{
				tab = this.SafeActiveTabContentImpl;
			}
			else if (newTab)
			{
				ITabGroup g = this.TabGroupService.ActiveTabGroup;
				if (g == null)
				{
					return;
				}
				tab = this.OpenEmptyTab(g);
			}
			tab.FollowReference(@ref, (sourceTab == null) ? null : sourceTab.Content, onShown);
			if (setFocus)
			{
				this.SetFocus(tab);
			}
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x000B7C70 File Offset: 0x000B5E70
		internal IDisposable OnReloadAll()
		{
			return new DocumentTabService.ReloadAllHelper(this);
		}

		// Token: 0x0400113D RID: 4413
		private readonly IDocumentTabUIContextLocatorProvider documentTabUIContextLocatorProvider;

		// Token: 0x0400113E RID: 4414
		private readonly ITabService tabService;

		// Token: 0x0400113F RID: 4415
		private readonly IDocumentTabContentFactoryService documentTabContentFactoryService;

		// Token: 0x04001140 RID: 4416
		private readonly IWpfFocusService wpfFocusService;

		// Token: 0x04001141 RID: 4417
		private readonly IDecompilationCache decompilationCache;

		// Token: 0x04001142 RID: 4418
		private readonly Lazy<IReferenceDocumentTabContentProvider, IReferenceDocumentTabContentProviderMetadata>[] referenceDocumentTabContentProviders;

		// Token: 0x04001143 RID: 4419
		private readonly Lazy<IDefaultDocumentTabContentProvider, IDefaultDocumentTabContentProviderMetadata>[] defaultDocumentTabContentProviders;

		// Token: 0x04001144 RID: 4420
		private readonly Lazy<IReferenceHandler, IReferenceHandlerMetadata>[] referenceHandlers;

		// Token: 0x04001146 RID: 4422
		private bool disable_DocumentCollectionChanged;

		// Token: 0x04001147 RID: 4423
		private int disableSelectionChangedEventCounter;

		// Token: 0x04001148 RID: 4424
		private bool inEmptySelectionHack;

		// Token: 0x04001149 RID: 4425
		private bool ignoreEmptySelection;

		// Token: 0x0400114A RID: 4426
		private int disableSelectTreeNodes;

		// Token: 0x0400114B RID: 4427
		private bool isTreeViewVisible = true;

		// Token: 0x0400114C RID: 4428
		private bool tabsLoaded;

		// Token: 0x02000B56 RID: 2902
		private sealed class ReloadAllHelper : IDisposable
		{
			// Token: 0x060047D0 RID: 18384 RVA: 0x00108B88 File Offset: 0x00106D88
			public ReloadAllHelper(DocumentTabService documentTabService)
			{
				this.documentTabService = documentTabService;
				this.originalDocuments = new HashSet<IDsDocument>(documentTabService.DocumentTreeView.DocumentService.GetDocuments(), new DocumentTabService.ReloadAllHelper.DsDocumentComparer());
				this.old_disable_DocumentCollectionChanged = documentTabService.disable_DocumentCollectionChanged;
				documentTabService.disable_DocumentCollectionChanged = true;
			}

			// Token: 0x060047D1 RID: 18385 RVA: 0x00108BD8 File Offset: 0x00106DD8
			public void Dispose()
			{
				foreach (IDsDocument document in this.documentTabService.DocumentTreeView.DocumentService.GetDocuments())
				{
					this.originalDocuments.Remove(document);
				}
				IDsDocument[] removedDocuments = this.originalDocuments.ToArray<IDsDocument>();
				this.documentTabService.DocumentTreeView.AddAction(delegate
				{
					this.documentTabService.disable_DocumentCollectionChanged = this.old_disable_DocumentCollectionChanged;
					if (removedDocuments.Length != 0)
					{
						this.documentTabService.CallDocumentCollectionChanged(NotifyDocumentCollectionChangedEventArgs.CreateRemove(removedDocuments, null));
					}
				});
			}

			// Token: 0x040020B2 RID: 8370
			private readonly DocumentTabService documentTabService;

			// Token: 0x040020B3 RID: 8371
			private readonly HashSet<IDsDocument> originalDocuments;

			// Token: 0x040020B4 RID: 8372
			private readonly bool old_disable_DocumentCollectionChanged;

			// Token: 0x02000C93 RID: 3219
			private sealed class DsDocumentComparer : IEqualityComparer<IDsDocument>
			{
				// Token: 0x06004D5F RID: 19807 RVA: 0x00115C40 File Offset: 0x00113E40
				public bool Equals([AllowNull] IDsDocument x, [AllowNull] IDsDocument y)
				{
					if (x == y)
					{
						return true;
					}
					if (x == null || y == null)
					{
						return false;
					}
					DsDocumentInfo? fx = x.SerializedDocument;
					DsDocumentInfo? fy = y.SerializedDocument;
					return fx != null && fy != null && DocumentTabService.ReloadAllHelper.DsDocumentComparer.Equals(fx.Value, fy.Value);
				}

				// Token: 0x06004D60 RID: 19808 RVA: 0x00115C90 File Offset: 0x00113E90
				public int GetHashCode([DisallowNull] IDsDocument obj)
				{
					DsDocumentInfo? f = obj.SerializedDocument;
					if (f != null)
					{
						return DocumentTabService.ReloadAllHelper.DsDocumentComparer.GetHashCode(f.Value);
					}
					return 0;
				}

				// Token: 0x06004D61 RID: 19809 RVA: 0x00115CBC File Offset: 0x00113EBC
				private static bool Equals(DsDocumentInfo x, DsDocumentInfo y)
				{
					return StringComparer.Ordinal.Equals(x.Name, y.Name) && x.Type.Equals(y.Type);
				}

				// Token: 0x06004D62 RID: 19810 RVA: 0x00115CFC File Offset: 0x00113EFC
				private static int GetHashCode(DsDocumentInfo obj)
				{
					return obj.Name.GetHashCode() ^ obj.Type.GetHashCode();
				}
			}
		}
	}
}
