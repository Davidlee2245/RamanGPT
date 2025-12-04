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
	// Token: 0x02000516 RID: 1302
	internal sealed class BaseTypeFolderNodeImpl : BaseTypeFolderNode
	{
		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x060029ED RID: 10733 RVA: 0x000ADD1A File Offset: 0x000ABF1A
		public override Guid Guid
		{
			get
			{
				return new Guid("5D8A8AF8-6604-4031-845F-755745DFB7A7");
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x060029EE RID: 10734 RVA: 0x000ADD26 File Offset: 0x000ABF26
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x000ADD34 File Offset: 0x000ABF34
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.FolderClosed;
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x000ADD3B File Offset: 0x000ABF3B
		protected override ImageReference? GetExpandedIcon(IDotNetImageService dnImgMgr)
		{
			return new ImageReference?(DsImages.FolderOpened);
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x060029F1 RID: 10737 RVA: 0x000ADD47 File Offset: 0x000ABF47
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x060029F2 RID: 10738 RVA: 0x000ADD4F File Offset: 0x000ABF4F
		public BaseTypeFolderNodeImpl(ITreeNodeGroup treeNodeGroup, TypeDef type)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.type = type;
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x000ADD65 File Offset: 0x000ABF65
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x000ADD73 File Offset: 0x000ABF73
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			if (this.type.BaseType != null)
			{
				yield return new BaseTypeNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.BaseTypeTreeNodeGroupBaseType), this.type.BaseType, true);
			}
			foreach (InterfaceImpl iface in this.type.Interfaces)
			{
				yield return new BaseTypeNodeImpl(base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.InterfaceBaseTypeTreeNodeGroupBaseType), iface.Interface, false);
			}
			IEnumerator<InterfaceImpl> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x000ADD83 File Offset: 0x000ABF83
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, dnSpy_Resources.BaseTypeFolder);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
			}
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x000ADDA8 File Offset: 0x000ABFA8
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return filter.GetResult(this).FilterType;
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x000ADDB6 File Offset: 0x000ABFB6
		public override void InvalidateChildren()
		{
			base.TreeNode.Children.Clear();
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x04001037 RID: 4151
		private readonly TypeDef type;
	}
}
