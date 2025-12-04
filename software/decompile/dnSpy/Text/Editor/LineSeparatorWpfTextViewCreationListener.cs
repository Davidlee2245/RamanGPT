using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000125 RID: 293
	[Export(typeof(IWpfTextViewCreationListener))]
	[TextViewRole("DOCUMENT")]
	[TextViewRole("dnSpy-CanHaveLineSeparator")]
	[ContentType("text")]
	internal sealed class LineSeparatorWpfTextViewCreationListener : IWpfTextViewCreationListener
	{
		// Token: 0x06000979 RID: 2425 RVA: 0x0002B0A9 File Offset: 0x000292A9
		[ImportingConstructor]
		private LineSeparatorWpfTextViewCreationListener(ILineSeparatorServiceProvider lineSeparatorServiceProvider)
		{
			this.lineSeparatorServiceProvider = lineSeparatorServiceProvider;
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0002B0B8 File Offset: 0x000292B8
		public void TextViewCreated(IWpfTextView textView)
		{
			this.lineSeparatorServiceProvider.InstallLineSeparatorService(textView);
		}

		// Token: 0x04000323 RID: 803
		private readonly ILineSeparatorServiceProvider lineSeparatorServiceProvider;
	}
}
