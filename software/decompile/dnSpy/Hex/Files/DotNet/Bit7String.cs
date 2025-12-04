using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003C9 RID: 969
	internal readonly struct Bit7String
	{
		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x00085DCC File Offset: 0x00083FCC
		public HexSpan FullSpan
		{
			get
			{
				return HexSpan.FromBounds(this.LengthSpan.Start, this.StringSpan.End);
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x00085DFA File Offset: 0x00083FFA
		public HexSpan LengthSpan { get; }

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x00085E02 File Offset: 0x00084002
		public HexSpan StringSpan { get; }

		// Token: 0x06002159 RID: 8537 RVA: 0x00085E0A File Offset: 0x0008400A
		public Bit7String(HexSpan lengthSpan, HexSpan stringSpan)
		{
			if (lengthSpan.End != stringSpan.Start)
			{
				throw new ArgumentOutOfRangeException("stringSpan");
			}
			this.LengthSpan = lengthSpan;
			this.StringSpan = stringSpan;
		}
	}
}
