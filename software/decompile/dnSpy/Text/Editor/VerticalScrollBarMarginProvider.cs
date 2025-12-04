using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000174 RID: 372
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("VerticalScrollBarContainer")]
	[Name("VerticalScrollBar")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	internal sealed class VerticalScrollBarMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x06000C20 RID: 3104 RVA: 0x00037E75 File Offset: 0x00036075
		[ImportingConstructor]
		private VerticalScrollBarMarginProvider(IScrollMapFactoryService scrollMapFactoryService)
		{
			this.scrollMapFactoryService = scrollMapFactoryService;
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00037E84 File Offset: 0x00036084
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new VerticalScrollBarMargin(this.scrollMapFactoryService, wpfTextViewHost);
		}

		// Token: 0x0400043B RID: 1083
		private readonly IScrollMapFactoryService scrollMapFactoryService;
	}
}
