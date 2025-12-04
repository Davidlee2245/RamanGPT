using System;
using System.IO;
using dnlib.W32Resources;

namespace dnlib.PE
{
	// Token: 0x0200002C RID: 44
	public static class PEExtensions
	{
		// Token: 0x06000130 RID: 304 RVA: 0x00004067 File Offset: 0x00002267
		public static ResourceData FindWin32ResourceData(this IPEImage self, ResourceName type, ResourceName name, ResourceName langId)
		{
			Win32Resources win32Resources = self.Win32Resources;
			if (win32Resources == null)
			{
				return null;
			}
			return win32Resources.Find(type, name, langId);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00004080 File Offset: 0x00002280
		internal static uint CalculatePECheckSum(this Stream stream, long length, long checkSumOffset)
		{
			if ((length & 1L) != 0L)
			{
				PEExtensions.ThrowInvalidOperationException("Invalid PE length");
			}
			byte[] buffer = new byte[(int)Math.Min(length, 8192L)];
			uint num = 0U;
			num = PEExtensions.CalculatePECheckSum(stream, checkSumOffset, num, buffer);
			stream.Position += 4L;
			num = PEExtensions.CalculatePECheckSum(stream, length - checkSumOffset - 4L, num, buffer);
			ulong num2 = (ulong)num + (ulong)length;
			return (uint)num2 + (uint)(num2 >> 32);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000040E8 File Offset: 0x000022E8
		private static uint CalculatePECheckSum(Stream stream, long length, uint checkSum, byte[] buffer)
		{
			int num3;
			for (long num = 0L; num < length; num += (long)num3)
			{
				int num2 = (int)Math.Min(length - num, (long)buffer.Length);
				num3 = stream.Read(buffer, 0, num2);
				if (num3 != num2)
				{
					PEExtensions.ThrowInvalidOperationException("Couldn't read all bytes");
				}
				int i = 0;
				while (i < num3)
				{
					checkSum += (uint)((int)buffer[i++] | (int)buffer[i++] << 8);
					checkSum = (uint)((ushort)(checkSum + (checkSum >> 16)));
				}
			}
			return checkSum;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00004150 File Offset: 0x00002350
		private static void ThrowInvalidOperationException(string message)
		{
			throw new InvalidOperationException(message);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00004158 File Offset: 0x00002358
		public static RVA AlignUp(this RVA rva, uint alignment)
		{
			return (RVA)(rva + alignment - (RVA)1U & ~(RVA)(alignment - 1U));
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00004164 File Offset: 0x00002364
		public static RVA AlignUp(this RVA rva, int alignment)
		{
			return (RVA)((ulong)rva + (ulong)((long)alignment) - 1UL & (ulong)((long)(~(long)(alignment - 1))));
		}
	}
}
