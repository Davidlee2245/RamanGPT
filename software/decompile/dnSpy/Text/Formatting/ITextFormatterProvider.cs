using System;
using System.Windows.Media.TextFormatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000A9 RID: 169
	internal interface ITextFormatterProvider
	{
		// Token: 0x06000651 RID: 1617
		TextFormatter Create(bool useDisplayMode);
	}
}
