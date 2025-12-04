using System;
using System.Collections.Generic;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.Tabs;
using dnSpy.Contracts.TreeView;
using dnSpy.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005B0 RID: 1456
	internal sealed class SerializedTab
	{
		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06002DB3 RID: 11699 RVA: 0x000BAAE5 File Offset: 0x000B8CE5
		public ISettingsSection Content { get; }

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06002DB4 RID: 11700 RVA: 0x000BAAED File Offset: 0x000B8CED
		public ISettingsSection TabUI { get; }

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06002DB5 RID: 11701 RVA: 0x000BAAF5 File Offset: 0x000B8CF5
		public ISettingsSection UI { get; }

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06002DB6 RID: 11702 RVA: 0x000BAAFD File Offset: 0x000B8CFD
		public List<SerializedPath> Paths { get; }

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06002DB7 RID: 11703 RVA: 0x000BAB05 File Offset: 0x000B8D05
		public List<DsDocumentInfo> AutoLoadedDocuments { get; }

		// Token: 0x06002DB8 RID: 11704 RVA: 0x000BAB0D File Offset: 0x000B8D0D
		private SerializedTab(ISettingsSection content, ISettingsSection tabContentUI, ISettingsSection ui, List<SerializedPath> paths, List<DsDocumentInfo> autoLoadedDocuments)
		{
			this.Content = content;
			this.TabUI = tabContentUI;
			this.UI = ui;
			this.Paths = paths;
			this.AutoLoadedDocuments = autoLoadedDocuments;
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x000BAB3C File Offset: 0x000B8D3C
		public static SerializedTab TryLoad(ISettingsSection section)
		{
			ISettingsSection contentSect = section.TryGetSection("Content");
			if (contentSect == null || contentSect.Attribute<Guid?>("_g_") == null)
			{
				return null;
			}
			ISettingsSection uiSect = section.TryGetSection("UI");
			if (uiSect == null)
			{
				return null;
			}
			ISettingsSection tabUISect = section.TryGetSection("TabUI");
			if (tabUISect == null)
			{
				return null;
			}
			List<SerializedPath> paths = new List<SerializedPath>();
			foreach (ISettingsSection pathSection in section.SectionsWithName("Path"))
			{
				paths.Add(SerializedPath.Load(pathSection));
			}
			List<DsDocumentInfo> autoLoadedDocuments = new List<DsDocumentInfo>();
			ISettingsSection[] array = section.SectionsWithName("File");
			for (int i = 0; i < array.Length; i++)
			{
				DsDocumentInfo? info = DsDocumentInfoSerializer.TryLoad(array[i]);
				if (info != null)
				{
					autoLoadedDocuments.Add(info.Value);
				}
			}
			return new SerializedTab(contentSect, tabUISect, uiSect, paths, autoLoadedDocuments);
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x000BAC24 File Offset: 0x000B8E24
		public void Save(ISettingsSection section)
		{
			section.CreateSection("Content").CopyFrom(this.Content);
			section.CreateSection("UI").CopyFrom(this.UI);
			section.CreateSection("TabUI").CopyFrom(this.TabUI);
			foreach (SerializedPath serializedPath in this.Paths)
			{
				serializedPath.Save(section.CreateSection("Path"));
			}
			foreach (DsDocumentInfo f in this.AutoLoadedDocuments)
			{
				DsDocumentInfoSerializer.Save(section.CreateSection("File"), f);
			}
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x000BAD10 File Offset: 0x000B8F10
		public static SerializedTab TryCreate(IDocumentTabContentFactoryService documentTabContentFactoryService, IDocumentTab tab)
		{
			SettingsSection contentSect = new SettingsSection("Content");
			Guid? guid = documentTabContentFactoryService.Serialize(tab.Content, contentSect);
			if (guid == null)
			{
				return null;
			}
			contentSect.Attribute<Guid>("_g_", guid.Value);
			SettingsSection uiSect = new SettingsSection("UI");
			tab.UIContext.SerializeUIState(uiSect, tab.UIContext.CreateUIState());
			SettingsSection tabUISect = new SettingsSection("TabUI");
			tab.SerializeUI(tabUISect);
			List<SerializedPath> paths = new List<SerializedPath>();
			foreach (DocumentTreeNodeData node in tab.Content.Nodes)
			{
				paths.Add(SerializedPath.Create(node));
			}
			List<DsDocumentInfo> autoLoadedDocuments = new List<DsDocumentInfo>();
			foreach (DsDocumentInfo f in SerializedTab.GetAutoLoadedDocuments(tab.Content.Nodes))
			{
				autoLoadedDocuments.Add(f);
			}
			return new SerializedTab(contentSect, tabUISect, uiSect, paths, autoLoadedDocuments);
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x000BAE44 File Offset: 0x000B9044
		private static IEnumerable<DsDocumentInfo> GetAutoLoadedDocuments(IEnumerable<DocumentTreeNodeData> nodes)
		{
			HashSet<TreeNodeData> hash = new HashSet<TreeNodeData>();
			foreach (DocumentTreeNodeData self in nodes)
			{
				DsDocumentNode document = self.GetTopNode();
				if (document != null && !hash.Contains(document))
				{
					hash.Add(document);
					if (document.Document.IsAutoLoaded)
					{
						DsDocumentInfo? info = document.Document.SerializedDocument;
						if (info != null)
						{
							yield return info.Value;
						}
					}
				}
			}
			IEnumerator<DocumentTreeNodeData> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x000BAE54 File Offset: 0x000B9054
		public IEnumerable<object> TryRestore(DocumentTabService documentTabService, IDocumentTabContentFactoryService documentTabContentFactoryService, ITabGroup g)
		{
			Guid? guid = this.Content.Attribute<Guid?>("_g_");
			if (guid == null)
			{
				yield break;
			}
			SerializedTab.GetNodesContext ctx = new SerializedTab.GetNodesContext();
			foreach (object o in this.GetNodes(ctx, documentTabService.DocumentTreeView))
			{
				yield return o;
			}
			IEnumerator<object> enumerator = null;
			if (ctx.Nodes == null)
			{
				yield break;
			}
			DocumentTabContent tabContent = documentTabContentFactoryService.Deserialize(guid.Value, this.Content, ctx.Nodes);
			yield return null;
			if (tabContent == null)
			{
				yield break;
			}
			documentTabService.Add(g, tabContent, null, delegate(ShowTabContentEventArgs a)
			{
				if (a.Success)
				{
					DocumentTabUIContext uicontext = tabContent.DocumentTab.UIContext;
					tabContent.DocumentTab.DeserializeUI(this.TabUI);
					object obj = uicontext.DeserializeUIState(this.UI);
					uicontext.RestoreUIState(obj);
				}
			});
			yield return null;
			yield break;
			yield break;
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x000BAE79 File Offset: 0x000B9079
		private IEnumerable<object> GetNodes(SerializedTab.GetNodesContext ctx, IDocumentTreeView documentTreeView)
		{
			List<DocumentTreeNodeData> list = new List<DocumentTreeNodeData>();
			ITreeNode root = documentTreeView.TreeView.Root;
			FindNodeContext findCtx = new FindNodeContext();
			foreach (SerializedPath path in this.Paths)
			{
				foreach (object o in path.FindNode(findCtx, root))
				{
					yield return o;
				}
				IEnumerator<object> enumerator2 = null;
				if (findCtx.Node == null)
				{
					yield break;
				}
				list.Add(findCtx.Node);
			}
			List<SerializedPath>.Enumerator enumerator = default(List<SerializedPath>.Enumerator);
			ctx.Nodes = list.ToArray();
			yield break;
			yield break;
		}

		// Token: 0x040011A7 RID: 4519
		private const string CONTENT_SECTION = "Content";

		// Token: 0x040011A8 RID: 4520
		private const string UI_SECTION = "UI";

		// Token: 0x040011A9 RID: 4521
		private const string TAB_UI_SECTION = "TabUI";

		// Token: 0x040011AA RID: 4522
		private const string PATH_SECTION = "Path";

		// Token: 0x040011AB RID: 4523
		private const string CONTENT_GUID_ATTR = "_g_";

		// Token: 0x040011AC RID: 4524
		private const string AUTOLOADED_SECTION = "File";

		// Token: 0x02000B86 RID: 2950
		private sealed class GetNodesContext
		{
			// Token: 0x0400214F RID: 8527
			public DocumentTreeNodeData[] Nodes;
		}
	}
}
