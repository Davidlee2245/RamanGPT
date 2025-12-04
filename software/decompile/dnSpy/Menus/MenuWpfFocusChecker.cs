using System;
using System.ComponentModel.Composition;
using System.Windows.Input;
using dnSpy.Contracts.Controls;

namespace dnSpy.Menus
{
	// Token: 0x0200026E RID: 622
	[Export(typeof(IWpfFocusChecker))]
	internal sealed class MenuWpfFocusChecker : IWpfFocusChecker
	{
		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06001675 RID: 5749 RVA: 0x00059567 File Offset: 0x00057767
		public bool CanFocus
		{
			get
			{
				return !InputManager.Current.IsInMenuMode;
			}
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x00059576 File Offset: 0x00057776
		[ImportingConstructor]
		private MenuWpfFocusChecker(MenuService menuService)
		{
			this.menuService = menuService;
		}

		// Token: 0x04000852 RID: 2130
		private readonly MenuService menuService;
	}
}
