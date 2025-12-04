using System;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x02000085 RID: 133
	internal class XmlRawWriterBase64Encoder : Base64Encoder
	{
		// Token: 0x0600089E RID: 2206 RVA: 0x0008687A File Offset: 0x0008547A
		internal XmlRawWriterBase64Encoder(XmlRawWriter rawWriter)
		{
			this._rawWriter = rawWriter;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00086889 File Offset: 0x00085489
		internal override void WriteChars(char[] chars, int index, int count)
		{
			this._rawWriter.WriteRaw(chars, index, count);
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00086899 File Offset: 0x00085499
		internal override Task WriteCharsAsync(char[] chars, int index, int count)
		{
			return this._rawWriter.WriteRawAsync(chars, index, count);
		}

		// Token: 0x0400025B RID: 603
		private readonly XmlRawWriter _rawWriter;
	}
}
