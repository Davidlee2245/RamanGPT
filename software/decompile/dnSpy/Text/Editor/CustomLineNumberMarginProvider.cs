using System;
using System.ComponentModel.Composition;
using dnSpy.Text.Formatting;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000CE RID: 206
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("LeftSelection")]
	[Name("dnSpy-CustomLineNumber")]
	[ContentType("text")]
	[TextViewRole("dnSpy-CustomLineNumberMargin")]
	[Order(Before = "Spacer")]
	internal sealed class CustomLineNumberMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x0600076A RID: 1898 RVA: 0x00022008 File Offset: 0x00020208
		[ImportingConstructor]
		private CustomLineNumberMarginProvider(IClassificationFormatMapService classificationFormatMapService, ITextFormatterProvider textFormatterProvider)
		{
			this.classificationFormatMapService = classificationFormatMapService;
			this.textFormatterProvider = textFormatterProvider;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0002201E File Offset: 0x0002021E
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new CustomLineNumberMarginImpl(wpfTextViewHost, this.classificationFormatMapService, this.textFormatterProvider);
		}

		// Token: 0x04000282 RID: 642
		private readonly IClassificationFormatMapService classificationFormatMapService;

		// Token: 0x04000283 RID: 643
		private readonly ITextFormatterProvider textFormatterProvider;
	}
}
