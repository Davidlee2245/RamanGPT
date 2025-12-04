using System;
using dnSpy.Contracts.Command;

namespace dnSpy.Bookmarks.TextEditor.DocViewer
{
	// Token: 0x02000718 RID: 1816
	internal sealed class DocumentViewerCommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x060036FB RID: 14075 RVA: 0x000D7CE9 File Offset: 0x000D5EE9
		public DocumentViewerCommandTargetFilter(DocumentViewerBookmarksOperations documentViewerBookmarksOperations)
		{
			this.documentViewerBookmarksOperations = documentViewerBookmarksOperations;
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x000D7CF8 File Offset: 0x000D5EF8
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (!(group == CommandConstants.BookmarkGroup))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (cmdId <= 11)
			{
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x000D7D20 File Offset: 0x000D5F20
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x000D7D3C File Offset: 0x000D5F3C
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			if (!(group == CommandConstants.BookmarkGroup))
			{
				return CommandTargetStatus.NotHandled;
			}
			switch (cmdId)
			{
			case 0:
				this.documentViewerBookmarksOperations.ShowBookmarkWindow();
				return CommandTargetStatus.Handled;
			case 1:
				this.documentViewerBookmarksOperations.ClearAllBookmarksInDocument();
				return CommandTargetStatus.Handled;
			case 2:
				this.documentViewerBookmarksOperations.ClearBookmarks();
				return CommandTargetStatus.Handled;
			case 3:
				this.documentViewerBookmarksOperations.EnableAllBookmarks();
				return CommandTargetStatus.Handled;
			case 4:
				this.documentViewerBookmarksOperations.EnableBookmark();
				return CommandTargetStatus.Handled;
			case 5:
				this.documentViewerBookmarksOperations.ToggleBookmark();
				return CommandTargetStatus.Handled;
			case 6:
				this.documentViewerBookmarksOperations.SelectNextBookmark();
				return CommandTargetStatus.Handled;
			case 7:
				this.documentViewerBookmarksOperations.SelectPreviousBookmark();
				return CommandTargetStatus.Handled;
			case 8:
				this.documentViewerBookmarksOperations.SelectNextBookmarkInDocument();
				return CommandTargetStatus.Handled;
			case 9:
				this.documentViewerBookmarksOperations.SelectPreviousBookmarkInDocument();
				return CommandTargetStatus.Handled;
			case 10:
				this.documentViewerBookmarksOperations.SelectNextBookmarkWithSameLabel();
				return CommandTargetStatus.Handled;
			case 11:
				this.documentViewerBookmarksOperations.SelectPreviousBookmarkWithSameLabel();
				return CommandTargetStatus.Handled;
			default:
				return CommandTargetStatus.NotHandled;
			}
		}

		// Token: 0x060036FF RID: 14079 RVA: 0x000D7E35 File Offset: 0x000D6035
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x06003700 RID: 14080 RVA: 0x000D7E37 File Offset: 0x000D6037
		public void Dispose()
		{
		}

		// Token: 0x0400151E RID: 5406
		private readonly DocumentViewerBookmarksOperations documentViewerBookmarksOperations;
	}
}
