using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Text.Formatting;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000122 RID: 290
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("LeftSelection")]
	[Name("LineNumber")]
	[ContentType("text")]
	[TextViewRole("DOCUMENT")]
	[TextViewRole("dnSpy-CanHaveLineNumberMargin")]
	[Order(Before = "Spacer")]
	internal sealed class LineNumberMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x0600094F RID: 2383 RVA: 0x0002A642 File Offset: 0x00028842
		[ImportingConstructor]
		private LineNumberMarginProvider(IClassificationFormatMapService classificationFormatMapService, IThemeClassificationTypeService themeClassificationTypeService, ITextFormatterProvider textFormatterProvider)
		{
			this.classificationFormatMapService = classificationFormatMapService;
			this.themeClassificationTypeService = themeClassificationTypeService;
			this.textFormatterProvider = textFormatterProvider;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0002A65F File Offset: 0x0002885F
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			if (wpfTextViewHost.TextView.Roles.Contains("dnSpy-CustomLineNumberMargin"))
			{
				return null;
			}
			return new LineNumberMargin(wpfTextViewHost, this.classificationFormatMapService, this.themeClassificationTypeService, this.textFormatterProvider);
		}

		// Token: 0x04000312 RID: 786
		private readonly IClassificationFormatMapService classificationFormatMapService;

		// Token: 0x04000313 RID: 787
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x04000314 RID: 788
		private readonly ITextFormatterProvider textFormatterProvider;
	}
}
