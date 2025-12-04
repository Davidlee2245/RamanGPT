using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000110 RID: 272
	[Export(typeof(IViewTaggerProvider))]
	[ContentType("any")]
	[TagType(typeof(SpaceNegotiatingAdornmentTag))]
	internal sealed class IntraTextAdornmentServiceSpaceNegotiatingAdornmentTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x060008FB RID: 2299 RVA: 0x000290AD File Offset: 0x000272AD
		[ImportingConstructor]
		private IntraTextAdornmentServiceSpaceNegotiatingAdornmentTaggerProvider(IIntraTextAdornmentServiceProvider intraTextAdornmentServiceProvider)
		{
			this.intraTextAdornmentServiceProvider = intraTextAdornmentServiceProvider;
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x000290BC File Offset: 0x000272BC
		public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
		{
			if (textView.TextBuffer != buffer)
			{
				return null;
			}
			IWpfTextView wpfTextView = textView as IWpfTextView;
			if (wpfTextView == null)
			{
				return null;
			}
			return wpfTextView.Properties.GetOrCreateSingletonProperty<IntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger>(typeof(IntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger), () => new IntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger(this.intraTextAdornmentServiceProvider.Get(wpfTextView))) as ITagger<T>;
		}

		// Token: 0x040002F6 RID: 758
		private readonly IIntraTextAdornmentServiceProvider intraTextAdornmentServiceProvider;
	}
}
