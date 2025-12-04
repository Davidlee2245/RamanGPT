using System;
using System.ComponentModel.Composition;
using System.Windows;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000C3 RID: 195
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("BottomRightCorner")]
	[Name("BottomRightCornerMargin")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	[GridCellLength(1.0)]
	[GridUnitType(GridUnitType.Star)]
	internal sealed class BottomRightCornerMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x0600072E RID: 1838 RVA: 0x000212B0 File Offset: 0x0001F4B0
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new BottomRightCornerMargin(wpfTextViewHost);
		}
	}
}
