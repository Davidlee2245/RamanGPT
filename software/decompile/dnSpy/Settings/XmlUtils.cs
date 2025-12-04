using System;
using System.Globalization;
using System.Text;

namespace dnSpy.Settings
{
	// Token: 0x020001E9 RID: 489
	internal static class XmlUtils
	{
		// Token: 0x060010BE RID: 4286 RVA: 0x0004A674 File Offset: 0x00048874
		public static string EscapeAttributeValue(string s)
		{
			if (s == null)
			{
				return null;
			}
			StringBuilder sb = new StringBuilder(s.Length);
			foreach (char c in s)
			{
				if (c < ' ' || c == '©')
				{
					sb.Append(string.Format("{0}{1:X4}", '©', (int)c));
				}
				else
				{
					sb.Append(c);
				}
			}
			return sb.ToString();
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0004A6EC File Offset: 0x000488EC
		public static string UnescapeAttributeValue(string s)
		{
			if (s == null)
			{
				return null;
			}
			if (s.IndexOf('©') < 0)
			{
				return s;
			}
			string[] parts = s.Split(new char[]
			{
				'©'
			});
			StringBuilder sb = new StringBuilder(s.Length);
			for (int i = 0; i < parts.Length; i++)
			{
				string p = parts[i];
				if (i == 0 || p.Length < 4)
				{
					sb.Append(p);
				}
				else
				{
					string hex = p.Substring(0, 4);
					string rest = p.Substring(4);
					int val = XmlUtils.ParseHex(hex);
					if (val >= 0)
					{
						sb.Append((char)val);
					}
					else
					{
						sb.Append(hex);
					}
					sb.Append(rest);
				}
			}
			return sb.ToString();
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0004A79C File Offset: 0x0004899C
		private static int ParseHex(string hex)
		{
			if (hex.Length != 4)
			{
				return -1;
			}
			if (!XmlUtils.IsHex(hex[0]) || !XmlUtils.IsHex(hex[1]) || !XmlUtils.IsHex(hex[2]) || !XmlUtils.IsHex(hex[3]))
			{
				return -1;
			}
			int val;
			if (int.TryParse(hex, NumberStyles.HexNumber, null, out val))
			{
				return val;
			}
			return -1;
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0004A801 File Offset: 0x00048A01
		private static bool IsHex(char c)
		{
			return ('0' <= c && c <= '9') || ('A' <= c && c <= 'F') || ('a' <= c && c <= 'f');
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0004A828 File Offset: 0x00048A28
		public static string FilterAttributeName(string s)
		{
			if (s == null || s.Length == 0)
			{
				return null;
			}
			if (!XmlUtils.IsValidFirstXmlAttrChar(s[0]))
			{
				return null;
			}
			for (int i = 1; i < s.Length; i++)
			{
				if (!XmlUtils.IsValidXmlAttrChar(s[i]))
				{
					return null;
				}
			}
			return s;
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0004A874 File Offset: 0x00048A74
		private static bool IsValidFirstXmlAttrChar(char c)
		{
			return c == '-' || c == '_' || c == '.' || ('A' <= c && c <= 'Z') || ('a' <= c && c <= 'z');
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0004A8A0 File Offset: 0x00048AA0
		private static bool IsValidXmlAttrChar(char c)
		{
			return c == '-' || c == '_' || c == '.' || ('0' <= c && c <= '9') || ('A' <= c && c <= 'Z') || ('a' <= c && c <= 'z');
		}

		// Token: 0x040006FD RID: 1789
		private const char ESCAPE_CHAR = '©';
	}
}
