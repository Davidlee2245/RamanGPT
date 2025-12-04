using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000B5 RID: 181
	[Export(typeof(ITextAndAdornmentSequencerFactoryService))]
	internal sealed class TextAndAdornmentSequencerFactoryService : ITextAndAdornmentSequencerFactoryService
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x0001DF01 File Offset: 0x0001C101
		[ImportingConstructor]
		private TextAndAdornmentSequencerFactoryService(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService)
		{
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0001DF10 File Offset: 0x0001C110
		public ITextAndAdornmentSequencer Create(ITextView view)
		{
			if (view == null)
			{
				throw new ArgumentNullException("view");
			}
			return view.Properties.GetOrCreateSingletonProperty<TextAndAdornmentSequencer>(typeof(ITextAndAdornmentSequencer), () => new TextAndAdornmentSequencer(view, this.viewTagAggregatorFactoryService.CreateTagAggregator<SpaceNegotiatingAdornmentTag>(view)));
		}

		// Token: 0x04000216 RID: 534
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;
	}
}
