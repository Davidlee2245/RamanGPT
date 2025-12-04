using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001B8 RID: 440
	internal static class WriterUtils
	{
		// Token: 0x0600180C RID: 6156 RVA: 0x0004C11C File Offset: 0x0004A31C
		public static uint WriteCompressedUInt32(this DataWriter writer, IWriterError helper, uint value)
		{
			if (value > 536870911U)
			{
				helper.Error("UInt32 value is too big and can't be compressed");
				value = 536870911U;
			}
			writer.WriteCompressedUInt32(value);
			return value;
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x0004C140 File Offset: 0x0004A340
		public static int WriteCompressedInt32(this DataWriter writer, IWriterError helper, int value)
		{
			if (value < -268435456)
			{
				helper.Error("Int32 value is too small and can't be compressed.");
				value = -268435456;
			}
			else if (value > 268435455)
			{
				helper.Error("Int32 value is too big and can't be compressed.");
				value = 268435455;
			}
			writer.WriteCompressedInt32(value);
			return value;
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x0004C180 File Offset: 0x0004A380
		public static void Write(this DataWriter writer, IWriterError helper, UTF8String s)
		{
			if (UTF8String.IsNull(s))
			{
				helper.Error("UTF8String is null");
				s = UTF8String.Empty;
			}
			writer.WriteCompressedUInt32(helper, (uint)s.DataLength);
			writer.WriteBytes(s.Data);
		}
	}
}
