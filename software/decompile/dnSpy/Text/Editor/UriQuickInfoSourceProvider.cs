using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200016E RID: 366
	[Export(typeof(IQuickInfoSourceProvider))]
	[Name("dnSpy-Uri")]
	[ContentType("text")]
	internal sealed class UriQuickInfoSourceProvider : IQuickInfoSourceProvider
	{
		// Token: 0x06000C0B RID: 3083 RVA: 0x00037AA6 File Offset: 0x00035CA6
		[ImportingConstructor]
		private UriQuickInfoSourceProvider(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService)
		{
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00037AB8 File Offset: 0x00035CB8
		public IQuickInfoSource TryCreateQuickInfoSource(ITextBuffer textBuffer)
		{
			IWpfTextView textView = UriWpfTextViewCreationListener.TryGetTextView(textBuffer);
			if (textView == null)
			{
				return null;
			}
			return new UriQuickInfoSource(textView, this.viewTagAggregatorFactoryService);
		}

		// Token: 0x04000432 RID: 1074
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;
	}
}
