using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000554 RID: 1364
	internal sealed class EventReferencesFolderNodeImpl : EventReferencesFolderNode
	{
		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06002BB3 RID: 11187 RVA: 0x000B2ECF File Offset: 0x000B10CF
		public override Guid Guid
		{
			get
			{
				return new Guid("F9FC4077-674A-4609-ADE4-058B9A8A5C87");
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06002BB4 RID: 11188 RVA: 0x000B2EDB File Offset: 0x000B10DB
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x000B2EE9 File Offset: 0x000B10E9
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06002BB6 RID: 11190 RVA: 0x000B2EF7 File Offset: 0x000B10F7
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002BB7 RID: 11191 RVA: 0x000B2EFF File Offset: 0x000B10FF
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.EventPublic;
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x000B2F08 File Offset: 0x000B1108
		public EventReferencesFolderNodeImpl(ITreeNodeGroup treeNodeGroup, Dictionary<IMethod, HashSet<IMethod>> eventDict)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.eventDict = eventDict;
			foreach (KeyValuePair<IMethod, HashSet<IMethod>> kv in eventDict)
			{
				ITypeDefOrRef declaringType = kv.Key.DeclaringType;
				this.scope = ((declaringType != null) ? declaringType.Scope : null);
				if (this.scope != null)
				{
					break;
				}
			}
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x000B2F8C File Offset: 0x000B118C
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (KeyValuePair<IMethod, HashSet<IMethod>> kv in this.eventDict)
			{
				IMethod @event = kv.Key;
				yield return new EventReferenceNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.EventReferenceTreeNodeGroupEventReferencesFolder), @event);
			}
			Dictionary<IMethod, HashSet<IMethod>>.Enumerator enumerator = default(Dictionary<IMethod, HashSet<IMethod>>.Enumerator);
			this.eventDict = null;
			yield break;
			yield break;
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x000B2F9C File Offset: 0x000B119C
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, dnSpy_Resources.TreeViewEventsFolder);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteScope(output, this.scope);
			}
		}

		// Token: 0x040010E2 RID: 4322
		private Dictionary<IMethod, HashSet<IMethod>> eventDict;

		// Token: 0x040010E3 RID: 4323
		private readonly IScope scope;
	}
}
