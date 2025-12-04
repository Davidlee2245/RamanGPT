using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000316 RID: 790
	internal sealed class HexVisualBasicOffsetFormatter : HexOffsetFormatter
	{
		// Token: 0x06001BD4 RID: 7124 RVA: 0x0006E5C2 File Offset: 0x0006C7C2
		public HexVisualBasicOffsetFormatter(int bitSize, bool lowerCaseHex) : base(bitSize, lowerCaseHex, "&H", string.Empty, HexOffsetFormat.HexVisualBasic)
		{
		}
	}
}
