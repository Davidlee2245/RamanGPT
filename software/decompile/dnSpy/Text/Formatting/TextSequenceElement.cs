using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000BA RID: 186
	internal sealed class TextSequenceElement : ISequenceElement
	{
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0001E090 File Offset: 0x0001C290
		public bool ShouldRenderText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x0001E093 File Offset: 0x0001C293
		public IMappingSpan Span { get; }

		// Token: 0x0600069C RID: 1692 RVA: 0x0001E09B File Offset: 0x0001C29B
		public TextSequenceElement(IMappingSpan span)
		{
			if (span == null)
			{
				throw new ArgumentNullException("span");
			}
			this.Span = span;
		}
	}
}
