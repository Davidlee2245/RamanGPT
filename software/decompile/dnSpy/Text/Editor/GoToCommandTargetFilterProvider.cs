using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000101 RID: 257
	[ExportCommandTargetFilterProvider(49999.0)]
	internal sealed class GoToCommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x060008BB RID: 2235 RVA: 0x000286C0 File Offset: 0x000268C0
		[ImportingConstructor]
		private GoToCommandTargetFilterProvider(IMessageBoxService messageBoxService)
		{
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x000286D0 File Offset: 0x000268D0
		public ICommandTargetFilter Create(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null)
			{
				return null;
			}
			return new GoToCommandTargetFilter(textView, this.messageBoxService);
		}

		// Token: 0x040002E6 RID: 742
		private readonly IMessageBoxService messageBoxService;
	}
}
