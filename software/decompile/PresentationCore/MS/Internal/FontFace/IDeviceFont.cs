using System;

namespace MS.Internal.FontFace
{
	// Token: 0x02000140 RID: 320
	internal interface IDeviceFont
	{
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060010B2 RID: 4274
		string Name { get; }

		// Token: 0x060010B3 RID: 4275
		bool ContainsCharacter(int unicodeScalar);

		// Token: 0x060010B4 RID: 4276
		unsafe void GetAdvanceWidths(char* characterString, int characterLength, double emSize, int* pAdvances);
	}
}
