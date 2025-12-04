using System;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.ToolBars;
using dnSpy.Controls;

namespace dnSpy.MainApp
{
	// Token: 0x0200027F RID: 639
	[Export]
	internal sealed class AppToolBar : IStackedContentChild
	{
		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060016FC RID: 5884 RVA: 0x0005C830 File Offset: 0x0005AA30
		public object UIObject
		{
			get
			{
				return this.toolBar;
			}
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x0005C838 File Offset: 0x0005AA38
		[ImportingConstructor]
		public AppToolBar(IToolBarService toolBarService)
		{
			this.toolBarService = toolBarService;
			this.toolBar = new ToolBar();
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x0005C852 File Offset: 0x0005AA52
		internal void Initialize(MetroWindow window)
		{
			this.toolBarService.InitializeToolBar(this.toolBar, new Guid("DCDABF16-B5AF-484F-92FD-E852918BF367"), window);
		}

		// Token: 0x0400089D RID: 2205
		private readonly ToolBar toolBar;

		// Token: 0x0400089E RID: 2206
		private readonly IToolBarService toolBarService;
	}
}
