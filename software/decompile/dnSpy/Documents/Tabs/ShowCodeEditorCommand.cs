using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000578 RID: 1400
	[ExportMenuItem(OwnerGuid = "235BDFD8-A065-4E89-B041-C40A90526AF9", Header = "res:ShowCodeCommand", InputGestureText = "res:ShowCodeKey", Icon = "img:dnSpy.Images,MarkupTag", Group = "1000,599D070A-521E-4A1B-80DB-62C9B0AB48FA", Order = 0.0)]
	internal sealed class ShowCodeEditorCommand : MenuItemCommand
	{
		// Token: 0x06002C6D RID: 11373 RVA: 0x000B4DC7 File Offset: 0x000B2FC7
		private ShowCodeEditorCommand() : base(ShowCodeEditorCommandLoader.ShowCodeEditorRoutedCommand)
		{
		}
	}
}
