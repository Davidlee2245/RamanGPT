using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Tagging
{
	// Token: 0x0200004E RID: 78
	internal interface ITaggerFactory
	{
		// Token: 0x060002BD RID: 701
		IEnumerable<ITagger<T>> Create<T>(ITextBuffer textBuffer, IContentType contentType) where T : ITag;

		// Token: 0x060002BE RID: 702
		IEnumerable<ITagger<T>> Create<T>(ITextView textView, ITextBuffer textBuffer, IContentType contentType) where T : ITag;
	}
}
