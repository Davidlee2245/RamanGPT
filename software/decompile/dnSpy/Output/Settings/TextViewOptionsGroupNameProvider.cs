using System;
using dnSpy.Contracts.Settings.Groups;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Output.Settings
{
	// Token: 0x02000261 RID: 609
	[ExportTextViewOptionsGroupNameProvider(1.7976931348623157E+308)]
	internal sealed class TextViewOptionsGroupNameProvider : ITextViewOptionsGroupNameProvider
	{
		// Token: 0x06001651 RID: 5713 RVA: 0x00058F10 File Offset: 0x00057110
		public string TryGetGroupName(IWpfTextView textView)
		{
			if (textView.Roles.Contains("dnSpy-OutputTextPane"))
			{
				return "OutputWindow";
			}
			return null;
		}
	}
}
