using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002EC RID: 748
	[Export(typeof(IIntellisenseSessionStackMapService))]
	internal sealed class IntellisenseSessionStackMapService : IIntellisenseSessionStackMapService
	{
		// Token: 0x060019A6 RID: 6566 RVA: 0x000654B0 File Offset: 0x000636B0
		public IIntellisenseSessionStack GetStackForTextView(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			IWpfTextView wpfTextView = textView as IWpfTextView;
			if (wpfTextView == null)
			{
				throw new InvalidOperationException();
			}
			return textView.Properties.GetOrCreateSingletonProperty<IntellisenseSessionStack>(typeof(IntellisenseSessionStack), () => new IntellisenseSessionStack(wpfTextView));
		}
	}
}
