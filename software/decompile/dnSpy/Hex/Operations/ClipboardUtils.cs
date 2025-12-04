using System;
using System.Runtime.InteropServices;
using System.Windows;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Operations
{
	// Token: 0x0200034D RID: 845
	internal static class ClipboardUtils
	{
		// Token: 0x06001D46 RID: 7494 RVA: 0x00071B90 File Offset: 0x0006FD90
		public static byte[] GetData(bool canBeEmpty)
		{
			string s;
			try
			{
				s = Clipboard.GetText();
			}
			catch (ExternalException)
			{
				return null;
			}
			if (s == null)
			{
				return null;
			}
			if (!canBeEmpty && s.Length == 0)
			{
				return null;
			}
			return ClipboardUtils.HexStringToByteArray(s);
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x00071BD4 File Offset: 0x0006FDD4
		private static byte[] HexStringToByteArray(string s)
		{
			if (s == null)
			{
				return null;
			}
			if (s.Length % 2 != 0)
			{
				return null;
			}
			byte[] bytes = new byte[s.Length / 2];
			for (int i = 0; i < s.Length; i += 2)
			{
				int hi = (s[i] == '?') ? 0 : ClipboardUtils.TryParseHexChar(s[i]);
				int lo = (s[i + 1] == '?') ? 0 : ClipboardUtils.TryParseHexChar(s[i + 1]);
				if (hi < 0 || lo < 0)
				{
					return null;
				}
				bytes[i / 2] = (byte)(hi << 4 | lo);
			}
			return bytes;
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x00071C61 File Offset: 0x0006FE61
		private static int TryParseHexChar(char c)
		{
			if ('0' <= c && c <= '9')
			{
				return (int)(c - '0');
			}
			if ('a' <= c && c <= 'f')
			{
				return (int)(c - 'a' + '\n');
			}
			if ('A' <= c && c <= 'F')
			{
				return (int)(c - 'A' + '\n');
			}
			return -1;
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x00071C98 File Offset: 0x0006FE98
		public static string ToHexString(HexBufferSpan span, bool upper)
		{
			if (span.IsDefault)
			{
				return null;
			}
			if (span.Length > 1073741823)
			{
				return null;
			}
			int totalByteLength = (int)span.Length.ToUInt64();
			char[] charArray = new char[totalByteLength * 2];
			int charArrayIndex = 0;
			byte[] buffer = new byte[Math.Min(4096, totalByteLength)];
			int pos = 0;
			while (pos < totalByteLength)
			{
				int bytesRead = Math.Min(totalByteLength - pos, buffer.Length);
				span.Buffer.ReadBytes(span.Start + pos, buffer, 0L, (long)bytesRead);
				pos += bytesRead;
				for (int i = 0; i < bytesRead; i++)
				{
					byte b = buffer[i];
					charArray[charArrayIndex++] = ClipboardUtils.NibbleToHex(b >> 4, upper);
					charArray[charArrayIndex++] = ClipboardUtils.NibbleToHex((int)(b & 15), upper);
				}
			}
			return new string(charArray);
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x00071D81 File Offset: 0x0006FF81
		internal static char NibbleToHex(int v, bool upper)
		{
			if (v <= 9)
			{
				return (char)(48 + v);
			}
			return (char)((upper ? 55 : 87) + v);
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x00071D9C File Offset: 0x0006FF9C
		public static string GetText(bool canBeEmpty)
		{
			string result;
			try
			{
				string s = Clipboard.GetText();
				result = ((!canBeEmpty && s.Length == 0) ? null : s);
			}
			catch (ExternalException)
			{
				result = null;
			}
			return result;
		}
	}
}
