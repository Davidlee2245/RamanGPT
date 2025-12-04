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
	// Token: 0x02000517 RID: 1303
	internal sealed class BaseTypeNodeImpl : BaseTypeNode
	{
		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x060029F8 RID: 10744 RVA: 0x000ADDD4 File Offset: 0x000ABFD4
		public override Guid Guid
		{
			get
			{
				return new Guid("BB9DCFC7-3527-410A-A4DA-E12FDCAC351C");
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x060029F9 RID: 10745 RVA: 0x000ADDE0 File Offset: 0x000ABFE0
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, this.TypeDefOrRef.FullName);
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x060029FA RID: 10746 RVA: 0x000ADDF8 File Offset: 0x000ABFF8
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x060029FB RID: 10747 RVA: 0x000ADE00 File Offset: 0x000AC000
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			TypeDef td = this.TryGetTypeDef();
			if (td != null)
			{
				return dnImgMgr.GetImageReference(td);
			}
			if (!this.isBaseType)
			{
				return DsImages.InterfacePublic;
			}
			return DsImages.ClassPublic;
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x000ADE32 File Offset: 0x000AC032
		private ITypeDefOrRef TryGetTypeDefOrRef()
		{
			return (ITypeDefOrRef)this.weakRefTypeDefOrRef.Target;
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x060029FD RID: 10749 RVA: 0x000ADE44 File Offset: 0x000AC044
		public override ITypeDefOrRef TypeDefOrRef
		{
			get
			{
				return this.TryGetTypeDefOrRef() ?? new TypeRefUser(new ModuleDefUser("???"), "???");
			}
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000ADE70 File Offset: 0x000AC070
		private TypeDef TryGetTypeDef()
		{
			TypeDef td = (TypeDef)this.weakRefResolvedTypeDef.Target;
			if (td != null)
			{
				return td;
			}
			td = this.TryGetTypeDefOrRef().ResolveTypeDef();
			if (td != null)
			{
				this.weakRefResolvedTypeDef = new WeakReference(td);
			}
			return td;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x000ADEAF File Offset: 0x000AC0AF
		public BaseTypeNodeImpl(ITreeNodeGroup treeNodeGroup, ITypeDefOrRef typeDefOrRef, bool isBaseType)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.isBaseType = isBaseType;
			this.weakRefTypeDefOrRef = new WeakReference(typeDefOrRef);
			this.weakRefResolvedTypeDef = new WeakReference(null);
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x000ADEDD File Offset: 0x000AC0DD
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x000ADEEC File Offset: 0x000AC0EC
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			ITypeDefOrRef tdr = this.TryGetTypeDefOrRef();
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				if (tdr == null)
				{
					output.Write(BoxedTextColor.Error, "???");
				}
				else
				{
					base.WriteMemberRef(output, decompiler, tdr);
				}
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
				return;
			}
			if (tdr == null)
			{
				output.Write(BoxedTextColor.Error, "???");
				return;
			}
			default(NodeFormatter).Write(output, decompiler, tdr, base.GetShowToken(options));
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x000ADF5E File Offset: 0x000AC15E
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			TypeDef td = this.TryGetTypeDef();
			if (td == null)
			{
				yield break;
			}
			if (td.BaseType != null)
			{
				yield return new BaseTypeNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.BaseTypeTreeNodeGroupBaseType), td.BaseType, true);
			}
			foreach (InterfaceImpl iface in td.Interfaces)
			{
				yield return new BaseTypeNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.InterfaceBaseTypeTreeNodeGroupBaseType), iface.Interface, false);
			}
			IEnumerator<InterfaceImpl> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x000ADF6E File Offset: 0x000AC16E
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return filter.GetResult(this).FilterType;
		}

		// Token: 0x04001039 RID: 4153
		private readonly bool isBaseType;

		// Token: 0x0400103A RID: 4154
		private WeakReference weakRefResolvedTypeDef;

		// Token: 0x0400103B RID: 4155
		private readonly WeakReference weakRefTypeDefOrRef;
	}
}
