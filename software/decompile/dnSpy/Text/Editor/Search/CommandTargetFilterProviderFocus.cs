using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x0200018A RID: 394
	[ExportCommandTargetFilterProvider(-950000.0)]
	internal sealed class CommandTargetFilterProviderFocus : ICommandTargetFilterProvider
	{
		// Token: 0x06000D4C RID: 3404 RVA: 0x0003D12A File Offset: 0x0003B32A
		[ImportingConstructor]
		private CommandTargetFilterProviderFocus(Lazy<ISearchServiceProvider> searchServiceProvider)
		{
			this.searchServiceProvider = searchServiceProvider;
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0003D13C File Offset: 0x0003B33C
		public ICommandTargetFilter Create(object target)
		{
			IWpfTextView textView = target as IWpfTextView;
			if (textView == null || !textView.Roles.Contains("INTERACTIVE"))
			{
				return null;
			}
			return new CommandTargetFilterFocus(this.searchServiceProvider.Value, textView);
		}

		// Token: 0x040004A6 RID: 1190
		private readonly Lazy<ISearchServiceProvider> searchServiceProvider;
	}
}
