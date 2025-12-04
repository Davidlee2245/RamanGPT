using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000D4 RID: 212
	internal sealed class DefaultSmartIndent : ISmartIndent, IDisposable
	{
		// Token: 0x06000797 RID: 1943 RVA: 0x00022264 File Offset: 0x00020464
		public DefaultSmartIndent(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00022282 File Offset: 0x00020482
		public int? GetDesiredIndentation(ITextSnapshotLine line)
		{
			return IndentHelper.GetDesiredBlockIndentation(this.textView, line);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00022290 File Offset: 0x00020490
		public void Dispose()
		{
		}

		// Token: 0x04000285 RID: 645
		private readonly ITextView textView;
	}
}
