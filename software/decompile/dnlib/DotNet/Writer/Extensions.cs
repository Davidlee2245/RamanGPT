using System;
using System.IO;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000171 RID: 369
	public static class Extensions
	{
		// Token: 0x060013CA RID: 5066 RVA: 0x000359D4 File Offset: 0x00033BD4
		public static void WriteZeroes(this DataWriter writer, int count)
		{
			while (count >= 8)
			{
				writer.WriteUInt64(0UL);
				count -= 8;
			}
			for (int i = 0; i < count; i++)
			{
				writer.WriteByte(0);
			}
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x00035A08 File Offset: 0x00033C08
		public static void VerifyWriteTo(this IChunk chunk, DataWriter writer)
		{
			long position = writer.Position;
			chunk.WriteTo(writer);
			if (writer.Position - position != (long)((ulong)chunk.GetFileLength()))
			{
				Extensions.VerifyWriteToThrow(chunk);
			}
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x00035A3A File Offset: 0x00033C3A
		private static void VerifyWriteToThrow(IChunk chunk)
		{
			throw new IOException("Did not write all bytes: " + chunk.GetType().FullName);
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x00035A56 File Offset: 0x00033C56
		internal static void WriteDataDirectory(this DataWriter writer, IChunk chunk)
		{
			if (chunk == null || chunk.GetVirtualSize() == 0U)
			{
				writer.WriteUInt64(0UL);
				return;
			}
			writer.WriteUInt32((uint)chunk.RVA);
			writer.WriteUInt32(chunk.GetVirtualSize());
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x00035A84 File Offset: 0x00033C84
		internal static void WriteDebugDirectory(this DataWriter writer, DebugDirectory chunk)
		{
			if (chunk == null || chunk.GetVirtualSize() == 0U)
			{
				writer.WriteUInt64(0UL);
				return;
			}
			writer.WriteUInt32((uint)chunk.RVA);
			writer.WriteUInt32((uint)(chunk.Count * 28));
		}
	}
}
