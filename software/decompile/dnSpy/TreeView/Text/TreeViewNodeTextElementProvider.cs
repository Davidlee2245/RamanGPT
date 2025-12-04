using System;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.TreeView.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.TreeView.Text
{
	// Token: 0x02000010 RID: 16
	[Export(typeof(ITreeViewNodeTextElementProvider))]
	internal sealed class TreeViewNodeTextElementProvider : ITreeViewNodeTextElementProvider
	{
		// Token: 0x0600007F RID: 127 RVA: 0x000035D8 File Offset: 0x000017D8
		[ImportingConstructor]
		private TreeViewNodeTextElementProvider(ITextElementProvider textElementProvider, IClassificationFormatMapService classificationFormatMapService)
		{
			this.textElementProvider = textElementProvider;
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap("UIMisc");
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000035F8 File Offset: 0x000017F8
		public FrameworkElement CreateTextElement(TreeViewNodeClassifierContext context, string contentType, TextElementFlags flags)
		{
			return this.textElementProvider.CreateTextElement(this.classificationFormatMap, context, contentType, flags);
		}

		// Token: 0x0400001B RID: 27
		private readonly ITextElementProvider textElementProvider;

		// Token: 0x0400001C RID: 28
		private readonly IClassificationFormatMap classificationFormatMap;
	}
}
