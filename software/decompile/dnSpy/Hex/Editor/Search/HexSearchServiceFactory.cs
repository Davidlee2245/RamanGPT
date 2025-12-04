using System;
using dnSpy.Contracts.Hex.Operations;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x02000484 RID: 1156
	internal abstract class HexSearchServiceFactory
	{
		// Token: 0x060026B3 RID: 9907
		public abstract bool IsSearchDataValid(HexDataKind dataKind, string searchString, bool matchCase, bool isBigEndian);

		// Token: 0x060026B4 RID: 9908
		public abstract HexSearchService TryCreateHexSearchService(HexDataKind dataKind, string searchString, bool matchCase, bool isBigEndian);
	}
}
