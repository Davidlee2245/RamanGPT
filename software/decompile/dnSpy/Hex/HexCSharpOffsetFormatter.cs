using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000315 RID: 789
	internal sealed class HexCSharpOffsetFormatter : HexOffsetFormatter
	{
		// Token: 0x06001BD3 RID: 7123 RVA: 0x0006E5AD File Offset: 0x0006C7AD
		public HexCSharpOffsetFormatter(int bitSize, bool lowerCaseHex) : base(bitSize, lowerCaseHex, "0x", string.Empty, HexOffsetFormat.HexCSharp)
		{
		}
	}
}
