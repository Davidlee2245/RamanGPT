using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200014C RID: 332
	[Export(typeof(IScrollMapFactoryService))]
	internal sealed class ScrollMapFactoryService : IScrollMapFactoryService
	{
		// Token: 0x06000ACE RID: 2766 RVA: 0x00032403 File Offset: 0x00030603
		public IScrollMap Create(ITextView textView)
		{
			return this.Create(textView, false);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0003240D File Offset: 0x0003060D
		public IScrollMap Create(ITextView textView, bool areElisionsExpanded)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return new ScrollMap(textView, areElisionsExpanded);
		}
	}
}
