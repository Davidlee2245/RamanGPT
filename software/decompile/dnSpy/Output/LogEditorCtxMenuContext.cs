using System;
using dnSpy.Contracts.Output;

namespace dnSpy.Output
{
	// Token: 0x02000239 RID: 569
	internal sealed class LogEditorCtxMenuContext
	{
		// Token: 0x0600156D RID: 5485 RVA: 0x000576A6 File Offset: 0x000558A6
		public LogEditorCtxMenuContext(IOutputTextPane pane, IOutputServiceInternal outputService)
		{
			this.TextPane = pane;
			this.Owner = outputService;
		}

		// Token: 0x04000803 RID: 2051
		public readonly IOutputTextPane TextPane;

		// Token: 0x04000804 RID: 2052
		public readonly IOutputServiceInternal Owner;
	}
}
