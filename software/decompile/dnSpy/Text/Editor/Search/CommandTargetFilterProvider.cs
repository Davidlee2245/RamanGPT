using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x02000189 RID: 393
	[ExportCommandTargetFilterProvider(49000.0)]
	internal sealed class CommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x06000D4A RID: 3402 RVA: 0x0003D0D8 File Offset: 0x0003B2D8
		[ImportingConstructor]
		private CommandTargetFilterProvider(Lazy<ISearchServiceProvider> searchServiceProvider)
		{
			this.searchServiceProvider = searchServiceProvider;
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0003D0E8 File Offset: 0x0003B2E8
		public ICommandTargetFilter Create(object target)
		{
			IWpfTextView textView = target as IWpfTextView;
			if (textView == null || !textView.Roles.Contains("INTERACTIVE"))
			{
				return null;
			}
			return new CommandTargetFilter(this.searchServiceProvider.Value, textView);
		}

		// Token: 0x040004A5 RID: 1189
		private readonly Lazy<ISearchServiceProvider> searchServiceProvider;
	}
}
