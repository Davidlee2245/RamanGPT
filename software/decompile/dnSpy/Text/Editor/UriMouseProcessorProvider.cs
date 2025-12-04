using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200016C RID: 364
	[Export(typeof(IMouseProcessorProvider))]
	[Name("Uri")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	internal sealed class UriMouseProcessorProvider : IMouseProcessorProvider
	{
		// Token: 0x06000BFC RID: 3068 RVA: 0x00037788 File Offset: 0x00035988
		[ImportingConstructor]
		private UriMouseProcessorProvider(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IMessageBoxService messageBoxService)
		{
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x000377A0 File Offset: 0x000359A0
		public IMouseProcessor GetAssociatedProcessor(IWpfTextView wpfTextView)
		{
			return wpfTextView.Properties.GetOrCreateSingletonProperty<UriMouseProcessor>(typeof(UriMouseProcessor), () => new UriMouseProcessor(wpfTextView, this.viewTagAggregatorFactoryService, this.messageBoxService));
		}

		// Token: 0x04000429 RID: 1065
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x0400042A RID: 1066
		private readonly IMessageBoxService messageBoxService;
	}
}
