using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Controls;
using System.Windows.Threading;
using dnlib.DotNet;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Search;
using dnSpy.Contracts.TreeView;
using dnSpy.Contracts.TreeView.Text;
using dnSpy.Properties;
using IWshRuntimeLibrary;
using Microsoft.CSharp.RuntimeBinder;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200053B RID: 1339
	[Export]
	[Export(typeof(IDocumentTreeView))]
	internal sealed class DocumentTreeView : IDocumentTreeView, IDocumentTreeNodeProvider, ITreeViewListener
	{
		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06002AB0 RID: 10928 RVA: 0x000AF68D File Offset: 0x000AD88D
		public IDocumentTreeNodeGroups DocumentTreeNodeGroups
		{
			get
			{
				return this.documentTreeNodeGroups;
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06002AB1 RID: 10929 RVA: 0x000AF695 File Offset: 0x000AD895
		public IDsDocumentService DocumentService { get; }

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x06002AB2 RID: 10930 RVA: 0x000AF69D File Offset: 0x000AD89D
		public ITreeView TreeView { get; }

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06002AB3 RID: 10931 RVA: 0x000AF6A5 File Offset: 0x000AD8A5
		private IEnumerable<DsDocumentNode> TopNodes
		{
			get
			{
				return from a in this.TreeView.Root.Children
				select (DsDocumentNode)a.Data;
			}
		}

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06002AB4 RID: 10932 RVA: 0x000AF6DB File Offset: 0x000AD8DB
		public IDotNetImageService DotNetImageService { get; }

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06002AB5 RID: 10933 RVA: 0x000AF6E3 File Offset: 0x000AD8E3
		public IWpfCommands WpfCommands { get; }

		// Token: 0x140000CD RID: 205
		// (add) Token: 0x06002AB6 RID: 10934 RVA: 0x000AF6EC File Offset: 0x000AD8EC
		// (remove) Token: 0x06002AB7 RID: 10935 RVA: 0x000AF724 File Offset: 0x000AD924
		public event EventHandler<NotifyDocumentTreeViewCollectionChangedEventArgs> CollectionChanged;

		// Token: 0x06002AB8 RID: 10936 RVA: 0x000AF759 File Offset: 0x000AD959
		private void CallCollectionChanged(NotifyDocumentTreeViewCollectionChangedEventArgs eventArgs)
		{
			EventHandler<NotifyDocumentTreeViewCollectionChangedEventArgs> collectionChanged = this.CollectionChanged;
			if (collectionChanged == null)
			{
				return;
			}
			collectionChanged(this, eventArgs);
		}

		// Token: 0x140000CE RID: 206
		// (add) Token: 0x06002AB9 RID: 10937 RVA: 0x000AF770 File Offset: 0x000AD970
		// (remove) Token: 0x06002ABA RID: 10938 RVA: 0x000AF7A8 File Offset: 0x000AD9A8
		public event EventHandler<DocumentTreeNodeActivatedEventArgs> NodeActivated;

		// Token: 0x06002ABB RID: 10939 RVA: 0x000AF7E0 File Offset: 0x000AD9E0
		public bool RaiseNodeActivated(DocumentTreeNodeData node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (this.NodeActivated == null)
			{
				return false;
			}
			DocumentTreeNodeActivatedEventArgs e = new DocumentTreeNodeActivatedEventArgs(node);
			this.NodeActivated(this, e);
			return e.Handled;
		}

		// Token: 0x140000CF RID: 207
		// (add) Token: 0x06002ABC RID: 10940 RVA: 0x000AF820 File Offset: 0x000ADA20
		// (remove) Token: 0x06002ABD RID: 10941 RVA: 0x000AF858 File Offset: 0x000ADA58
		public event EventHandler<TreeViewSelectionChangedEventArgs> SelectionChanged;

		// Token: 0x06002ABE RID: 10942 RVA: 0x000AF88D File Offset: 0x000ADA8D
		private void TreeView_SelectionChanged(object sender, TreeViewSelectionChangedEventArgs e)
		{
			if (this.disable_SelectionChanged)
			{
				return;
			}
			EventHandler<TreeViewSelectionChangedEventArgs> selectionChanged = this.SelectionChanged;
			if (selectionChanged == null)
			{
				return;
			}
			selectionChanged(this, e);
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x000AF8AC File Offset: 0x000ADAAC
		[ImportingConstructor]
		private DocumentTreeView(ITreeViewService treeViewService, IDecompilerService decompilerService, IDsDocumentService documentService, IDocumentTreeViewSettings documentTreeViewSettings, IMenuService menuService, IDotNetImageService dotNetImageService, IWpfCommandService wpfCommandService, IResourceNodeFactory resourceNodeFactory, [ImportMany] IEnumerable<Lazy<IDsDocumentNodeProvider, IDsDocumentNodeProviderMetadata>> dsDocumentNodeProviders, [ImportMany] IEnumerable<Lazy<IDocumentTreeNodeDataFinder, IDocumentTreeNodeDataFinderMetadata>> mefFinders, ITreeViewNodeTextElementProvider treeViewNodeTextElementProvider, AssemblyExplorerMostRecentlyUsedList mruList) : this(true, null, treeViewService, decompilerService, documentService, documentTreeViewSettings, menuService, dotNetImageService, wpfCommandService, resourceNodeFactory, dsDocumentNodeProviders, mefFinders, treeViewNodeTextElementProvider, mruList)
		{
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000AF8D8 File Offset: 0x000ADAD8
		public DocumentTreeView(bool isGlobal, IDocumentTreeNodeFilter filter, ITreeViewService treeViewService, IDecompilerService decompilerService, IDsDocumentService documentService, IDocumentTreeViewSettings documentTreeViewSettings, IMenuService menuService, IDotNetImageService dotNetImageService, IWpfCommandService wpfCommandService, IResourceNodeFactory resourceNodeFactory, [ImportMany] IEnumerable<Lazy<IDsDocumentNodeProvider, IDsDocumentNodeProviderMetadata>> dsDocumentNodeProvider, [ImportMany] IEnumerable<Lazy<IDocumentTreeNodeDataFinder, IDocumentTreeNodeDataFinderMetadata>> mefFinders, ITreeViewNodeTextElementProvider treeViewNodeTextElementProvider, AssemblyExplorerMostRecentlyUsedList mruList)
		{
			this.decompilerService = decompilerService;
			this.documentTreeViewSettings = documentTreeViewSettings;
			this.mruList = mruList;
			this.context = new DocumentTreeNodeDataContext(this, resourceNodeFactory, filter ?? FilterNothingDocumentTreeNodeFilter.Instance, treeViewNodeTextElementProvider)
			{
				SyntaxHighlight = documentTreeViewSettings.SyntaxHighlight,
				SingleClickExpandsChildren = documentTreeViewSettings.SingleClickExpandsTreeViewChildren,
				ShowAssemblyVersion = documentTreeViewSettings.ShowAssemblyVersion,
				ShowAssemblyPublicKeyToken = documentTreeViewSettings.ShowAssemblyPublicKeyToken,
				ShowToken = documentTreeViewSettings.ShowToken,
				Decompiler = decompilerService.Decompiler,
				DeserializeResources = documentTreeViewSettings.DeserializeResources,
				CanDragAndDrop = isGlobal
			};
			TreeViewOptions options = new TreeViewOptions
			{
				AllowDrop = true,
				IsVirtualizing = true,
				VirtualizationMode = VirtualizationMode.Recycling,
				TreeViewListener = this,
				RootNode = new RootNode
				{
					DropNodes = new Action<int, int[]>(this.OnDropNodes),
					DropFiles = new Action<int, string[]>(this.OnDropFiles)
				}
			};
			this.documentTreeNodeGroups = new DocumentTreeNodeGroups();
			this.dsDocumentNodeProvider = (from a in dsDocumentNodeProvider
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDsDocumentNodeProvider, IDsDocumentNodeProviderMetadata>>();
			this.TreeView = treeViewService.Create(new Guid(TreeViewConstants.DOCUMENT_TREEVIEW_GUID), options);
			this.TreeView.SelectionChanged += this.TreeView_SelectionChanged;
			this.DocumentService = documentService;
			this.DotNetImageService = dotNetImageService;
			this.dispatcher = Dispatcher.CurrentDispatcher;
			this.DocumentService.SetDispatcher(new Action<Action>(this.AddAction));
			documentService.CollectionChanged += this.DocumentService_CollectionChanged;
			decompilerService.DecompilerChanged += this.DecompilerService_DecompilerChanged;
			documentTreeViewSettings.PropertyChanged += this.DocumentTreeViewSettings_PropertyChanged;
			this.WpfCommands = wpfCommandService.GetCommands(ControlConstants.GUID_DOCUMENT_TREEVIEW);
			if (isGlobal)
			{
				menuService.InitializeContextMenu(this.TreeView.UIObject, new Guid(MenuConstants.GUIDOBJ_DOCUMENTS_TREEVIEW_GUID), new DocumentTreeView.GuidObjectsProvider(this.TreeView), null, null);
				wpfCommandService.Add(ControlConstants.GUID_DOCUMENT_TREEVIEW, this.TreeView.UIObject);
			}
			this.nodeFinders = (from a in mefFinders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDocumentTreeNodeDataFinder, IDocumentTreeNodeDataFinderMetadata>>();
			this.InitializeDocumentTreeNodeGroups();
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000AFB48 File Offset: 0x000ADD48
		internal void AddAction(Action callback)
		{
			if (!this.dispatcher.HasShutdownFinished && !this.dispatcher.HasShutdownStarted)
			{
				List<Action> obj = this.actionsToCall;
				bool callInvoke;
				lock (obj)
				{
					this.actionsToCall.Add(callback);
					callInvoke = (this.actionsToCall.Count == 1);
				}
				if (callInvoke)
				{
					this.dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(this.CallActions));
				}
			}
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x000AFBD4 File Offset: 0x000ADDD4
		void IDocumentTreeView.Dispose()
		{
			this.DocumentService.CollectionChanged -= this.DocumentService_CollectionChanged;
			this.decompilerService.DecompilerChanged -= this.DecompilerService_DecompilerChanged;
			this.documentTreeViewSettings.PropertyChanged -= this.DocumentTreeViewSettings_PropertyChanged;
			this.TreeView.SelectItems(Array.Empty<TreeNodeData>());
			this.DocumentService.Clear();
			this.TreeView.Root.Children.Clear();
			this.TreeView.Dispose();
			this.context.Clear();
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x000AFC6C File Offset: 0x000ADE6C
		private void RefilterNodes()
		{
			DocumentTreeNodeDataContext documentTreeNodeDataContext = this.context;
			int filterVersion = documentTreeNodeDataContext.FilterVersion;
			documentTreeNodeDataContext.FilterVersion = filterVersion + 1;
			((RootNode)this.TreeView.Root.Data).Refilter();
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x000AFCA8 File Offset: 0x000ADEA8
		private void InitializeDocumentTreeNodeGroups()
		{
			MemberKind[] orders = new MemberKind[]
			{
				this.documentTreeViewSettings.MemberKind0,
				this.documentTreeViewSettings.MemberKind1,
				this.documentTreeViewSettings.MemberKind2,
				this.documentTreeViewSettings.MemberKind3,
				this.documentTreeViewSettings.MemberKind4
			};
			this.documentTreeNodeGroups.SetMemberOrder(orders);
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x000AFD10 File Offset: 0x000ADF10
		private void CallActions()
		{
			List<Action> obj = this.actionsToCall;
			List<Action> list;
			lock (obj)
			{
				list = new List<Action>(this.actionsToCall);
				this.actionsToCall.Clear();
			}
			foreach (Action action in list)
			{
				action();
			}
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x000AFD9C File Offset: 0x000ADF9C
		private void DocumentTreeViewSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			IDocumentTreeViewSettings documentTreeViewSettings = (IDocumentTreeViewSettings)sender;
			string propertyName = e.PropertyName;
			if (propertyName == "SyntaxHighlight")
			{
				this.context.SyntaxHighlight = documentTreeViewSettings.SyntaxHighlight;
				this.RefreshNodes();
				return;
			}
			if (propertyName == "ShowAssemblyVersion")
			{
				this.context.ShowAssemblyVersion = documentTreeViewSettings.ShowAssemblyVersion;
				this.RefreshNodes();
				this.NotifyNodesTextRefreshed();
				return;
			}
			if (propertyName == "ShowAssemblyPublicKeyToken")
			{
				this.context.ShowAssemblyPublicKeyToken = documentTreeViewSettings.ShowAssemblyPublicKeyToken;
				this.RefreshNodes();
				this.NotifyNodesTextRefreshed();
				return;
			}
			if (propertyName == "ShowToken")
			{
				this.context.ShowToken = documentTreeViewSettings.ShowToken;
				this.RefreshNodes();
				this.NotifyNodesTextRefreshed();
				return;
			}
			if (propertyName == "SingleClickExpandsTreeViewChildren")
			{
				this.context.SingleClickExpandsChildren = documentTreeViewSettings.SingleClickExpandsTreeViewChildren;
				return;
			}
			if (!(propertyName == "DeserializeResources"))
			{
				return;
			}
			this.context.DeserializeResources = documentTreeViewSettings.DeserializeResources;
		}

		// Token: 0x140000D0 RID: 208
		// (add) Token: 0x06002AC7 RID: 10951 RVA: 0x000AFEA4 File Offset: 0x000AE0A4
		// (remove) Token: 0x06002AC8 RID: 10952 RVA: 0x000AFEDC File Offset: 0x000AE0DC
		public event EventHandler<EventArgs> NodesTextChanged;

		// Token: 0x06002AC9 RID: 10953 RVA: 0x000AFF11 File Offset: 0x000AE111
		private void NotifyNodesTextRefreshed()
		{
			EventHandler<EventArgs> nodesTextChanged = this.NodesTextChanged;
			if (nodesTextChanged == null)
			{
				return;
			}
			nodesTextChanged(this, EventArgs.Empty);
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x000AFF29 File Offset: 0x000AE129
		private void DecompilerService_DecompilerChanged(object sender, EventArgs e)
		{
			this.UpdateDecompiler(((IDecompilerService)sender).Decompiler);
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x000AFF3C File Offset: 0x000AE13C
		private void UpdateDecompiler(IDecompiler newDecompiler)
		{
			this.context.Decompiler = newDecompiler;
			this.RefreshNodes();
			this.RefilterNodes();
			this.NotifyNodesTextRefreshed();
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x000AFF5C File Offset: 0x000AE15C
		void IDocumentTreeView.SetDecompiler(IDecompiler decompiler)
		{
			if (decompiler == null)
			{
				return;
			}
			this.UpdateDecompiler(decompiler);
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x000AFF69 File Offset: 0x000AE169
		public void RefreshNodes(bool showMember, bool memberOrder)
		{
			if (showMember)
			{
				this.RefreshNodes();
				this.RefilterNodes();
			}
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000AFF7A File Offset: 0x000AE17A
		private void RefreshNodes()
		{
			this.TreeView.RefreshAllNodes();
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x000AFF88 File Offset: 0x000AE188
		private void DocumentService_CollectionChanged(object sender, NotifyDocumentCollectionChangedEventArgs e)
		{
			switch (e.Type)
			{
			case NotifyDocumentCollectionType.Clear:
			{
				DsDocumentNode[] oldNodes = (from a in this.TreeView.Root.Children
				select (DsDocumentNode)a.Data).ToArray<DsDocumentNode>();
				this.TreeView.Root.Children.Clear();
				this.DisableMemoryMappedIO(oldNodes);
				this.CallCollectionChanged(NotifyDocumentTreeViewCollectionChangedEventArgs.CreateClear(oldNodes));
				return;
			}
			case NotifyDocumentCollectionType.Add:
			{
				DocumentTreeView.AddDocumentInfo addDocumentInfo = e.Data as DocumentTreeView.AddDocumentInfo;
				DsDocumentNode newNode;
				int index;
				if (addDocumentInfo != null)
				{
					newNode = addDocumentInfo.DsDocumentNode;
					index = addDocumentInfo.Index;
					if (newNode.TreeNode == null)
					{
						this.TreeView.Create(newNode);
					}
				}
				else
				{
					newNode = this.CreateNode(null, e.Documents[0]);
					this.TreeView.Create(newNode);
					index = this.TreeView.Root.Children.Count;
				}
				if (index >= this.TreeView.Root.Children.Count)
				{
					index = this.TreeView.Root.Children.Count;
				}
				this.TreeView.Root.Children.Insert(index, newNode.TreeNode);
				this.CallCollectionChanged(NotifyDocumentTreeViewCollectionChangedEventArgs.CreateAdd(newNode));
				return;
			}
			case NotifyDocumentCollectionType.Remove:
			{
				Dictionary<DsDocumentNode, int> dict = new Dictionary<DsDocumentNode, int>();
				Dictionary<IDsDocument, DsDocumentNode> dict2 = new Dictionary<IDsDocument, DsDocumentNode>();
				int i = 0;
				foreach (DsDocumentNode j in this.TopNodes)
				{
					dict[j] = i++;
					dict2[j.Document] = j;
				}
				List<ValueTuple<DsDocumentNode, int>> list = new List<ValueTuple<DsDocumentNode, int>>(e.Documents.Select(delegate(IDsDocument a)
				{
					DsDocumentNode node;
					bool b = dict2.TryGetValue(a, out node);
					int k = -1;
					b = (b && dict.TryGetValue(node, out k));
					return new ValueTuple<DsDocumentNode, int>(node, b ? k : -1);
				}));
				list.Sort(([TupleElementNames(new string[]
				{
					"docNode",
					"index"
				})] ValueTuple<DsDocumentNode, int> a, [TupleElementNames(new string[]
				{
					"docNode",
					"index"
				})] ValueTuple<DsDocumentNode, int> b) => b.Item2.CompareTo(a.Item2));
				List<DsDocumentNode> removed = new List<DsDocumentNode>();
				foreach (ValueTuple<DsDocumentNode, int> t in list)
				{
					if (t.Item2 >= 0)
					{
						this.TreeView.Root.Children.RemoveAt(t.Item2);
						removed.Add(t.Item1);
					}
				}
				this.DisableMemoryMappedIO((from a in list
				select a.Item1).ToArray<DsDocumentNode>());
				this.CallCollectionChanged(NotifyDocumentTreeViewCollectionChangedEventArgs.CreateRemove(removed.ToArray()));
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x000B0258 File Offset: 0x000AE458
		public void Remove(IEnumerable<DsDocumentNode> nodes)
		{
			this.DocumentService.Remove(from a in nodes
			select a.Document);
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x000B028C File Offset: 0x000AE48C
		private void DisableMemoryMappedIO(DsDocumentNode[] nodes)
		{
			for (int i = 0; i < nodes.Length; i++)
			{
				foreach (IDsDocument document in nodes[i].Document.GetAllChildrenAndSelf())
				{
					MemoryMappedIOHelper.DisableMemoryMappedIO(document);
				}
			}
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x000B02F0 File Offset: 0x000AE4F0
		public DsDocumentNode CreateNode(DsDocumentNode owner, IDsDocument document)
		{
			Lazy<IDsDocumentNodeProvider, IDsDocumentNodeProviderMetadata>[] array = this.dsDocumentNodeProvider;
			for (int i = 0; i < array.Length; i++)
			{
				DsDocumentNode result = array[i].Value.Create(this, owner, document);
				if (result != null)
				{
					return result;
				}
			}
			return new UnknownDocumentNodeImpl(document);
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x000B0330 File Offset: 0x000AE530
		void ITreeViewListener.OnEvent(ITreeView treeView, TreeViewListenerEventArgs e)
		{
			if (e.Event == TreeViewListenerEvent.NodeCreated)
			{
				DocumentTreeNodeData d = ((ITreeNode)e.Argument).Data as DocumentTreeNodeData;
				if (d != null)
				{
					d.Context = this.context;
				}
				return;
			}
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x000B036B File Offset: 0x000AE56B
		public AssemblyDocumentNode CreateAssembly(IDsDotNetDocument asmDocument)
		{
			return (AssemblyDocumentNode)this.TreeView.Create(new AssemblyDocumentNodeImpl(asmDocument)).Data;
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x000B0388 File Offset: 0x000AE588
		public ModuleDocumentNode CreateModule(IDsDotNetDocument modDocument)
		{
			return (ModuleDocumentNode)this.TreeView.Create(new ModuleDocumentNodeImpl(modDocument)).Data;
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x000B03A5 File Offset: 0x000AE5A5
		public AssemblyReferenceNode Create(AssemblyRef asmRef, ModuleDef ownerModule)
		{
			return (AssemblyReferenceNode)this.TreeView.Create(new AssemblyReferenceNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.AssemblyRefTreeNodeGroupReferences), ownerModule, asmRef)).Data;
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x000B03CF File Offset: 0x000AE5CF
		public ModuleReferenceNode Create(ModuleRef modRef)
		{
			return (ModuleReferenceNode)this.TreeView.Create(new ModuleReferenceNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.ModuleRefTreeNodeGroupReferences), modRef)).Data;
		}

		// Token: 0x06002AD8 RID: 10968 RVA: 0x000B03F8 File Offset: 0x000AE5F8
		public MethodNode CreateEvent(MethodDef method)
		{
			return (MethodNode)this.TreeView.Create(new MethodNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupEvent), method)).Data;
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x000B0422 File Offset: 0x000AE622
		public MethodNode CreateProperty(MethodDef method)
		{
			return (MethodNode)this.TreeView.Create(new MethodNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupProperty), method)).Data;
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x000B044C File Offset: 0x000AE64C
		public NamespaceNode Create(string name)
		{
			return (NamespaceNode)this.TreeView.Create(new NamespaceNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.NamespaceTreeNodeGroupModule), name, new List<TypeDef>())).Data;
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x000B047A File Offset: 0x000AE67A
		public TypeNode Create(TypeDef type)
		{
			return (TypeNode)this.TreeView.Create(new TypeNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.TypeTreeNodeGroupNamespace), type)).Data;
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x000B04A3 File Offset: 0x000AE6A3
		public TypeNode CreateNested(TypeDef type)
		{
			return (TypeNode)this.TreeView.Create(new TypeNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.TypeTreeNodeGroupType), type)).Data;
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x000B04CC File Offset: 0x000AE6CC
		public MethodNode Create(MethodDef method)
		{
			return (MethodNode)this.TreeView.Create(new MethodNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodTreeNodeGroupType), method)).Data;
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x000B04F6 File Offset: 0x000AE6F6
		public PropertyNode Create(PropertyDef property)
		{
			return (PropertyNode)this.TreeView.Create(new PropertyNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.PropertyTreeNodeGroupType), property)).Data;
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x000B0520 File Offset: 0x000AE720
		public EventNode Create(EventDef @event)
		{
			return (EventNode)this.TreeView.Create(new EventNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.EventTreeNodeGroupType), @event)).Data;
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x000B054A File Offset: 0x000AE74A
		public FieldNode Create(FieldDef field)
		{
			return (FieldNode)this.TreeView.Create(new FieldNodeImpl(this.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.FieldTreeNodeGroupType), field)).Data;
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x000B0574 File Offset: 0x000AE774
		public DocumentTreeNodeData FindNode(object @ref)
		{
			if (@ref == null)
			{
				return null;
			}
			if (@ref is DocumentTreeNodeData)
			{
				return (DocumentTreeNodeData)@ref;
			}
			if (@ref is IDsDocument)
			{
				return this.FindNode((IDsDocument)@ref);
			}
			if (@ref is AssemblyDef)
			{
				return this.FindNode((AssemblyDef)@ref);
			}
			if (@ref is ModuleDef)
			{
				return this.FindNode((ModuleDef)@ref);
			}
			if (@ref is ITypeDefOrRef)
			{
				return this.FindNode(((ITypeDefOrRef)@ref).ResolveTypeDef());
			}
			if (@ref is IMethod && ((IMethod)@ref).MethodSig != null)
			{
				return this.FindNode(((IMethod)@ref).ResolveMethodDef());
			}
			if (@ref is IField)
			{
				return this.FindNode(((IField)@ref).ResolveFieldDef());
			}
			if (@ref is PropertyDef)
			{
				return this.FindNode((PropertyDef)@ref);
			}
			if (@ref is EventDef)
			{
				return this.FindNode((EventDef)@ref);
			}
			ISourceVariable sv = @ref as ISourceVariable;
			if (sv != null)
			{
				Parameter p = sv.Variable as Parameter;
				if (p != null)
				{
					ParamDef pd = p.ParamDef;
					if (pd != null)
					{
						return this.FindNode(pd.DeclaringMethod);
					}
				}
			}
			if (@ref is ParamDef)
			{
				return this.FindNode(((ParamDef)@ref).DeclaringMethod);
			}
			NamespaceRef nsRef = @ref as NamespaceRef;
			if (nsRef != null)
			{
				return this.FindNamespaceNode(nsRef.Module, nsRef.Namespace);
			}
			Lazy<IDocumentTreeNodeDataFinder, IDocumentTreeNodeDataFinderMetadata>[] array = this.nodeFinders;
			for (int i = 0; i < array.Length; i++)
			{
				DocumentTreeNodeData node = array[i].Value.FindNode(this, @ref);
				if (node != null)
				{
					return node;
				}
			}
			return null;
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x000B06F6 File Offset: 0x000AE8F6
		public DsDocumentNode FindNode(IDsDocument document)
		{
			if (document == null)
			{
				return null;
			}
			return this.Find(this.TopNodes, document);
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x000B070C File Offset: 0x000AE90C
		private DsDocumentNode Find(IEnumerable<DsDocumentNode> nodes, IDsDocument document)
		{
			foreach (DsDocumentNode i in nodes)
			{
				if (i.Document == document)
				{
					return i;
				}
				if (i.Document.Children.Count != 0)
				{
					i.TreeNode.EnsureChildrenLoaded();
					DsDocumentNode found = this.Find(i.TreeNode.DataChildren.OfType<DsDocumentNode>(), document);
					if (found != null)
					{
						return found;
					}
				}
			}
			return null;
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x000B079C File Offset: 0x000AE99C
		public AssemblyDocumentNode FindNode(AssemblyDef asm)
		{
			if (asm == null)
			{
				return null;
			}
			foreach (AssemblyDocumentNode i in this.TopNodes.OfType<AssemblyDocumentNode>())
			{
				if (i.Document.AssemblyDef == asm)
				{
					return i;
				}
			}
			return null;
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x000B0804 File Offset: 0x000AEA04
		public ModuleDocumentNode FindNode(ModuleDef mod)
		{
			if (mod == null)
			{
				return null;
			}
			foreach (AssemblyDocumentNode assemblyDocumentNode in this.TopNodes.OfType<AssemblyDocumentNode>())
			{
				assemblyDocumentNode.TreeNode.EnsureChildrenLoaded();
				foreach (ModuleDocumentNode i in assemblyDocumentNode.TreeNode.DataChildren.OfType<ModuleDocumentNode>())
				{
					if (i.Document.ModuleDef == mod)
					{
						return i;
					}
				}
			}
			foreach (ModuleDocumentNode j in this.TopNodes.OfType<ModuleDocumentNode>())
			{
				if (j.Document.ModuleDef == mod)
				{
					return j;
				}
			}
			return null;
		}

		// Token: 0x06002AE6 RID: 10982 RVA: 0x000B0900 File Offset: 0x000AEB00
		public TypeNode FindNode(TypeDef td)
		{
			if (td == null)
			{
				return null;
			}
			List<TypeDef> types = new List<TypeDef>();
			for (TypeDef t = td; t != null; t = t.DeclaringType)
			{
				types.Add(t);
			}
			types.Reverse();
			ModuleDocumentNode modNode = this.FindNode(types[0].Module);
			if (modNode == null)
			{
				return null;
			}
			NamespaceNode nsNode = modNode.FindNode(types[0].Namespace);
			if (nsNode == null)
			{
				return null;
			}
			TypeNode typeNode = this.FindNode(nsNode, types[0]);
			if (typeNode == null)
			{
				return null;
			}
			for (int i = 1; i < types.Count; i++)
			{
				TypeNode childNode = this.FindNode(typeNode, types[i]);
				if (childNode == null)
				{
					return null;
				}
				typeNode = childNode;
			}
			return typeNode;
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x000B09B4 File Offset: 0x000AEBB4
		private TypeNode FindNode(NamespaceNode nsNode, TypeDef type)
		{
			if (nsNode == null || type == null)
			{
				return null;
			}
			nsNode.TreeNode.EnsureChildrenLoaded();
			foreach (TypeNode i in nsNode.TreeNode.DataChildren.OfType<TypeNode>())
			{
				if (i.TypeDef == type)
				{
					return i;
				}
			}
			return null;
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x000B0A28 File Offset: 0x000AEC28
		private TypeNode FindNode(TypeNode typeNode, TypeDef type)
		{
			if (typeNode == null || type == null)
			{
				return null;
			}
			typeNode.TreeNode.EnsureChildrenLoaded();
			foreach (TypeNode i in typeNode.TreeNode.DataChildren.OfType<TypeNode>())
			{
				if (i.TypeDef == type)
				{
					return i;
				}
			}
			return null;
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x000B0A9C File Offset: 0x000AEC9C
		public NamespaceNode FindNamespaceNode(IDsDocument module, string @namespace)
		{
			ModuleDocumentNode modNode = this.FindNode(module) as ModuleDocumentNode;
			if (modNode != null)
			{
				return modNode.FindNode(@namespace);
			}
			return null;
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x000B0AC4 File Offset: 0x000AECC4
		public MethodNode FindNode(MethodDef md)
		{
			if (md == null)
			{
				return null;
			}
			TypeNode typeNode = this.FindNode(md.DeclaringType);
			if (typeNode == null)
			{
				return null;
			}
			typeNode.TreeNode.EnsureChildrenLoaded();
			foreach (MethodNode i in typeNode.TreeNode.DataChildren.OfType<MethodNode>())
			{
				if (i.MethodDef == md)
				{
					return i;
				}
			}
			foreach (PropertyNode propertyNode in typeNode.TreeNode.DataChildren.OfType<PropertyNode>())
			{
				propertyNode.TreeNode.EnsureChildrenLoaded();
				foreach (MethodNode j in propertyNode.TreeNode.DataChildren.OfType<MethodNode>())
				{
					if (j.MethodDef == md)
					{
						return j;
					}
				}
			}
			foreach (EventNode eventNode in typeNode.TreeNode.DataChildren.OfType<EventNode>())
			{
				eventNode.TreeNode.EnsureChildrenLoaded();
				foreach (MethodNode k in eventNode.TreeNode.DataChildren.OfType<MethodNode>())
				{
					if (k.MethodDef == md)
					{
						return k;
					}
				}
			}
			return null;
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x000B0C84 File Offset: 0x000AEE84
		public FieldNode FindNode(FieldDef fd)
		{
			if (fd == null)
			{
				return null;
			}
			TypeNode typeNode = this.FindNode(fd.DeclaringType);
			if (typeNode == null)
			{
				return null;
			}
			typeNode.TreeNode.EnsureChildrenLoaded();
			foreach (FieldNode i in typeNode.TreeNode.DataChildren.OfType<FieldNode>())
			{
				if (i.FieldDef == fd)
				{
					return i;
				}
			}
			return null;
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x000B0D08 File Offset: 0x000AEF08
		public PropertyNode FindNode(PropertyDef pd)
		{
			if (pd == null)
			{
				return null;
			}
			TypeNode typeNode = this.FindNode(pd.DeclaringType);
			if (typeNode == null)
			{
				return null;
			}
			typeNode.TreeNode.EnsureChildrenLoaded();
			foreach (PropertyNode i in typeNode.TreeNode.DataChildren.OfType<PropertyNode>())
			{
				if (i.PropertyDef == pd)
				{
					return i;
				}
			}
			return null;
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x000B0D8C File Offset: 0x000AEF8C
		public EventNode FindNode(EventDef ed)
		{
			if (ed == null)
			{
				return null;
			}
			TypeNode typeNode = this.FindNode(ed.DeclaringType);
			if (typeNode == null)
			{
				return null;
			}
			typeNode.TreeNode.EnsureChildrenLoaded();
			foreach (EventNode i in typeNode.TreeNode.DataChildren.OfType<EventNode>())
			{
				if (i.EventDef == ed)
				{
					return i;
				}
			}
			return null;
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x000B0E10 File Offset: 0x000AF010
		public IEnumerable<ModuleDocumentNode> GetAllModuleNodes()
		{
			foreach (DsDocumentNode node in this.TopNodes)
			{
				ModuleDocumentNode modNode = node as ModuleDocumentNode;
				if (modNode != null)
				{
					yield return modNode;
				}
				else
				{
					AssemblyDocumentNode asmNode = node as AssemblyDocumentNode;
					if (asmNode != null)
					{
						asmNode.TreeNode.EnsureChildrenLoaded();
						foreach (TreeNodeData treeNodeData in asmNode.TreeNode.DataChildren)
						{
							ModuleDocumentNode modNode2 = treeNodeData as ModuleDocumentNode;
							if (modNode2 != null)
							{
								yield return modNode2;
							}
						}
						IEnumerator<TreeNodeData> enumerator2 = null;
					}
				}
			}
			IEnumerator<DsDocumentNode> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x000B0E20 File Offset: 0x000AF020
		public IEnumerable<DsDocumentNode> GetAllCreatedDocumentNodes()
		{
			foreach (DsDocumentNode i in this.GetAllCreatedDsDocumentNodes(this.TopNodes))
			{
				yield return i;
			}
			IEnumerator<DsDocumentNode> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x000B0E30 File Offset: 0x000AF030
		private IEnumerable<DsDocumentNode> GetAllCreatedDsDocumentNodes(IEnumerable<TreeNodeData> nodes)
		{
			foreach (TreeNodeData i in nodes)
			{
				DsDocumentNode fn = i as DsDocumentNode;
				if (fn != null)
				{
					yield return fn;
					foreach (DsDocumentNode c in this.GetAllCreatedDsDocumentNodes(fn.TreeNode.DataChildren))
					{
						yield return c;
					}
					IEnumerator<DsDocumentNode> enumerator2 = null;
				}
				fn = null;
			}
			IEnumerator<TreeNodeData> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x000B0E47 File Offset: 0x000AF047
		public void AddNode(DsDocumentNode documentNode, int index)
		{
			if (documentNode == null)
			{
				throw new ArgumentNullException("documentNode");
			}
			this.DocumentService.ForceAdd(documentNode.Document, false, new DocumentTreeView.AddDocumentInfo(documentNode, index));
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x000B0E74 File Offset: 0x000AF074
		private void OnDropNodes(int index, int[] nodeIndexes)
		{
			if (!this.context.CanDragAndDrop)
			{
				return;
			}
			nodeIndexes = nodeIndexes.Distinct<int>().ToArray<int>();
			if (nodeIndexes.Length == 0)
			{
				return;
			}
			IList<ITreeNode> children = this.TreeView.Root.Children;
			if ((ulong)index > (ulong)((long)children.Count))
			{
				return;
			}
			ITreeNode insertNode = (index == children.Count) ? null : children[index];
			List<ITreeNode> movedNodes = new List<ITreeNode>();
			Array.Sort<int>(nodeIndexes, (int a, int b) => b.CompareTo(a));
			foreach (int j in nodeIndexes)
			{
				if ((ulong)j < (ulong)((long)children.Count))
				{
					movedNodes.Add(children[j]);
					children.RemoveAt(j);
				}
			}
			movedNodes.Reverse();
			if (movedNodes.Count == 0)
			{
				return;
			}
			int insertIndex = children.IndexOf(insertNode);
			if (insertIndex < 0)
			{
				insertIndex = children.Count;
			}
			for (int k = 0; k < movedNodes.Count; k++)
			{
				children.Insert(insertIndex + k, movedNodes[k]);
			}
			this.TreeView.SelectItems(from a in movedNodes
			select a.Data);
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x000B0FB0 File Offset: 0x000AF1B0
		private void OnDropFiles(int index, string[] filenames)
		{
			if (this.mruList == null)
			{
				return;
			}
			if (!this.context.CanDragAndDrop)
			{
				return;
			}
			filenames = DocumentTreeView.GetFiles(filenames);
			string[] origFilenames = filenames;
			IDsDocument[] documents = this.DocumentService.GetDocuments();
			Dictionary<string, IDsDocument> toDoc = new Dictionary<string, IDsDocument>(StringComparer.OrdinalIgnoreCase);
			foreach (IDsDocument document in documents)
			{
				string filename = document.Filename ?? string.Empty;
				toDoc[filename] = document;
			}
			foreach (string filename2 in filenames)
			{
				IDsDocument doc;
				if (File.Exists(filename2) && toDoc.TryGetValue(filename2, out doc))
				{
					doc.IsAutoLoaded = false;
				}
			}
			filenames = (from a in filenames
			where File.Exists(a) && !toDoc.ContainsKey(a)
			select a).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy((string a) => Path.GetFileNameWithoutExtension(a), StringComparer.CurrentCultureIgnoreCase).ToArray<string>();
			TreeNodeData newSelectedNode = null;
			WshShell ws = null;
			try
			{
				ws = (WshShell)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8")));
			}
			catch
			{
				ws = null;
			}
			int i = 0;
			int j = 0;
			while (i < filenames.Length)
			{
				if (ws != null)
				{
					try
					{
						if (filenames[i].EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
						{
							if (DocumentTreeView.<>o__93.<>p__0 == null)
							{
								DocumentTreeView.<>o__93.<>p__0 = CallSite<Func<CallSite, object, IWshShortcut>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IWshShortcut), typeof(DocumentTreeView)));
							}
							IWshShortcut sc = DocumentTreeView.<>o__93.<>p__0.Target(DocumentTreeView.<>o__93.<>p__0, ws.CreateShortcut(filenames[i]));
							filenames[i] = sc.TargetPath;
						}
					}
					catch
					{
						ws = null;
					}
				}
				IDsDocument document2 = this.DocumentService.TryCreateOnly(DsDocumentInfo.CreateDocument(filenames[i]));
				if (document2 != null)
				{
					if (filenames.Length > 1)
					{
						switch (this.documentTreeViewSettings.FilterDraggedItems)
						{
						case DocumentFilterType.AllSupported:
							if (document2 is DsUnknownDocument)
							{
								goto IL_25B;
							}
							break;
						case DocumentFilterType.DotNetOnly:
							if (!(document2 is IDsDotNetDocument))
							{
								goto IL_25B;
							}
							break;
						}
					}
					DsDocumentNode node = this.CreateNode(null, document2);
					this.DocumentService.ForceAdd(document2, false, new DocumentTreeView.AddDocumentInfo(node, index + j++));
					this.mruList.Add(document2.Filename);
					if (newSelectedNode == null)
					{
						newSelectedNode = node;
					}
					toDoc[document2.Filename] = document2;
				}
				IL_25B:
				i++;
			}
			if (filenames.Any<string>() && !filenames.Any((string f) => toDoc.ContainsKey(f)))
			{
				MsgBox.Instance.Show(dnSpy_Resources.AssemblyExplorer_AllFilesFilteredOut, MsgBoxButton.OK, null);
			}
			if (newSelectedNode == null)
			{
				string filename3 = origFilenames.FirstOrDefault((string a) => File.Exists(a));
				if (filename3 != null)
				{
					FilenameKey key = new FilenameKey(filename3);
					IDsDocument document3 = this.DocumentService.GetDocuments().FirstOrDefault((IDsDocument a) => key.Equals(a.Key));
					newSelectedNode = this.FindNode(document3);
				}
			}
			if (newSelectedNode != null)
			{
				this.TreeView.SelectItems(new TreeNodeData[]
				{
					newSelectedNode
				});
			}
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x000B12F8 File Offset: 0x000AF4F8
		private static string[] GetFiles(string[] filenames)
		{
			List<string> result = new List<string>(filenames.Length);
			foreach (string filename in filenames)
			{
				if (File.Exists(filename))
				{
					result.Add(filename);
				}
				else if (Directory.Exists(filename))
				{
					result.AddRange(Directory.GetFiles(filename, "*", SearchOption.AllDirectories));
				}
			}
			return result.ToArray();
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x000B1354 File Offset: 0x000AF554
		private DsDocumentNode[] GetNewSortedNodes()
		{
			DsDocumentNode[] origOrder = this.TopNodes.ToArray<DsDocumentNode>();
			List<ValueTuple<DsDocumentNode, int>> list = origOrder.Select((DsDocumentNode a, int i) => new ValueTuple<DsDocumentNode, int>(a, i)).ToList<ValueTuple<DsDocumentNode, int>>();
			list.Sort(DocumentTreeView.DsDocumentNodeComparer.Instance);
			DsDocumentNode[] sorted = (from a in list
			select a.Item1).ToArray<DsDocumentNode>();
			if (DocumentTreeView.Equals(sorted, origOrder))
			{
				return null;
			}
			return sorted;
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06002AF6 RID: 10998 RVA: 0x000B13D8 File Offset: 0x000AF5D8
		public bool CanSortTopNodes
		{
			get
			{
				return this.GetNewSortedNodes() != null;
			}
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x000B13E4 File Offset: 0x000AF5E4
		public void SortTopNodes()
		{
			DsDocumentNode[] sortedDocuments = this.GetNewSortedNodes();
			if (sortedDocuments == null)
			{
				return;
			}
			TreeNodeData[] selectedNodes = this.TreeView.SelectedItems;
			bool old = this.disable_SelectionChanged;
			try
			{
				this.disable_SelectionChanged = true;
				this.TreeView.Root.Children.Clear();
				foreach (DsDocumentNode i in sortedDocuments)
				{
					this.TreeView.Root.Children.Add(i.TreeNode);
				}
				this.TreeView.SelectItems(selectedNodes);
			}
			finally
			{
				this.disable_SelectionChanged = old;
			}
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000B1488 File Offset: 0x000AF688
		private static bool Equals(IList<DsDocumentNode> a, IList<DsDocumentNode> b)
		{
			if (a.Count != b.Count)
			{
				return false;
			}
			for (int i = 0; i < a.Count; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04001093 RID: 4243
		private readonly DocumentTreeNodeDataContext context;

		// Token: 0x04001094 RID: 4244
		private readonly AssemblyExplorerMostRecentlyUsedList mruList;

		// Token: 0x04001095 RID: 4245
		private readonly Lazy<IDsDocumentNodeProvider, IDsDocumentNodeProviderMetadata>[] dsDocumentNodeProvider;

		// Token: 0x04001096 RID: 4246
		private readonly Lazy<IDocumentTreeNodeDataFinder, IDocumentTreeNodeDataFinderMetadata>[] nodeFinders;

		// Token: 0x04001097 RID: 4247
		private readonly DocumentTreeNodeGroups documentTreeNodeGroups;

		// Token: 0x0400109F RID: 4255
		private bool disable_SelectionChanged;

		// Token: 0x040010A0 RID: 4256
		private readonly IDecompilerService decompilerService;

		// Token: 0x040010A1 RID: 4257
		private readonly IDocumentTreeViewSettings documentTreeViewSettings;

		// Token: 0x040010A2 RID: 4258
		private readonly Dispatcher dispatcher;

		// Token: 0x040010A3 RID: 4259
		private readonly List<Action> actionsToCall = new List<Action>();

		// Token: 0x02000B03 RID: 2819
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x060045EE RID: 17902 RVA: 0x0010335B File Offset: 0x0010155B
			public GuidObjectsProvider(ITreeView treeView)
			{
				this.treeView = treeView;
			}

			// Token: 0x060045EF RID: 17903 RVA: 0x0010336A File Offset: 0x0010156A
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				yield return new GuidObject(MenuConstants.GUIDOBJ_TREEVIEW_NODES_ARRAY_GUID, this.treeView.TopLevelSelection);
				yield break;
			}

			// Token: 0x04001F83 RID: 8067
			private readonly ITreeView treeView;
		}

		// Token: 0x02000B04 RID: 2820
		private sealed class AddDocumentInfo
		{
			// Token: 0x060045F0 RID: 17904 RVA: 0x0010337A File Offset: 0x0010157A
			public AddDocumentInfo(DsDocumentNode documentNode, int index)
			{
				this.DsDocumentNode = documentNode;
				this.Index = index;
			}

			// Token: 0x04001F84 RID: 8068
			public readonly DsDocumentNode DsDocumentNode;

			// Token: 0x04001F85 RID: 8069
			public readonly int Index;
		}

		// Token: 0x02000B05 RID: 2821
		private sealed class DsDocumentNodeComparer : IComparer<ValueTuple<DsDocumentNode, int>>
		{
			// Token: 0x060045F1 RID: 17905 RVA: 0x00103390 File Offset: 0x00101590
			public int Compare(ValueTuple<DsDocumentNode, int> x, ValueTuple<DsDocumentNode, int> y)
			{
				if (x.Equals(y))
				{
					return 0;
				}
				int c = DocumentTreeView.DsDocumentNodeComparer.GetIsAutoLoadedOrder(x.Item1.Document.IsAutoLoaded).CompareTo(DocumentTreeView.DsDocumentNodeComparer.GetIsAutoLoadedOrder(y.Item1.Document.IsAutoLoaded));
				if (c != 0)
				{
					return c;
				}
				c = StringComparer.InvariantCultureIgnoreCase.Compare(x.ToString(), y.ToString());
				if (c != 0)
				{
					return c;
				}
				return x.Item2.CompareTo(y.Item2);
			}

			// Token: 0x060045F2 RID: 17906 RVA: 0x0010341D File Offset: 0x0010161D
			private static int GetIsAutoLoadedOrder(bool b)
			{
				if (!b)
				{
					return 0;
				}
				return 1;
			}

			// Token: 0x04001F86 RID: 8070
			public static readonly DocumentTreeView.DsDocumentNodeComparer Instance = new DocumentTreeView.DsDocumentNodeComparer();
		}
	}
}
