using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000317 RID: 791
	internal sealed class HexAssemblyOffsetFormatter : HexOffsetFormatter
	{
		// Token: 0x06001BD5 RID: 7125 RVA: 0x0006E5D7 File Offset: 0x0006C7D7
		public HexAssemblyOffsetFormatter(int bitSize, bool lowerCaseHex) : base(bitSize, lowerCaseHex, string.Empty, "h", HexOffsetFormat.HexAssembly)
		{
		}
	}
}
