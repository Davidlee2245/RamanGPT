using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006F5 RID: 1781
	[ExportMenuItem(Header = "res:EditLabelsCommand", Group = "2000,12AFA15C-7D72-41FB-A65C-92367D8091A2", Order = 10.0)]
	internal sealed class EditLabelsBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x0600364B RID: 13899 RVA: 0x000D6664 File Offset: 0x000D4864
		[ImportingConstructor]
		private EditLabelsBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x000D666D File Offset: 0x000D486D
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.EditLabels();
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x000D667A File Offset: 0x000D487A
		public override bool IsEnabled(BookmarksCtxMenuContext context)
		{
			return context.Operations.CanEditLabels;
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x000D6687 File Offset: 0x000D4887
		public override string GetInputGestureText(BookmarksCtxMenuContext context)
		{
			return string.Format(dnSpy_Resources.ShortCutKeyCtrl_DIGIT, "2");
		}
	}
}
