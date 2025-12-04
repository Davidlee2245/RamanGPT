using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Tabs;
using dnSpy.Contracts.ToolWindows;

namespace dnSpy.ToolWindows
{
	// Token: 0x02000015 RID: 21
	[Export(typeof(IToolWindowServiceProvider))]
	internal sealed class ToolWindowServiceProvider : IToolWindowServiceProvider
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x000043D6 File Offset: 0x000025D6
		[ImportingConstructor]
		private ToolWindowServiceProvider(ITabServiceProvider tabServiceProvider)
		{
			this.tabServiceProvider = tabServiceProvider;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000043E5 File Offset: 0x000025E5
		public IToolWindowService Create()
		{
			return new ToolWindowService(this.tabServiceProvider.Create());
		}

		// Token: 0x0400002E RID: 46
		private readonly ITabServiceProvider tabServiceProvider;
	}
}
