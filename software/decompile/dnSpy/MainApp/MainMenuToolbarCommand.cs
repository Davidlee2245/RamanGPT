using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolBars;

namespace dnSpy.MainApp
{
	// Token: 0x020002BA RID: 698
	[ExportToolBarObject(OwnerGuid = "DCDABF16-B5AF-484F-92FD-E852918BF367", Group = "0,03D902EE-D1E3-4F5E-B05C-982F6B3438B3", Order = 0.0)]
	internal sealed class MainMenuToolbarCommand : ToolBarObjectBase
	{
		// Token: 0x06001821 RID: 6177 RVA: 0x0006035B File Offset: 0x0005E55B
		[ImportingConstructor]
		private MainMenuToolbarCommand(IMenuService menuService)
		{
			this.menuService = menuService;
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x0006036A File Offset: 0x0005E56A
		public override object GetUIObject(IToolBarItemContext context, IInputElement commandTarget)
		{
			if (this.menu == null)
			{
				this.menu = this.menuService.CreateMenu(new Guid("3D87660F-DA21-48B9-9022-C76F0E588E1F"), commandTarget);
			}
			return this.menu;
		}

		// Token: 0x0400091A RID: 2330
		private readonly IMenuService menuService;

		// Token: 0x0400091B RID: 2331
		private Menu menu;
	}
}
