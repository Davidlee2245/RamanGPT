using System;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000086 RID: 134
	internal class XmlTextWriterBase64Encoder : Base64Encoder
	{
		// Token: 0x060008A1 RID: 2209 RVA: 0x000868A9 File Offset: 0x000854A9
		internal XmlTextWriterBase64Encoder(XmlTextEncoder xmlTextEncoder)
		{
			this._xmlTextEncoder = xmlTextEncoder;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x000868B8 File Offset: 0x000854B8
		internal override void WriteChars(char[] chars, int index, int count)
		{
			this._xmlTextEncoder.WriteRaw(chars, index, count);
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00077CEF File Offset: 0x000768EF
		internal override Task WriteCharsAsync(char[] chars, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400025C RID: 604
		private readonly XmlTextEncoder _xmlTextEncoder;
	}
}
