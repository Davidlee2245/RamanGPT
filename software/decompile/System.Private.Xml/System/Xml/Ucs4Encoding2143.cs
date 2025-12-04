using System;

namespace System.Xml
{
	// Token: 0x020000F9 RID: 249
	internal sealed class Ucs4Encoding2143 : Ucs4Encoding
	{
		// Token: 0x06000C26 RID: 3110 RVA: 0x0009DECE File Offset: 0x0009CACE
		public Ucs4Encoding2143()
		{
			this.ucs4Decoder = new Ucs4Decoder2143();
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0009DEE1 File Offset: 0x0009CAE1
		public override string EncodingName
		{
			get
			{
				return "ucs-4 (order 2143)";
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0009DEE8 File Offset: 0x0009CAE8
		public override byte[] GetPreamble()
		{
			return new byte[]
			{
				0,
				0,
				byte.MaxValue,
				254
			};
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x0009DF00 File Offset: 0x0009CB00
		public unsafe override ReadOnlySpan<byte> Preamble
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.CB68D659F069B2D55A72097DD41D7715D84D91EE37CEB337321F8B3AE1CDBCCA), 4);
			}
		}
	}
}
