using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Tagging
{
	// Token: 0x02000052 RID: 82
	internal sealed class TextViewTagAggregator<T> : TagAggregatorBase<T> where T : ITag
	{
		// Token: 0x060002DE RID: 734 RVA: 0x00010637 File Offset: 0x0000E837
		public TextViewTagAggregator(ITaggerFactory taggerFactory, ITextView textView, TagAggregatorOptions options) : base(textView.BufferGraph, textView.TextBuffer, options)
		{
			this.taggerFactory = taggerFactory;
			this.textView = textView;
			textView.Closed += this.TextView_Closed;
			base.Initialize();
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00010672 File Offset: 0x0000E872
		private void TextView_Closed(object sender, EventArgs e)
		{
			this.Dispose();
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0001067A File Offset: 0x0000E87A
		public override void Dispose()
		{
			base.Dispose();
			this.textView.Closed -= this.TextView_Closed;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00010699 File Offset: 0x0000E899
		protected override bool CanRaiseBatchedTagsChanged
		{
			get
			{
				return !this.textView.InLayout;
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000106A9 File Offset: 0x0000E8A9
		protected override IEnumerable<ITagger<T>> CreateTaggers()
		{
			return this.taggerFactory.Create<T>(this.textView, base.TextBuffer, base.TextBuffer.ContentType);
		}

		// Token: 0x040000FF RID: 255
		private readonly ITaggerFactory taggerFactory;

		// Token: 0x04000100 RID: 256
		private readonly ITextView textView;
	}
}
