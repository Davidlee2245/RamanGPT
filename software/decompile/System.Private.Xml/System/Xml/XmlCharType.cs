using System;
using System.IO;
using System.Threading;

namespace System.Xml
{
	// Token: 0x020000EC RID: 236
	internal struct XmlCharType
	{
		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x0009B6A4 File Offset: 0x0009A2A4
		private static object StaticLock
		{
			get
			{
				if (XmlCharType.s_Lock == null)
				{
					object value = new object();
					Interlocked.CompareExchange<object>(ref XmlCharType.s_Lock, value, null);
				}
				return XmlCharType.s_Lock;
			}
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0009B6D0 File Offset: 0x0009A2D0
		private unsafe static void InitInstance()
		{
			object staticLock = XmlCharType.StaticLock;
			lock (staticLock)
			{
				if (XmlCharType.s_CharProperties == null)
				{
					UnmanagedMemoryStream unmanagedMemoryStream = (UnmanagedMemoryStream)typeof(XmlWriter).Assembly.GetManifestResourceStream("XmlCharType.bin");
					byte* positionPointer = unmanagedMemoryStream.PositionPointer;
					Thread.MemoryBarrier();
					XmlCharType.s_CharProperties = positionPointer;
				}
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0009B74C File Offset: 0x0009A34C
		private unsafe XmlCharType(byte* charProperties)
		{
			this.charProperties = charProperties;
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0009B755 File Offset: 0x0009A355
		public static XmlCharType Instance
		{
			get
			{
				if (XmlCharType.s_CharProperties == null)
				{
					XmlCharType.InitInstance();
				}
				return new XmlCharType(XmlCharType.s_CharProperties);
			}
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0009B773 File Offset: 0x0009A373
		public unsafe bool IsWhiteSpace(char ch)
		{
			return (this.charProperties[ch] & 1) > 0;
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0009B783 File Offset: 0x0009A383
		public unsafe bool IsNCNameSingleChar(char ch)
		{
			return (this.charProperties[ch] & 8) > 0;
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0009B793 File Offset: 0x0009A393
		public unsafe bool IsStartNCNameSingleChar(char ch)
		{
			return (this.charProperties[ch] & 4) > 0;
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0009B7A3 File Offset: 0x0009A3A3
		public bool IsNameSingleChar(char ch)
		{
			return this.IsNCNameSingleChar(ch) || ch == ':';
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0009B7B5 File Offset: 0x0009A3B5
		public unsafe bool IsCharData(char ch)
		{
			return (this.charProperties[ch] & 16) > 0;
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0009B7C6 File Offset: 0x0009A3C6
		public bool IsPubidChar(char ch)
		{
			return ch < '\u0080' && ((int)"␀\0ﾻ꿿￿蟿￾߿"[(int)(ch >> 4)] & 1 << (int)(ch & '\u000f')) != 0;
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0009B7EC File Offset: 0x0009A3EC
		internal unsafe bool IsTextChar(char ch)
		{
			return (this.charProperties[ch] & 64) > 0;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0009B7FD File Offset: 0x0009A3FD
		internal unsafe bool IsAttributeValueChar(char ch)
		{
			return (this.charProperties[ch] & 128) > 0;
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0009B811 File Offset: 0x0009A411
		public unsafe bool IsLetter(char ch)
		{
			return (this.charProperties[ch] & 2) > 0;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0009B821 File Offset: 0x0009A421
		public unsafe bool IsNCNameCharXml4e(char ch)
		{
			return (this.charProperties[ch] & 32) > 0;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0009B832 File Offset: 0x0009A432
		public bool IsStartNCNameCharXml4e(char ch)
		{
			return this.IsLetter(ch) || ch == '_';
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0009B844 File Offset: 0x0009A444
		public bool IsNameCharXml4e(char ch)
		{
			return this.IsNCNameCharXml4e(ch) || ch == ':';
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0009B856 File Offset: 0x0009A456
		public static bool IsDigit(char ch)
		{
			return XmlCharType.InRange((int)ch, 48, 57);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0009B862 File Offset: 0x0009A462
		internal static bool IsHighSurrogate(int ch)
		{
			return XmlCharType.InRange(ch, 55296, 56319);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0009B874 File Offset: 0x0009A474
		internal static bool IsLowSurrogate(int ch)
		{
			return XmlCharType.InRange(ch, 56320, 57343);
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0009B886 File Offset: 0x0009A486
		internal static bool IsSurrogate(int ch)
		{
			return XmlCharType.InRange(ch, 55296, 57343);
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0009B898 File Offset: 0x0009A498
		internal static int CombineSurrogateChar(int lowChar, int highChar)
		{
			return lowChar - 56320 | (highChar - 55296 << 10) + 65536;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0009B8B4 File Offset: 0x0009A4B4
		internal static void SplitSurrogateChar(int combinedChar, out char lowChar, out char highChar)
		{
			int num = combinedChar - 65536;
			lowChar = (char)(56320 + num % 1024);
			highChar = (char)(55296 + num / 1024);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0009B8E9 File Offset: 0x0009A4E9
		internal bool IsOnlyWhitespace(string str)
		{
			return this.IsOnlyWhitespaceWithPos(str) == -1;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0009B8F8 File Offset: 0x0009A4F8
		internal unsafe int IsOnlyWhitespaceWithPos(string str)
		{
			if (str != null)
			{
				for (int i = 0; i < str.Length; i++)
				{
					if ((this.charProperties[str[i]] & 1) == 0)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0009B930 File Offset: 0x0009A530
		internal unsafe int IsOnlyCharData(string str)
		{
			if (str != null)
			{
				for (int i = 0; i < str.Length; i++)
				{
					if ((this.charProperties[str[i]] & 16) == 0)
					{
						if (i + 1 >= str.Length || !XmlCharType.IsHighSurrogate((int)str[i]) || !XmlCharType.IsLowSurrogate((int)str[i + 1]))
						{
							return i;
						}
						i++;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0009B998 File Offset: 0x0009A598
		internal static bool IsOnlyDigits(string str, int startPos, int len)
		{
			for (int i = startPos; i < startPos + len; i++)
			{
				if (!XmlCharType.IsDigit(str[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0009B9C4 File Offset: 0x0009A5C4
		internal int IsPublicId(string str)
		{
			if (str != null)
			{
				for (int i = 0; i < str.Length; i++)
				{
					if (!this.IsPubidChar(str[i]))
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0009B9F7 File Offset: 0x0009A5F7
		private static bool InRange(int value, int start, int end)
		{
			return value - start <= end - start;
		}

		// Token: 0x040004BE RID: 1214
		private static object s_Lock;

		// Token: 0x040004BF RID: 1215
		private unsafe static volatile byte* s_CharProperties;

		// Token: 0x040004C0 RID: 1216
		internal unsafe byte* charProperties;
	}
}
