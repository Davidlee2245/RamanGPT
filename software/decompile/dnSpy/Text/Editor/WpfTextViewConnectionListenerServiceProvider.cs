using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200017A RID: 378
	[Export(typeof(IWpfTextViewConnectionListenerServiceProvider))]
	internal sealed class WpfTextViewConnectionListenerServiceProvider : IWpfTextViewConnectionListenerServiceProvider
	{
		// Token: 0x06000CC3 RID: 3267 RVA: 0x0003B349 File Offset: 0x00039549
		[ImportingConstructor]
		private WpfTextViewConnectionListenerServiceProvider([ImportMany] IEnumerable<Lazy<IWpfTextViewConnectionListener, IContentTypeAndTextViewRoleMetadata>> wpfTextViewConnectionListeners, [ImportMany] IEnumerable<Lazy<ITextViewConnectionListener, IContentTypeAndTextViewRoleMetadata>> textViewConnectionListeners)
		{
			this.wpfTextViewConnectionListeners = wpfTextViewConnectionListeners.ToArray<Lazy<IWpfTextViewConnectionListener, IContentTypeAndTextViewRoleMetadata>>();
			this.textViewConnectionListeners = textViewConnectionListeners.ToArray<Lazy<ITextViewConnectionListener, IContentTypeAndTextViewRoleMetadata>>();
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x0003B369 File Offset: 0x00039569
		public void Create(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			new WpfTextViewConnectionListenerService(wpfTextView, this.wpfTextViewConnectionListeners, this.textViewConnectionListeners);
		}

		// Token: 0x0400047F RID: 1151
		private readonly Lazy<IWpfTextViewConnectionListener, IContentTypeAndTextViewRoleMetadata>[] wpfTextViewConnectionListeners;

		// Token: 0x04000480 RID: 1152
		private readonly Lazy<ITextViewConnectionListener, IContentTypeAndTextViewRoleMetadata>[] textViewConnectionListeners;
	}
}
