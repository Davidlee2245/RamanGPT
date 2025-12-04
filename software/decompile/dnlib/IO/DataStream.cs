using System;
using System.Text;

namespace dnlib.IO
{
	// Token: 0x0200003E RID: 62
	public abstract class DataStream
	{
		// Token: 0x060001F7 RID: 503
		public unsafe abstract void ReadBytes(uint offset, void* destination, int length);

		// Token: 0x060001F8 RID: 504
		public abstract void ReadBytes(uint offset, byte[] destination, int destinationIndex, int length);

		// Token: 0x060001F9 RID: 505
		public abstract byte ReadByte(uint offset);

		// Token: 0x060001FA RID: 506
		public abstract ushort ReadUInt16(uint offset);

		// Token: 0x060001FB RID: 507
		public abstract uint ReadUInt32(uint offset);

		// Token: 0x060001FC RID: 508
		public abstract ulong ReadUInt64(uint offset);

		// Token: 0x060001FD RID: 509
		public abstract float ReadSingle(uint offset);

		// Token: 0x060001FE RID: 510
		public abstract double ReadDouble(uint offset);

		// Token: 0x060001FF RID: 511 RVA: 0x00005FC4 File Offset: 0x000041C4
		public virtual Guid ReadGuid(uint offset)
		{
			return new Guid(this.ReadUInt32(offset), this.ReadUInt16(offset + 4U), this.ReadUInt16(offset + 6U), this.ReadByte(offset + 8U), this.ReadByte(offset + 9U), this.ReadByte(offset + 10U), this.ReadByte(offset + 11U), this.ReadByte(offset + 12U), this.ReadByte(offset + 13U), this.ReadByte(offset + 14U), this.ReadByte(offset + 15U));
		}

		// Token: 0x06000200 RID: 512
		public abstract string ReadUtf16String(uint offset, int chars);

		// Token: 0x06000201 RID: 513
		public abstract string ReadString(uint offset, int length, Encoding encoding);

		// Token: 0x06000202 RID: 514
		public abstract bool TryGetOffsetOf(uint offset, uint endOffset, byte value, out uint valueOffset);
	}
}
