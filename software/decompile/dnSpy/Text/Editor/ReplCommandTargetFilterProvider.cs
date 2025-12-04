using System;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200013E RID: 318
	[ExportCommandTargetFilterProvider(47000.0)]
	internal sealed class ReplCommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x06000A38 RID: 2616 RVA: 0x0002FD04 File Offset: 0x0002DF04
		public ICommandTargetFilter Create(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("dnSpy-ReplEditor"))
			{
				return null;
			}
			return new ReplCommandTargetFilter(textView);
		}
	}
}
