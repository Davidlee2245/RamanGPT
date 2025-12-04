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
	// Token: 0x02000550 RID: 1360
	internal sealed class TypeReferencesFolderNodeImpl : TypeReferencesFolderNode
	{
		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x000B2B70 File Offset: 0x000B0D70
		public override Guid Guid
		{
			get
			{
				return new Guid("83ACAAE4-9259-4604-BC85-B39A35B07FD4");
			}
		}

		// Token: 0x06002B94 RID: 11156 RVA: 0x000B2B7C File Offset: 0x000B0D7C
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.Reference;
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06002B95 RID: 11157 RVA: 0x000B2B83 File Offset: 0x000B0D83
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x000B2B91 File Offset: 0x000B0D91
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06002B97 RID: 11159 RVA: 0x000B2B9F File Offset: 0x000B0D9F
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B98 RID: 11160 RVA: 0x000B2BA7 File Offset: 0x000B0DA7
		public TypeReferencesFolderNodeImpl(ITreeNodeGroup treeNodeGroup, ModuleDocumentNode moduleNode)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.moduleNode = moduleNode;
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x000B2BBD File Offset: 0x000B0DBD
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, dnSpy_Resources.TypeReferencesFolder);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
			}
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x000B2BE2 File Offset: 0x000B0DE2
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			ModuleDefMD module = this.moduleNode.Document.ModuleDef as ModuleDefMD;
			if (module != null)
			{
				Dictionary<ITypeDefOrRef, TypeRefInfo> typeDict = new MemberReferenceFinder(module).Find();
				foreach (KeyValuePair<ITypeDefOrRef, TypeRefInfo> kv in typeDict)
				{
					ITypeDefOrRef type = kv.Key;
					TypeRefInfo typeInfo = kv.Value;
					yield return new TypeReferenceNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.TypeReferenceTreeNodeGroupTypeReferences), type, typeInfo);
				}
				Dictionary<ITypeDefOrRef, TypeRefInfo>.Enumerator enumerator = default(Dictionary<ITypeDefOrRef, TypeRefInfo>.Enumerator);
			}
			yield break;
			yield break;
		}

		// Token: 0x040010D7 RID: 4311
		private readonly ModuleDocumentNode moduleNode;
	}
}
