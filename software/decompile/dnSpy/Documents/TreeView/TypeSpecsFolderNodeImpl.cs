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
	// Token: 0x02000551 RID: 1361
	internal sealed class TypeSpecsFolderNodeImpl : TypeSpecsFolderNode
	{
		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06002B9B RID: 11163 RVA: 0x000B2BF2 File Offset: 0x000B0DF2
		public override Guid Guid
		{
			get
			{
				return new Guid("153D216A-2BD1-4225-BC4D-E455946B9256");
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06002B9C RID: 11164 RVA: 0x000B2BFE File Offset: 0x000B0DFE
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x000B2C0C File Offset: 0x000B0E0C
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06002B9E RID: 11166 RVA: 0x000B2C1A File Offset: 0x000B0E1A
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B9F RID: 11167 RVA: 0x000B2C22 File Offset: 0x000B0E22
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.Template;
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x000B2C2C File Offset: 0x000B0E2C
		public TypeSpecsFolderNodeImpl(ITreeNodeGroup treeNodeGroup, Dictionary<ITypeDefOrRef, TypeRefInfo> typeDict)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.typeDict = typeDict;
			foreach (KeyValuePair<ITypeDefOrRef, TypeRefInfo> kv in typeDict)
			{
				this.scope = kv.Key.Scope;
				if (this.scope != null)
				{
					break;
				}
			}
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x000B2CA4 File Offset: 0x000B0EA4
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			foreach (KeyValuePair<ITypeDefOrRef, TypeRefInfo> kv in this.typeDict)
			{
				ITypeDefOrRef type = kv.Key;
				TypeRefInfo typeInfo = kv.Value;
				yield return new TypeReferenceNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.TypeSpecTreeNodeGroupTypeSpecsFolder), type, typeInfo);
			}
			Dictionary<ITypeDefOrRef, TypeRefInfo>.Enumerator enumerator = default(Dictionary<ITypeDefOrRef, TypeRefInfo>.Enumerator);
			this.typeDict = null;
			yield break;
			yield break;
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x000B2CB4 File Offset: 0x000B0EB4
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, dnSpy_Resources.TreeViewTypesFolder);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteScope(output, this.scope);
			}
		}

		// Token: 0x040010D9 RID: 4313
		private Dictionary<ITypeDefOrRef, TypeRefInfo> typeDict;

		// Token: 0x040010DA RID: 4314
		private readonly IScope scope;
	}
}
