using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x0200018F RID: 399
	internal interface ISearchServiceProvider
	{
		// Token: 0x06000DDD RID: 3549
		ISearchService Get(IWpfTextView wpfTextView);
	}
}
