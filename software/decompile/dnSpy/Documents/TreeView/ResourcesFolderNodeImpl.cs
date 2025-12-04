using System;
using System.Collections.Generic;
using dnlib.DotNet;
using dnlib.Utils;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200054D RID: 1357
	internal sealed class ResourcesFolderNodeImpl : ResourcesFolderNode
	{
		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06002B77 RID: 11127 RVA: 0x000B288B File Offset: 0x000B0A8B
		public override Guid Guid
		{
			get
			{
				return new Guid("1DD75445-9DED-482F-B6EB-4FD13E4A2197");
			}
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x000B2897 File Offset: 0x000B0A97
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return DsImages.FolderClosed;
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x000B289E File Offset: 0x000B0A9E
		protected override ImageReference? GetExpandedIcon(IDotNetImageService dnImgMgr)
		{
			return new ImageReference?(DsImages.FolderOpened);
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06002B7A RID: 11130 RVA: 0x000B28AA File Offset: 0x000B0AAA
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x000B28B8 File Offset: 0x000B0AB8
		public override void Initialize()
		{
			base.TreeNode.LazyLoading = true;
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06002B7C RID: 11132 RVA: 0x000B28C6 File Offset: 0x000B0AC6
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B7D RID: 11133 RVA: 0x000B28CE File Offset: 0x000B0ACE
		public ResourcesFolderNodeImpl(ITreeNodeGroup treeNodeGroup, ModuleDef module)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.module = module;
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x000B28E4 File Offset: 0x000B0AE4
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, dnSpy_Resources.ResourcesFolder);
			if ((options & DocumentNodeWriteOptions.ToolTip) != DocumentNodeWriteOptions.None)
			{
				output.WriteLine<ITextColorWriter>();
				base.WriteFilename(output);
			}
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000B2909 File Offset: 0x000B0B09
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			ITreeNodeGroup treeNodeGroup = base.Context.DocumentTreeView.DocumentTreeNodeGroups.GetGroup(DocumentTreeNodeGroupType.ResourceTreeNodeGroup);
			foreach (Resource resource in this.module.Resources)
			{
				yield return base.Context.ResourceNodeFactory.Create(this.module, resource, treeNodeGroup);
			}
			LazyList<Resource>.Enumerator enumerator = default(LazyList<Resource>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x000B291C File Offset: 0x000B0B1C
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			DocumentTreeNodeFilterResult res = filter.GetResult(this);
			if (res.FilterType != FilterType.Default)
			{
				return res.FilterType;
			}
			return FilterType.CheckChildren;
		}

		// Token: 0x040010D1 RID: 4305
		private readonly ModuleDef module;
	}
}
