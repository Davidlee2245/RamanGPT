using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Text.Formatting;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000469 RID: 1129
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-LeftSelection")]
	[Name("hex-Spacer")]
	[TextViewRole("hex-Interactive")]
	[Order(After = "hex-LineNumber")]
	[Order(After = "hex-CustomLineNumber")]
	internal sealed class SpacerMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x06002588 RID: 9608 RVA: 0x0009E0CF File Offset: 0x0009C2CF
		[ImportingConstructor]
		private SpacerMarginProvider(IClassificationFormatMapService classificationFormatMapService, IThemeClassificationTypeService themeClassificationTypeService, ITextFormatterProvider textFormatterProvider)
		{
			this.classificationFormatMapService = classificationFormatMapService;
			this.themeClassificationTypeService = themeClassificationTypeService;
			this.textFormatterProvider = textFormatterProvider;
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x0009E0EC File Offset: 0x0009C2EC
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new SpacerMargin(wpfHexViewHost);
		}

		// Token: 0x04000E88 RID: 3720
		private readonly IClassificationFormatMapService classificationFormatMapService;

		// Token: 0x04000E89 RID: 3721
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x04000E8A RID: 3722
		private readonly ITextFormatterProvider textFormatterProvider;
	}
}
