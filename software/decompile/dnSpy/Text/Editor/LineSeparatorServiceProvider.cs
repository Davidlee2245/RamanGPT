using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000127 RID: 295
	[Export(typeof(ILineSeparatorServiceProvider))]
	internal sealed class LineSeparatorServiceProvider : ILineSeparatorServiceProvider
	{
		// Token: 0x0600097C RID: 2428 RVA: 0x0002B0C6 File Offset: 0x000292C6
		[ImportingConstructor]
		private LineSeparatorServiceProvider(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IEditorFormatMapService editorFormatMapService)
		{
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.editorFormatMapService = editorFormatMapService;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0002B0DC File Offset: 0x000292DC
		public void InstallLineSeparatorService(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			wpfTextView.Properties.GetOrCreateSingletonProperty<LineSeparatorService>(typeof(LineSeparatorService), () => new LineSeparatorService(wpfTextView, this.viewTagAggregatorFactoryService, this.editorFormatMapService));
		}

		// Token: 0x04000324 RID: 804
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x04000325 RID: 805
		private readonly IEditorFormatMapService editorFormatMapService;
	}
}
