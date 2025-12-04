using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Adornments
{
	// Token: 0x020001D7 RID: 471
	[Export(typeof(IToolTipProviderFactory))]
	internal sealed class ToolTipProviderFactory : IToolTipProviderFactory
	{
		// Token: 0x06000FD8 RID: 4056 RVA: 0x000475F0 File Offset: 0x000457F0
		public IToolTipProvider GetToolTipProvider(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			IWpfTextView wpfTextView = textView as IWpfTextView;
			if (wpfTextView == null)
			{
				throw new ArgumentException();
			}
			return wpfTextView.Properties.GetOrCreateSingletonProperty<ToolTipProvider>(typeof(ToolTipProvider), () => new ToolTipProvider(wpfTextView));
		}
	}
}
