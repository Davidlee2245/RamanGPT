using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001FA RID: 506
	internal sealed class AppSettingsTextClassifierContext : TextClassifierContext
	{
		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001125 RID: 4389 RVA: 0x0004B9C8 File Offset: 0x00049BC8
		public SearchMatcher SearchMatcher { get; }

		// Token: 0x06001126 RID: 4390 RVA: 0x0004B9D0 File Offset: 0x00049BD0
		public AppSettingsTextClassifierContext(SearchMatcher searchMatcher, string text, string tag, bool colorize, IReadOnlyCollection<SpanData<object>> colors = null) : base(text, tag, colorize, colors)
		{
			if (searchMatcher == null)
			{
				throw new ArgumentNullException("searchMatcher");
			}
			this.SearchMatcher = searchMatcher;
		}
	}
}
