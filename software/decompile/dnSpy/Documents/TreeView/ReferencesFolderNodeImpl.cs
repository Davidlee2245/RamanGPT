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
	// Token: 0x0200054C RID: 1356
	internal sealed class ReferencesFolderNodeImpl : ReferencesFolderNode
	{
		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06002B6D RID: 11117 RVA: 0x000B27D8 File Offset: 0x000B09D8
		public override Guid Guid
		{
			get
			{
				return new Guid("D2C27572-6874-4287-BE59-2D2A28C4D80B");
			}
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x000B27E4 File Offset: 0x000B09E4
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.Reference;
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06002B6F RID: 11119 RVA: 0x000B27EB File Offset: 0x000B09EB
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002B70 RID: 11120 RVA: 0x000B27F9 File Offset: 0x000B09F9
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x000B2807 File Offset: 0x000B0A07
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B72 RID: 11122 RVA: 0x000B280F File Offset: 0x000B0A0F
		public ReferencesFolderNodeImpl(ITreeNodeGroup treeNodeGroup, ModuleDocumentNode moduleNode)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.moduleNode = moduleNode;
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x000B2825 File Offset: 0x000B0A25
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, dnSpy_Resources.ReferencesFolder);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
			}
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x000B284A File Offset: 0x000B0A4A
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (AssemblyRef asmRef in this.moduleNode.Document.ModuleDef.GetAssemblyRefs())
			{
				yield return new AssemblyReferenceNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.AssemblyRefTreeNodeGroupReferences), this.moduleNode.Document.ModuleDef, asmRef);
			}
			IEnumerator<AssemblyRef> enumerator = null;
			foreach (ModuleRef modRef in this.moduleNode.Document.ModuleDef.GetModuleRefs())
			{
				yield return new ModuleReferenceNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.ModuleRefTreeNodeGroupReferences), modRef);
			}
			IEnumerator<ModuleRef> enumerator2 = null;
			yield break;
			yield break;
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x000B285A File Offset: 0x000B0A5A
		public override AssemblyReferenceNode Create(AssemblyRef asmRef)
		{
			return base.Context.DocumentTreeView.Create(asmRef, this.moduleNode.Document.ModuleDef);
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x000B287D File Offset: 0x000B0A7D
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return filter.GetResult(this).FilterType;
		}

		// Token: 0x040010CF RID: 4303
		private readonly ModuleDocumentNode moduleNode;
	}
}
