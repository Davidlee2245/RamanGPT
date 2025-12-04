using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002F1 RID: 753
	[Export(typeof(IIntellisenseControllerProvider))]
	[ContentType("any")]
	internal sealed class QuickInfoControllerProvider : IIntellisenseControllerProvider
	{
		// Token: 0x060019E7 RID: 6631 RVA: 0x00065CC0 File Offset: 0x00063EC0
		[ImportingConstructor]
		private QuickInfoControllerProvider(IQuickInfoBroker quickInfoBroker)
		{
			this.quickInfoBroker = quickInfoBroker;
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x00065CCF File Offset: 0x00063ECF
		public IIntellisenseController TryCreateIntellisenseController(ITextView textView, IList<ITextBuffer> subjectBuffers)
		{
			return new QuickInfoController(this.quickInfoBroker, textView);
		}

		// Token: 0x040009AF RID: 2479
		private readonly IQuickInfoBroker quickInfoBroker;
	}
}
