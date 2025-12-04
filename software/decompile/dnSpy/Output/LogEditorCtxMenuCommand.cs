using System;
using System.Windows.Input;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Output;

namespace dnSpy.Output
{
	// Token: 0x0200023A RID: 570
	internal abstract class LogEditorCtxMenuCommand : MenuItemCommand<LogEditorCtxMenuContext>
	{
		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x0600156E RID: 5486 RVA: 0x000576BC File Offset: 0x000558BC
		protected sealed override object CachedContextKey
		{
			get
			{
				return LogEditorCtxMenuCommand.ContextKey;
			}
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x000576C4 File Offset: 0x000558C4
		protected sealed override LogEditorCtxMenuContext CreateContext(IMenuItemContext context)
		{
			if (context.CreatorObject.Guid != new Guid(MenuConstants.GUIDOBJ_LOG_TEXTEDITORCONTROL_GUID))
			{
				return null;
			}
			IOutputTextPane textPane = context.Find<IOutputTextPane>();
			if (textPane == null)
			{
				return null;
			}
			IOutputServiceInternal outputService = context.Find<IOutputServiceInternal>();
			if (outputService == null)
			{
				return null;
			}
			return new LogEditorCtxMenuContext(textPane, outputService);
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x00057711 File Offset: 0x00055911
		protected LogEditorCtxMenuCommand(ICommand realCommand) : base(realCommand)
		{
		}

		// Token: 0x04000805 RID: 2053
		private static readonly object ContextKey = new object();
	}
}
