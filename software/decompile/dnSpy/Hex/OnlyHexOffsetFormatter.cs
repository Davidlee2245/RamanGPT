using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000314 RID: 788
	internal sealed class OnlyHexOffsetFormatter : HexOffsetFormatter
	{
		// Token: 0x06001BD2 RID: 7122 RVA: 0x0006E598 File Offset: 0x0006C798
		public OnlyHexOffsetFormatter(int bitSize, bool lowerCaseHex) : base(bitSize, lowerCaseHex, string.Empty, string.Empty, HexOffsetFormat.Hex)
		{
		}
	}
}
