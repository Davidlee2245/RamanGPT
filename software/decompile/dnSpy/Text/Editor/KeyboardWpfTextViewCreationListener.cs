using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200011C RID: 284
	[Export(typeof(IWpfTextViewCreationListener))]
	[TextViewRole("INTERACTIVE")]
	[ContentType("any")]
	internal sealed class KeyboardWpfTextViewCreationListener : IWpfTextViewCreationListener
	{
		// Token: 0x0600092E RID: 2350 RVA: 0x000299E0 File Offset: 0x00027BE0
		[ImportingConstructor]
		private KeyboardWpfTextViewCreationListener([ImportMany] IEnumerable<Lazy<IKeyProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>> keyProcessorProviders)
		{
			this.keyProcessorProviders = Orderer.Order<IKeyProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>(keyProcessorProviders).ToArray<Lazy<IKeyProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>>();
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x000299F9 File Offset: 0x00027BF9
		public void TextViewCreated(IWpfTextView textView)
		{
			if (!textView.Roles.Contains("INTERACTIVE"))
			{
				return;
			}
			new KeyProcessorCollection(textView, this.keyProcessorProviders);
		}

		// Token: 0x04000304 RID: 772
		private readonly Lazy<IKeyProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>[] keyProcessorProviders;
	}
}
