using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x02000195 RID: 405
	[Export(typeof(IWpfTextViewCreationListener))]
	[TextViewRole("INTERACTIVE")]
	[ContentType("any")]
	internal sealed class WpfTextViewCreationListener : IWpfTextViewCreationListener
	{
		// Token: 0x06000DFA RID: 3578 RVA: 0x0003F8CE File Offset: 0x0003DACE
		[ImportingConstructor]
		private WpfTextViewCreationListener(ISearchServiceProvider searchServiceProvider)
		{
			this.searchServiceProvider = searchServiceProvider;
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x0003F8DD File Offset: 0x0003DADD
		public void TextViewCreated(IWpfTextView textView)
		{
			this.searchServiceProvider.Get(textView);
		}

		// Token: 0x040004D4 RID: 1236
		private readonly ISearchServiceProvider searchServiceProvider;
	}
}
