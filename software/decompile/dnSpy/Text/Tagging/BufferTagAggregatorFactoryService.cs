using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Tagging;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Projection;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Tagging
{
	// Token: 0x0200004D RID: 77
	[Export(typeof(ISynchronousBufferTagAggregatorFactoryService))]
	[Export(typeof(IBufferTagAggregatorFactoryService))]
	internal sealed class BufferTagAggregatorFactoryService : ISynchronousBufferTagAggregatorFactoryService, IBufferTagAggregatorFactoryService
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x0000FFD9 File Offset: 0x0000E1D9
		[ImportingConstructor]
		private BufferTagAggregatorFactoryService(ITaggerFactory taggerFactory, IBufferGraphFactoryService bufferGraphFactoryService)
		{
			this.taggerFactory = taggerFactory;
			this.bufferGraphFactoryService = bufferGraphFactoryService;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000FFEF File Offset: 0x0000E1EF
		public ITagAggregator<T> CreateTagAggregator<T>(ITextBuffer textBuffer) where T : ITag
		{
			return this.CreateTagAggregator<T>(textBuffer, TagAggregatorOptions.None);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000FFF9 File Offset: 0x0000E1F9
		public ITagAggregator<T> CreateTagAggregator<T>(ITextBuffer textBuffer, TagAggregatorOptions options) where T : ITag
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			return new TextBufferTagAggregator<T>(this.taggerFactory, this.bufferGraphFactoryService.CreateBufferGraph(textBuffer), textBuffer, options);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00010022 File Offset: 0x0000E222
		public ISynchronousTagAggregator<T> CreateSynchronousTagAggregator<T>(ITextBuffer textBuffer) where T : ITag
		{
			return this.CreateSynchronousTagAggregator<T>(textBuffer, TagAggregatorOptions.None);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0001002C File Offset: 0x0000E22C
		public ISynchronousTagAggregator<T> CreateSynchronousTagAggregator<T>(ITextBuffer textBuffer, TagAggregatorOptions options) where T : ITag
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			return new TextBufferTagAggregator<T>(this.taggerFactory, this.bufferGraphFactoryService.CreateBufferGraph(textBuffer), textBuffer, options);
		}

		// Token: 0x040000F1 RID: 241
		private readonly ITaggerFactory taggerFactory;

		// Token: 0x040000F2 RID: 242
		private readonly IBufferGraphFactoryService bufferGraphFactoryService;
	}
}
