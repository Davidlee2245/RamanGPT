using System;
using System.Text;

namespace System.Xml
{
	// Token: 0x020000F6 RID: 246
	internal class Ucs4Encoding : Encoding
	{
		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x0009DDDE File Offset: 0x0009C9DE
		public override string WebName
		{
			get
			{
				return this.EncodingName;
			}
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0009DDE6 File Offset: 0x0009C9E6
		public override Decoder GetDecoder()
		{
			return this.ucs4Decoder;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0009DDEE File Offset: 0x0009C9EE
		public override int GetByteCount(char[] chars, int index, int count)
		{
			return checked(count * 4);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0009DDF3 File Offset: 0x0009C9F3
		public override int GetByteCount(char[] chars)
		{
			return chars.Length * 4;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0007140A File Offset: 0x0007000A
		public override byte[] GetBytes(string s)
		{
			return null;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00070238 File Offset: 0x0006EE38
		public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
		{
			return 0;
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00070238 File Offset: 0x0006EE38
		public override int GetMaxByteCount(int charCount)
		{
			return 0;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0009DDFA File Offset: 0x0009C9FA
		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return this.ucs4Decoder.GetCharCount(bytes, index, count);
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0009DE0A File Offset: 0x0009CA0A
		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return this.ucs4Decoder.GetChars(bytes, byteIndex, byteCount, chars, charIndex);
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0009DE1E File Offset: 0x0009CA1E
		public override int GetMaxCharCount(int byteCount)
		{
			return (byteCount + 3) / 4;
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x00070238 File Offset: 0x0006EE38
		public override int CodePage
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0009DE25 File Offset: 0x0009CA25
		public override int GetCharCount(byte[] bytes)
		{
			return bytes.Length / 4;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0007140A File Offset: 0x0007000A
		public override Encoder GetEncoder()
		{
			return null;
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x0009DE2C File Offset: 0x0009CA2C
		internal static Encoding UCS4_Littleendian
		{
			get
			{
				return new Ucs4Encoding4321();
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x0009DE33 File Offset: 0x0009CA33
		internal static Encoding UCS4_Bigendian
		{
			get
			{
				return new Ucs4Encoding1234();
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0009DE3A File Offset: 0x0009CA3A
		internal static Encoding UCS4_2143
		{
			get
			{
				return new Ucs4Encoding2143();
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x0009DE41 File Offset: 0x0009CA41
		internal static Encoding UCS4_3412
		{
			get
			{
				return new Ucs4Encoding3412();
			}
		}

		// Token: 0x040004DA RID: 1242
		internal Ucs4Decoder ucs4Decoder;
	}
}
