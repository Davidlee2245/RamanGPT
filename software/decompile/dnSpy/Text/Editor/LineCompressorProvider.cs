using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000120 RID: 288
	[Export(typeof(ILineTransformSourceProvider))]
	[ContentType("any")]
	[TextViewRole("DOCUMENT")]
	[TextViewRole("EMBEDDED_PEEK_TEXT_VIEW")]
	[TextViewRole("ENHANCED_SCROLLBAR_PREVIEW")]
	[TextViewRole("PRINTABLE")]
	[TextViewRole("dnSpy-CanHaveLineCompressor")]
	internal sealed class LineCompressorProvider : ILineTransformSourceProvider
	{
		// Token: 0x06000947 RID: 2375 RVA: 0x0002A2AB File Offset: 0x000284AB
		public ILineTransformSource Create(IWpfTextView textView)
		{
			return new LineCompressor(textView);
		}
	}
}
