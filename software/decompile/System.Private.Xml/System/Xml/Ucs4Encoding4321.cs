using System;

namespace System.Xml
{
	// Token: 0x020000F8 RID: 248
	internal sealed class Ucs4Encoding4321 : Ucs4Encoding
	{
		// Token: 0x06000C22 RID: 3106 RVA: 0x0009DE8F File Offset: 0x0009CA8F
		public Ucs4Encoding4321()
		{
			this.ucs4Decoder = new Ucs4Decoder4321();
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x0009DEA2 File Offset: 0x0009CAA2
		public override string EncodingName
		{
			get
			{
				return "ucs-4";
			}
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0009DEA9 File Offset: 0x0009CAA9
		public override byte[] GetPreamble()
		{
			byte[] array = new byte[4];
			array[0] = byte.MaxValue;
			array[1] = 254;
			return array;
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x0009DEC1 File Offset: 0x0009CAC1
		public unsafe override ReadOnlySpan<byte> Preamble
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.0B856F2A1EA6FE59346BEC325DFE906BFA23BABE05EB10AC9FE7F5B46196AE71), 4);
			}
		}
	}
}
