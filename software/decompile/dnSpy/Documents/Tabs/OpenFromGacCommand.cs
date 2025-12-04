using System;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200056F RID: 1391
	[ExportMenuItem(OwnerGuid = "DC3B8109-21BB-40E8-9999-FC6526C3DD15", Header = "res:OpenGACCommand", InputGestureText = "res:ShortCutKeyCtrlShiftO", Icon = "img:dnSpy.Images,Library", Group = "1000,636D9C45-00A9-461F-8947-E01755929A5B", Order = 10.0)]
	internal sealed class OpenFromGacCommand : MenuItemCommand
	{
		// Token: 0x06002C51 RID: 11345 RVA: 0x000B49A0 File Offset: 0x000B2BA0
		private OpenFromGacCommand() : base(OpenFromGacCommandLoader.OpenFromGac)
		{
		}
	}
}
