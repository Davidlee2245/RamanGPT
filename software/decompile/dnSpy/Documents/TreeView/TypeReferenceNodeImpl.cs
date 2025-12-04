using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000556 RID: 1366
	internal sealed class TypeReferenceNodeImpl : TypeReferenceNode
	{
		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x000B30BF File Offset: 0x000B12BF
		public override Guid Guid
		{
			get
			{
				return new Guid("CA5B076C-ECB7-4D9D-B83D-641B6B17D04D");
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06002BC4 RID: 11204 RVA: 0x000B30CB File Offset: 0x000B12CB
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, base.TypeRef.FullName);
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x000B30E3 File Offset: 0x000B12E3
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002BC6 RID: 11206 RVA: 0x000B30EC File Offset: 0x000B12EC
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			ImageReference? imageReference = this.imageReference;
			if (imageReference == null)
			{
				TypeDef td = base.TypeRef.ResolveTypeDef();
				if (td != null)
				{
					this.imageReference = new ImageReference?(dnImgMgr.GetImageReference(td));
				}
				else
				{
					this.imageReference = new ImageReference?(DsImages.Type);
				}
			}
			return this.imageReference.Value;
		}

		// Token: 0x06002BC7 RID: 11207 RVA: 0x000B3147 File Offset: 0x000B1347
		public TypeReferenceNodeImpl(ITreeNodeGroup treeNodeGroup, ITypeDefOrRef type, TypeRefInfo typeInfo) : base(type)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.typeInfo = typeInfo;
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x000B3160 File Offset: 0x000B1360
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = (this.typeInfo.TypeDict.Count != 0 || this.typeInfo.MethodDict.Count != 0 || this.typeInfo.FieldDict.Count != 0 || this.typeInfo.PropertyDict.Count != 0 || this.typeInfo.EventDict.Count != 0);
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x000B31D6 File Offset: 0x000B13D6
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			if (this.typeInfo.TypeDict.Count != 0)
			{
				yield return new TypeSpecsFolderNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.TypeSpecsFolderTreeNodeGroupTypeReference), this.typeInfo.TypeDict);
			}
			if (this.typeInfo.MethodDict.Count != 0)
			{
				yield return new MethodReferencesFolderNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.MethodReferencesFolderTreeNodeGroupTypeReference), this.typeInfo.MethodDict);
			}
			if (this.typeInfo.FieldDict.Count != 0)
			{
				yield return new FieldReferencesFolderNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.FieldReferencesFolderTreeNodeGroupTypeReference), this.typeInfo.FieldDict);
			}
			if (this.typeInfo.PropertyDict.Count != 0)
			{
				yield return new PropertyReferencesFolderNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.PropertyReferencesFolderTreeNodeGroupTypeReference), this.typeInfo.PropertyDict);
			}
			if (this.typeInfo.EventDict.Count != 0)
			{
				yield return new EventReferencesFolderNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.EventReferencesFolderTreeNodeGroupTypeReference), this.typeInfo.EventDict);
			}
			this.typeInfo = null;
			yield break;
		}

		// Token: 0x06002BCA RID: 11210 RVA: 0x000B31E8 File Offset: 0x000B13E8
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				base.WriteMemberRef(output, decompiler, base.TypeRef);
				output.WriteLine<ITextColorWriter>();
				base.WriteScope(output, base.TypeRef.Scope);
				return;
			}
			default(NodeFormatter).Write(output, decompiler, base.TypeRef, base.GetShowToken(options));
		}

		// Token: 0x040010E8 RID: 4328
		private ImageReference? imageReference;

		// Token: 0x040010E9 RID: 4329
		private TypeRefInfo typeInfo;
	}
}
