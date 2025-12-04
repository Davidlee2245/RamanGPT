using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000130 RID: 304
	[Export(typeof(IWpfTextViewCreationListener))]
	[TextViewRole("INTERACTIVE")]
	[ContentType("any")]
	internal sealed class MouseWpfTextViewCreationListener : IWpfTextViewCreationListener
	{
		// Token: 0x060009DC RID: 2524 RVA: 0x0002DC53 File Offset: 0x0002BE53
		[ImportingConstructor]
		private MouseWpfTextViewCreationListener(IEditorOperationsFactoryService editorOperationsFactoryService, [ImportMany] IEnumerable<Lazy<IMouseProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>> mouseProcessorProviders)
		{
			this.editorOperationsFactoryService = editorOperationsFactoryService;
			this.mouseProcessorProviders = Orderer.Order<IMouseProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>(mouseProcessorProviders).ToArray<Lazy<IMouseProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>>();
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0002DC73 File Offset: 0x0002BE73
		public void TextViewCreated(IWpfTextView textView)
		{
			if (!textView.Roles.Contains("INTERACTIVE"))
			{
				return;
			}
			new TextViewMouseProcessorCollection(textView, this.mouseProcessorProviders, this.editorOperationsFactoryService);
		}

		// Token: 0x0400034E RID: 846
		private readonly IEditorOperationsFactoryService editorOperationsFactoryService;

		// Token: 0x0400034F RID: 847
		private readonly Lazy<IMouseProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>[] mouseProcessorProviders;
	}
}
