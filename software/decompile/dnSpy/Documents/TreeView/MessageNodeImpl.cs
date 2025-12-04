using System;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000545 RID: 1349
	internal sealed class MessageNodeImpl : MessageNode
	{
		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x06002B37 RID: 11063 RVA: 0x000B21B4 File Offset: 0x000B03B4
		public override Guid Guid { get; }

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x06002B38 RID: 11064 RVA: 0x000B21BC File Offset: 0x000B03BC
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x000B21CA File Offset: 0x000B03CA
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return this.imgRef;
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06002B3A RID: 11066 RVA: 0x000B21D2 File Offset: 0x000B03D2
		public override string Message { get; }

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06002B3B RID: 11067 RVA: 0x000B21DA File Offset: 0x000B03DA
		public override ITreeNodeGroup TreeNodeGroup { get; }

		// Token: 0x06002B3C RID: 11068 RVA: 0x000B21E2 File Offset: 0x000B03E2
		public MessageNodeImpl(ITreeNodeGroup treeNodeGroup, Guid guid, ImageReference imgRef, string msg)
		{
			this.TreeNodeGroup = treeNodeGroup;
			this.Guid = guid;
			this.imgRef = imgRef;
			this.Message = msg;
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x000B2207 File Offset: 0x000B0407
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
			output.Write(BoxedTextColor.Text, this.Message);
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x000B221A File Offset: 0x000B041A
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return filter.GetResultOther(this).FilterType;
		}

		// Token: 0x040010C8 RID: 4296
		private readonly ImageReference imgRef;
	}
}
