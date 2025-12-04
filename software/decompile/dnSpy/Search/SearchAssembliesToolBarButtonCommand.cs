using System;
using dnSpy.Contracts.ToolBars;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;

namespace dnSpy.Search
{
	// Token: 0x02000213 RID: 531
	[ExportToolBarButton(Icon = "img:dnSpy.Images,Search", Group = "8000,F8FB775B-7999-4A48-BE1C-C4314D009715", Order = 0.0)]
	internal sealed class SearchAssembliesToolBarButtonCommand : ToolBarButtonCommand
	{
		// Token: 0x060011A3 RID: 4515 RVA: 0x0004E0EB File Offset: 0x0004C2EB
		public SearchAssembliesToolBarButtonCommand() : base(SearchCommandLoader.SearchRoutedCommand)
		{
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x0004E0F8 File Offset: 0x0004C2F8
		public override string GetToolTip(IToolBarItemContext context)
		{
			return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.SearchAssembliesToolBarToolTip, dnSpy_Resources.ShortCutKeyCtrlShiftK);
		}
	}
}
