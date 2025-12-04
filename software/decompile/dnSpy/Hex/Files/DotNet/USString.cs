using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003FE RID: 1022
	internal readonly struct USString
	{
		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x0600225D RID: 8797 RVA: 0x0008CD34 File Offset: 0x0008AF34
		public HexSpan FullSpan
		{
			get
			{
				return HexSpan.FromBounds(this.LengthSpan.Start, this.TerminalByteSpan.End);
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x0600225E RID: 8798 RVA: 0x0008CD62 File Offset: 0x0008AF62
		public HexSpan LengthSpan { get; }

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x0600225F RID: 8799 RVA: 0x0008CD6A File Offset: 0x0008AF6A
		public HexSpan StringSpan { get; }

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06002260 RID: 8800 RVA: 0x0008CD72 File Offset: 0x0008AF72
		public HexSpan TerminalByteSpan { get; }

		// Token: 0x06002261 RID: 8801 RVA: 0x0008CD7C File Offset: 0x0008AF7C
		public USString(HexSpan lengthSpan, HexSpan stringSpan, HexSpan terminalByteSpan)
		{
			if (lengthSpan.End != stringSpan.Start)
			{
				throw new ArgumentOutOfRangeException("stringSpan");
			}
			if (stringSpan.End != terminalByteSpan.Start)
			{
				throw new ArgumentOutOfRangeException("stringSpan");
			}
			this.LengthSpan = lengthSpan;
			this.StringSpan = stringSpan;
			this.TerminalByteSpan = terminalByteSpan;
		}
	}
}
