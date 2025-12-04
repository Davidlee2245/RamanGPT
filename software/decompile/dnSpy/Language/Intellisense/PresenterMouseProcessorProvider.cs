using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002ED RID: 749
	[Export(typeof(IMouseProcessorProvider))]
	[Name("IntellisensePresenter")]
	[ContentType("any")]
	[TextViewRole("INTERACTIVE")]
	internal sealed class PresenterMouseProcessorProvider : IMouseProcessorProvider
	{
		// Token: 0x060019A8 RID: 6568 RVA: 0x00065514 File Offset: 0x00063714
		[ImportingConstructor]
		private PresenterMouseProcessorProvider(IIntellisenseSessionStackMapService intellisenseSessionStackMapService)
		{
			this.intellisenseSessionStackMapService = intellisenseSessionStackMapService;
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x00065524 File Offset: 0x00063724
		public IMouseProcessor GetAssociatedProcessor(IWpfTextView wpfTextView)
		{
			return wpfTextView.Properties.GetOrCreateSingletonProperty<PresenterMouseProcessor>(typeof(PresenterMouseProcessor), () => new PresenterMouseProcessor(this.intellisenseSessionStackMapService.GetStackForTextView(wpfTextView)));
		}

		// Token: 0x040009A8 RID: 2472
		private readonly IIntellisenseSessionStackMapService intellisenseSessionStackMapService;
	}
}
