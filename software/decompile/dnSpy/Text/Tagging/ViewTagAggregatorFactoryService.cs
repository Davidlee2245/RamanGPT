using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Tagging;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Tagging
{
	// Token: 0x02000053 RID: 83
	[Export(typeof(ISynchronousViewTagAggregatorFactoryService))]
	[Export(typeof(IViewTagAggregatorFactoryService))]
	internal sealed class ViewTagAggregatorFactoryService : ISynchronousViewTagAggregatorFactoryService, IViewTagAggregatorFactoryService
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x000106CD File Offset: 0x0000E8CD
		[ImportingConstructor]
		private ViewTagAggregatorFactoryService(ITaggerFactory taggerFactory)
		{
			this.taggerFactory = taggerFactory;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000106DC File Offset: 0x0000E8DC
		public ITagAggregator<T> CreateTagAggregator<T>(ITextView textView) where T : ITag
		{
			return this.CreateTagAggregator<T>(textView, TagAggregatorOptions.None);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000106E6 File Offset: 0x0000E8E6
		public ITagAggregator<T> CreateTagAggregator<T>(ITextView textView, TagAggregatorOptions options) where T : ITag
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return new TextViewTagAggregator<T>(this.taggerFactory, textView, options);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00010703 File Offset: 0x0000E903
		public ISynchronousTagAggregator<T> CreateSynchronousTagAggregator<T>(ITextView textView) where T : ITag
		{
			return this.CreateSynchronousTagAggregator<T>(textView, TagAggregatorOptions.None);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0001070D File Offset: 0x0000E90D
		public ISynchronousTagAggregator<T> CreateSynchronousTagAggregator<T>(ITextView textView, TagAggregatorOptions options) where T : ITag
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return new TextViewTagAggregator<T>(this.taggerFactory, textView, options);
		}

		// Token: 0x04000101 RID: 257
		private readonly ITaggerFactory taggerFactory;
	}
}
