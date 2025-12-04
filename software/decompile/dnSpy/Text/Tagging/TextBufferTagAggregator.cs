using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Projection;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Tagging
{
	// Token: 0x02000051 RID: 81
	internal sealed class TextBufferTagAggregator<T> : TagAggregatorBase<T> where T : ITag
	{
		// Token: 0x060002DC RID: 732 RVA: 0x00010600 File Offset: 0x0000E800
		public TextBufferTagAggregator(ITaggerFactory taggerFactory, IBufferGraph bufferGraph, ITextBuffer textBuffer, TagAggregatorOptions options) : base(bufferGraph, textBuffer, options)
		{
			this.taggerFactory = taggerFactory;
			base.Initialize();
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00010619 File Offset: 0x0000E819
		protected override IEnumerable<ITagger<T>> CreateTaggers()
		{
			return this.taggerFactory.Create<T>(base.TextBuffer, base.TextBuffer.ContentType);
		}

		// Token: 0x040000FE RID: 254
		private readonly ITaggerFactory taggerFactory;
	}
}
