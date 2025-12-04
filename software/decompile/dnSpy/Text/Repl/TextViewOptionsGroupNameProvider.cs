using System;
using dnSpy.Contracts.Settings.Groups;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Repl
{
	// Token: 0x02000074 RID: 116
	[ExportTextViewOptionsGroupNameProvider(1.7976931348623157E+308)]
	internal sealed class TextViewOptionsGroupNameProvider : ITextViewOptionsGroupNameProvider
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x00012BEF File Offset: 0x00010DEF
		public string TryGetGroupName(IWpfTextView textView)
		{
			if (textView.Roles.Contains("dnSpy-ReplEditor"))
			{
				return "REPL";
			}
			return null;
		}
	}
}
