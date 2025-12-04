using System;
using System.Text;

namespace dnlib.IO
{
	// Token: 0x02000040 RID: 64
	internal sealed class EmptyDataStream : DataStream
	{
		// Token: 0x06000208 RID: 520 RVA: 0x000060E0 File Offset: 0x000042E0
		private EmptyDataStream()
		{
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000060E8 File Offset: 0x000042E8
		public unsafe override void ReadBytes(uint offset, void* destination, int length)
		{
			for (int i = 0; i < length; i++)
			{
				*(byte*)destination = 0;
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00006108 File Offset: 0x00004308
		public override void ReadBytes(uint offset, byte[] destination, int destinationIndex, int length)
		{
			for (int i = 0; i < length; i++)
			{
				destination[destinationIndex + i] = 0;
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00006128 File Offset: 0x00004328
		public override byte ReadByte(uint offset)
		{
			return 0;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000612B File Offset: 0x0000432B
		public override ushort ReadUInt16(uint offset)
		{
			return 0;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000612E File Offset: 0x0000432E
		public override uint ReadUInt32(uint offset)
		{
			return 0U;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00006131 File Offset: 0x00004331
		public override ulong ReadUInt64(uint offset)
		{
			return 0UL;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00006135 File Offset: 0x00004335
		public override float ReadSingle(uint offset)
		{
			return 0f;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000613C File Offset: 0x0000433C
		public override double ReadDouble(uint offset)
		{
			return 0.0;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00006147 File Offset: 0x00004347
		public override string ReadUtf16String(uint offset, int chars)
		{
			return string.Empty;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000614E File Offset: 0x0000434E
		public override string ReadString(uint offset, int length, Encoding encoding)
		{
			return string.Empty;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00006155 File Offset: 0x00004355
		public override bool TryGetOffsetOf(uint offset, uint endOffset, byte value, out uint valueOffset)
		{
			valueOffset = 0U;
			return false;
		}

		// Token: 0x04000124 RID: 292
		public static readonly DataStream Instance = new EmptyDataStream();
	}
}
