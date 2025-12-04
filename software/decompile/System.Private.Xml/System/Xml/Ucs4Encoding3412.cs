using System;

namespace System.Xml
{
	// Token: 0x020000FA RID: 250
	internal sealed class Ucs4Encoding3412 : Ucs4Encoding
	{
		// Token: 0x06000C2A RID: 3114 RVA: 0x0009DF0D File Offset: 0x0009CB0D
		public Ucs4Encoding3412()
		{
			this.ucs4Decoder = new Ucs4Decoder3412();
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x0009DF20 File Offset: 0x0009CB20
		public override string EncodingName
		{
			get
			{
				return "ucs-4 (order 3412)";
			}
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0009DF27 File Offset: 0x0009CB27
		public override byte[] GetPreamble()
		{
			byte[] array = new byte[4];
			array[0] = 254;
			array[1] = byte.MaxValue;
			return array;
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x0009DF3F File Offset: 0x0009CB3F
		public unsafe override ReadOnlySpan<byte> Preamble
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.4B1F9C0A292D24AF38F78D2A64FEDC6CBEFBC704139DB3A5E9306383FA5EBA0F), 4);
			}
		}
	}
}
