using System;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x0200048D RID: 1165
	internal abstract class SearchSettings
	{
		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002764 RID: 10084
		public abstract string SearchString { get; }

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06002765 RID: 10085
		public abstract string ReplaceString { get; }

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06002766 RID: 10086
		public abstract bool MatchCase { get; }

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002767 RID: 10087
		public abstract bool BigEndian { get; }

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002768 RID: 10088
		public abstract HexDataKind DataKind { get; }

		// Token: 0x06002769 RID: 10089
		public abstract void SaveSettings(string searchString, string replaceString, bool matchCase, bool bigEndian, HexDataKind dataKind);
	}
}
