using System;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.MVVM;

namespace dnSpy.MVVM
{
	// Token: 0x02000262 RID: 610
	[Export(typeof(IInitializeDataTemplate))]
	internal sealed class InitializeDataTemplateContextMenu : IInitializeDataTemplate
	{
		// Token: 0x06001653 RID: 5715 RVA: 0x00058F33 File Offset: 0x00057133
		[ImportingConstructor]
		private InitializeDataTemplateContextMenu(IMenuService menuService)
		{
			this.menuService = menuService;
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00058F44 File Offset: 0x00057144
		public void Initialize(DependencyObject d)
		{
			FrameworkElement fwe = d as FrameworkElement;
			if (fwe == null)
			{
				return;
			}
			this.menuService.InitializeContextMenu(fwe, MenuConstants.GUIDOBJ_UNKNOWN_GUID, null, null, null);
		}

		// Token: 0x0400083C RID: 2108
		private readonly IMenuService menuService;
	}
}
