using System;
using System.ComponentModel.Composition;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000B6 RID: 182
	[Export(typeof(ITextFormatterProvider))]
	internal sealed class TextFormatterProvider : ITextFormatterProvider
	{
		// Token: 0x06000693 RID: 1683 RVA: 0x0001DF6A File Offset: 0x0001C16A
		[ImportingConstructor]
		private TextFormatterProvider()
		{
			this.idealModeTextFormatter = TextFormatter.Create(TextFormattingMode.Ideal);
			this.displayModeTextFormatter = TextFormatter.Create(TextFormattingMode.Display);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001DF8A File Offset: 0x0001C18A
		public TextFormatter Create(bool useDisplayMode)
		{
			if (!useDisplayMode)
			{
				return this.idealModeTextFormatter;
			}
			return this.displayModeTextFormatter;
		}

		// Token: 0x04000217 RID: 535
		private readonly TextFormatter idealModeTextFormatter;

		// Token: 0x04000218 RID: 536
		private readonly TextFormatter displayModeTextFormatter;
	}
}
