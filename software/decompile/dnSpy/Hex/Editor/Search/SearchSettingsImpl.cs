using System;
using System.ComponentModel.Composition;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x0200048E RID: 1166
	[Export(typeof(SearchSettings))]
	internal sealed class SearchSettingsImpl : SearchSettings
	{
		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x000A5BB1 File Offset: 0x000A3DB1
		public override string SearchString
		{
			get
			{
				return this.searchString;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x0600276C RID: 10092 RVA: 0x000A5BB9 File Offset: 0x000A3DB9
		public override string ReplaceString
		{
			get
			{
				return this.replaceString;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x000A5BC1 File Offset: 0x000A3DC1
		public override bool MatchCase
		{
			get
			{
				return this.matchCase;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x0600276E RID: 10094 RVA: 0x000A5BC9 File Offset: 0x000A3DC9
		public override bool BigEndian
		{
			get
			{
				return this.bigEndian;
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x000A5BD1 File Offset: 0x000A3DD1
		public override HexDataKind DataKind
		{
			get
			{
				return this.dataKind;
			}
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x000A5BDC File Offset: 0x000A3DDC
		public override void SaveSettings(string searchString, string replaceString, bool matchCase, bool bigEndian, HexDataKind dataKind)
		{
			if (searchString == null)
			{
				throw new ArgumentNullException("searchString");
			}
			this.searchString = searchString;
			if (replaceString == null)
			{
				throw new ArgumentNullException("replaceString");
			}
			this.replaceString = replaceString;
			this.matchCase = matchCase;
			this.bigEndian = bigEndian;
			this.dataKind = dataKind;
		}

		// Token: 0x04000F39 RID: 3897
		private string searchString = string.Empty;

		// Token: 0x04000F3A RID: 3898
		private string replaceString = string.Empty;

		// Token: 0x04000F3B RID: 3899
		private bool matchCase;

		// Token: 0x04000F3C RID: 3900
		private bool bigEndian;

		// Token: 0x04000F3D RID: 3901
		private HexDataKind dataKind;
	}
}
