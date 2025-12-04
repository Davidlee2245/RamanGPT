using System;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x02000191 RID: 401
	internal interface ISearchSettings
	{
		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000DE0 RID: 3552
		string SearchString { get; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000DE1 RID: 3553
		string ReplaceString { get; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000DE2 RID: 3554
		bool MatchCase { get; }

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000DE3 RID: 3555
		bool MatchWholeWords { get; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000DE4 RID: 3556
		bool UseRegularExpressions { get; }

		// Token: 0x06000DE5 RID: 3557
		void SaveSettings(string searchString, string replaceString, bool matchCase, bool matchWholeWords, bool useRegularExpressions);
	}
}
