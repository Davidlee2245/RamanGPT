using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000114 RID: 276
	[Export(typeof(IIntraTextAdornmentServiceProvider))]
	internal sealed class IntraTextAdornmentServiceProvider : IIntraTextAdornmentServiceProvider
	{
		// Token: 0x06000904 RID: 2308 RVA: 0x000291D8 File Offset: 0x000273D8
		[ImportingConstructor]
		private IntraTextAdornmentServiceProvider(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService)
		{
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x000291E8 File Offset: 0x000273E8
		public IIntraTextAdornmentService Get(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			return wpfTextView.Properties.GetOrCreateSingletonProperty<IntraTextAdornmentService>(typeof(IntraTextAdornmentService), () => new IntraTextAdornmentService(wpfTextView, this.viewTagAggregatorFactoryService));
		}

		// Token: 0x040002F9 RID: 761
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;
	}
}
