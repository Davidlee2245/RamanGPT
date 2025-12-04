using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000105 RID: 261
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("HorizontalScrollBarContainer")]
	[Name("HorizontalScrollBar")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	internal sealed class HorizontalScrollBarMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x00028AE7 File Offset: 0x00026CE7
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new HorizontalScrollBarMargin(wpfTextViewHost);
		}
	}
}
