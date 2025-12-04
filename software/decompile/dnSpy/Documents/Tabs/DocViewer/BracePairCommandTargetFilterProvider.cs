using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005F2 RID: 1522
	[ExportCommandTargetFilterProvider(46900.0)]
	internal sealed class BracePairCommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x06002EF9 RID: 12025 RVA: 0x000BE074 File Offset: 0x000BC274
		[ImportingConstructor]
		private BracePairCommandTargetFilterProvider(Lazy<IBracePairServiceProvider> bracePairServiceProvider)
		{
			this.bracePairServiceProvider = bracePairServiceProvider;
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x000BE084 File Offset: 0x000BC284
		public ICommandTargetFilter Create(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("dnSpy-DocumentViewer"))
			{
				return null;
			}
			return new BracePairCommandTargetFilter(textView, this.bracePairServiceProvider.Value.GetBracePairService(textView));
		}

		// Token: 0x040011FB RID: 4603
		private readonly Lazy<IBracePairServiceProvider> bracePairServiceProvider;
	}
}
