using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Text.Formatting;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000152 RID: 338
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("LeftSelection")]
	[Name("Spacer")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	[Order(After = "LineNumber")]
	[Order(After = "dnSpy-CustomLineNumber")]
	internal sealed class SpacerMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x06000AFD RID: 2813 RVA: 0x0003309A File Offset: 0x0003129A
		[ImportingConstructor]
		private SpacerMarginProvider(IClassificationFormatMapService classificationFormatMapService, IThemeClassificationTypeService themeClassificationTypeService, ITextFormatterProvider textFormatterProvider)
		{
			this.classificationFormatMapService = classificationFormatMapService;
			this.themeClassificationTypeService = themeClassificationTypeService;
			this.textFormatterProvider = textFormatterProvider;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x000330B7 File Offset: 0x000312B7
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new SpacerMargin(wpfTextViewHost);
		}

		// Token: 0x040003BD RID: 957
		private readonly IClassificationFormatMapService classificationFormatMapService;

		// Token: 0x040003BE RID: 958
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x040003BF RID: 959
		private readonly ITextFormatterProvider textFormatterProvider;
	}
}
