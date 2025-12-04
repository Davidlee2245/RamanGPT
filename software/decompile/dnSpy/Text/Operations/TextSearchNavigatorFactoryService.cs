using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Operations
{
	// Token: 0x02000081 RID: 129
	[Export(typeof(ITextSearchNavigatorFactoryService))]
	internal sealed class TextSearchNavigatorFactoryService : ITextSearchNavigatorFactoryService
	{
		// Token: 0x06000576 RID: 1398 RVA: 0x0001910E File Offset: 0x0001730E
		[ImportingConstructor]
		private TextSearchNavigatorFactoryService(ITextSearchService2 textSearchService2)
		{
			this.textSearchService2 = textSearchService2;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001911D File Offset: 0x0001731D
		public ITextSearchNavigator CreateSearchNavigator(ITextBuffer buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			return new TextSearchNavigator(buffer, this.textSearchService2);
		}

		// Token: 0x04000197 RID: 407
		private readonly ITextSearchService2 textSearchService2;
	}
}
