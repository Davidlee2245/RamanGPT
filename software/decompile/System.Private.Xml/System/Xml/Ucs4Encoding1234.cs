using System;

namespace System.Xml
{
	// Token: 0x020000F7 RID: 247
	internal sealed class Ucs4Encoding1234 : Ucs4Encoding
	{
		// Token: 0x06000C1E RID: 3102 RVA: 0x0009DE50 File Offset: 0x0009CA50
		public Ucs4Encoding1234()
		{
			this.ucs4Decoder = new Ucs4Decoder1234();
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0009DE63 File Offset: 0x0009CA63
		public override string EncodingName
		{
			get
			{
				return "ucs-4 (Bigendian)";
			}
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0009DE6A File Offset: 0x0009CA6A
		public override byte[] GetPreamble()
		{
			return new byte[]
			{
				0,
				0,
				254,
				byte.MaxValue
			};
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x0009DE82 File Offset: 0x0009CA82
		public unsafe override ReadOnlySpan<byte> Preamble
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.F083DD8458E610A6B9650AC3F9C98822968EEDE9219C3424BE5FC457A290C50C), 4);
			}
		}
	}
}
