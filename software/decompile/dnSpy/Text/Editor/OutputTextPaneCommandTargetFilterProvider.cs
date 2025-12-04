using System;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000136 RID: 310
	[ExportCommandTargetFilterProvider(47000.0)]
	internal sealed class OutputTextPaneCommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x060009F6 RID: 2550 RVA: 0x0002DDF0 File Offset: 0x0002BFF0
		public ICommandTargetFilter Create(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("dnSpy-OutputTextPane"))
			{
				return null;
			}
			return new OutputTextPaneCommandTargetFilter(textView);
		}
	}
}
