using System;
using System.Windows;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;
using dnSpy.Properties;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006E9 RID: 1769
	internal sealed class BookmarksToolWindowContent : ToolWindowContent, IFocusable
	{
		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x060035C1 RID: 13761 RVA: 0x000D4DB2 File Offset: 0x000D2FB2
		public override IInputElement FocusedElement
		{
			get
			{
				return this.bookmarksContent.Value.FocusedElement;
			}
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x060035C2 RID: 13762 RVA: 0x000D4DC4 File Offset: 0x000D2FC4
		public override FrameworkElement ZoomElement
		{
			get
			{
				return this.bookmarksContent.Value.ZoomElement;
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x060035C3 RID: 13763 RVA: 0x000D4DD6 File Offset: 0x000D2FD6
		public override Guid Guid
		{
			get
			{
				return BookmarksToolWindowContent.THE_GUID;
			}
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x060035C4 RID: 13764 RVA: 0x000D4DDD File Offset: 0x000D2FDD
		public override string Title
		{
			get
			{
				return dnSpy_Resources.Window_Bookmarks;
			}
		}

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x060035C5 RID: 13765 RVA: 0x000D4DE4 File Offset: 0x000D2FE4
		public override object UIObject
		{
			get
			{
				return this.bookmarksContent.Value.UIObject;
			}
		}

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x060035C6 RID: 13766 RVA: 0x000D4DF6 File Offset: 0x000D2FF6
		public bool CanFocus
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060035C7 RID: 13767 RVA: 0x000D4DF9 File Offset: 0x000D2FF9
		public BookmarksToolWindowContent(Lazy<IBookmarksContent> bookmarksContent)
		{
			this.bookmarksContent = bookmarksContent;
		}

		// Token: 0x060035C8 RID: 13768 RVA: 0x000D4E08 File Offset: 0x000D3008
		public override void OnVisibilityChanged(ToolWindowContentVisibilityEvent visEvent)
		{
			switch (visEvent)
			{
			case ToolWindowContentVisibilityEvent.Added:
				this.bookmarksContent.Value.OnShow();
				return;
			case ToolWindowContentVisibilityEvent.Removed:
				this.bookmarksContent.Value.OnClose();
				return;
			case ToolWindowContentVisibilityEvent.Visible:
				this.bookmarksContent.Value.OnVisible();
				return;
			case ToolWindowContentVisibilityEvent.Hidden:
				this.bookmarksContent.Value.OnHidden();
				return;
			default:
				return;
			}
		}

		// Token: 0x060035C9 RID: 13769 RVA: 0x000D4E6F File Offset: 0x000D306F
		public void Focus()
		{
			this.bookmarksContent.Value.Focus();
		}

		// Token: 0x040014BF RID: 5311
		public static readonly Guid THE_GUID = new Guid("A13FFEAD-9F74-4456-9204-034EDBDE3244");

		// Token: 0x040014C0 RID: 5312
		public const AppToolWindowLocation DEFAULT_LOCATION = AppToolWindowLocation.DefaultHorizontal;

		// Token: 0x040014C1 RID: 5313
		private readonly Lazy<IBookmarksContent> bookmarksContent;
	}
}
