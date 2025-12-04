using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000AF RID: 175
	internal interface ILineTransformProviderService
	{
		// Token: 0x0600066E RID: 1646
		ILineTransformProvider Create(IWpfTextView textView, bool removeExtraTextLineVerticalPixels);
	}
}
