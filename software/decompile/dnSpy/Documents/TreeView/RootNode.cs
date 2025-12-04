using System;
using System.Windows;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200054E RID: 1358
	internal sealed class RootNode : DocumentTreeNodeData
	{
		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06002B81 RID: 11137 RVA: 0x000B2941 File Offset: 0x000B0B41
		public override Guid Guid
		{
			get
			{
				return RootNode.guid;
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06002B82 RID: 11138 RVA: 0x000B2948 File Offset: 0x000B0B48
		public override NodePathName NodePathName
		{
			get
			{
				return new NodePathName(this.Guid, null);
			}
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x000B2956 File Offset: 0x000B0B56
		public override FilterType GetFilterType(IDocumentTreeNodeFilter filter)
		{
			return FilterType.Default;
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x000B295C File Offset: 0x000B0B5C
		protected override ImageReference GetIcon(IDotNetImageService dnImgMgr)
		{
			return default(ImageReference);
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x000B2972 File Offset: 0x000B0B72
		protected override void WriteCore(ITextColorWriter output, IDecompiler decompiler, DocumentNodeWriteOptions options)
		{
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x000B2974 File Offset: 0x000B0B74
		public override bool CanDrop(DragEventArgs e, int index)
		{
			if (!base.Context.CanDragAndDrop)
			{
				e.Effects = DragDropEffects.None;
				return false;
			}
			if (e.Data.GetDataPresent(DocumentTreeViewConstants.DATAFORMAT_COPIED_ROOT_NODES) || e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				e.Effects = DragDropEffects.Move;
				return true;
			}
			e.Effects = DragDropEffects.None;
			return false;
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x000B29CC File Offset: 0x000B0BCC
		public override void Drop(DragEventArgs e, int index)
		{
			if (!base.Context.CanDragAndDrop)
			{
				return;
			}
			int[] nodeIndexes = e.Data.GetData(DocumentTreeViewConstants.DATAFORMAT_COPIED_ROOT_NODES) as int[];
			if (nodeIndexes != null)
			{
				Action<int, int[]> dropNodes = this.DropNodes;
				if (dropNodes == null)
				{
					return;
				}
				dropNodes(index, nodeIndexes);
				return;
			}
			else
			{
				string[] filenames = e.Data.GetData(DataFormats.FileDrop) as string[];
				if (filenames == null)
				{
					return;
				}
				Action<int, string[]> dropFiles = this.DropFiles;
				if (dropFiles == null)
				{
					return;
				}
				dropFiles(index, filenames);
				return;
			}
		}

		// Token: 0x040010D2 RID: 4306
		private static readonly Guid guid = new Guid("5112F4B3-3674-43CB-A252-EE9D57A619B8");

		// Token: 0x040010D3 RID: 4307
		public Action<int, int[]> DropNodes;

		// Token: 0x040010D4 RID: 4308
		public Action<int, string[]> DropFiles;
	}
}
