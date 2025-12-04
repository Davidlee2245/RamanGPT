using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000172 RID: 370
	[Export(typeof(IWpfTextViewCreationListener))]
	[TextViewRole("INTERACTIVE")]
	[ContentType("text")]
	internal sealed class UriWpfTextViewCreationListener : IWpfTextViewCreationListener
	{
		// Token: 0x06000C1A RID: 3098 RVA: 0x00037DF1 File Offset: 0x00035FF1
		public void TextViewCreated(IWpfTextView textView)
		{
			textView.TextBuffer.Properties.AddProperty(UriWpfTextViewCreationListener.textViewKey, textView);
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x00037E0C File Offset: 0x0003600C
		public static IWpfTextView TryGetTextView(ITextBuffer textBuffer)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			IWpfTextView wpfTextView;
			if (textBuffer.Properties.TryGetProperty<IWpfTextView>(UriWpfTextViewCreationListener.textViewKey, out wpfTextView))
			{
				return wpfTextView;
			}
			return null;
		}

		// Token: 0x04000439 RID: 1081
		private static readonly object textViewKey = new object();
	}
}
