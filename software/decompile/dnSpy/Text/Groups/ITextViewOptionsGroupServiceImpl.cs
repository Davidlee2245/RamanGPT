using System;
using dnSpy.Contracts.Settings.Groups;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Groups
{
	// Token: 0x020000A2 RID: 162
	internal interface ITextViewOptionsGroupServiceImpl : ITextViewOptionsGroupService
	{
		// Token: 0x06000622 RID: 1570
		void TextViewCreated(ITextView textView);
	}
}
