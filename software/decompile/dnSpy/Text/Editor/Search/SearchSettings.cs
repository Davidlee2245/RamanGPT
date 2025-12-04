using System;
using System.ComponentModel.Composition;

namespace dnSpy.Text.Editor.Search
{
	// Token: 0x02000192 RID: 402
	[Export(typeof(ISearchSettings))]
	internal sealed class SearchSettings : ISearchSettings
	{
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0003F6A6 File Offset: 0x0003D8A6
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x0003F6AE File Offset: 0x0003D8AE
		public string SearchString { get; private set; } = string.Empty;

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0003F6B7 File Offset: 0x0003D8B7
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x0003F6BF File Offset: 0x0003D8BF
		public string ReplaceString { get; private set; } = string.Empty;

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x0003F6C8 File Offset: 0x0003D8C8
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x0003F6D0 File Offset: 0x0003D8D0
		public bool MatchCase { get; private set; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0003F6D9 File Offset: 0x0003D8D9
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x0003F6E1 File Offset: 0x0003D8E1
		public bool MatchWholeWords { get; private set; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0003F6EA File Offset: 0x0003D8EA
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x0003F6F2 File Offset: 0x0003D8F2
		public bool UseRegularExpressions { get; private set; }

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0003F6FC File Offset: 0x0003D8FC
		public void SaveSettings(string searchString, string replaceString, bool matchCase, bool matchWholeWords, bool useRegularExpressions)
		{
			if (searchString == null)
			{
				throw new ArgumentNullException("searchString");
			}
			this.SearchString = searchString;
			if (replaceString == null)
			{
				throw new ArgumentNullException("replaceString");
			}
			this.ReplaceString = replaceString;
			this.MatchCase = matchCase;
			this.MatchWholeWords = matchWholeWords;
			this.UseRegularExpressions = useRegularExpressions;
		}
	}
}
