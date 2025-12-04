using System;
using dnSpy.Contracts.Settings.Groups;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x020001A7 RID: 423
	[ExportTextViewOptionsGroupNameProvider(1.7976931348623157E+308)]
	internal sealed class TextViewOptionsGroupNameProvider : ITextViewOptionsGroupNameProvider
	{
		// Token: 0x06000E49 RID: 3657 RVA: 0x00040328 File Offset: 0x0003E528
		public string TryGetGroupName(IWpfTextView textView)
		{
			if (textView.Roles.Contains("dnSpy-CodeEditor"))
			{
				return "CodeEditor";
			}
			return null;
		}
	}
}
