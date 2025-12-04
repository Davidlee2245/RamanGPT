using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000113 RID: 275
	internal interface IIntraTextAdornmentServiceProvider
	{
		// Token: 0x06000903 RID: 2307
		IIntraTextAdornmentService Get(IWpfTextView wpfTextView);
	}
}
