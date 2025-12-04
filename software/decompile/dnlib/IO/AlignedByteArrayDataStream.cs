using System;
using System.Runtime.InteropServices;
using System.Text;

namespace dnlib.IO
{
	// Token: 0x02000036 RID: 54
	internal sealed class AlignedByteArrayDataStream : DataStream
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00004B36 File Offset: 0x00002D36
		public AlignedByteArrayDataStream(byte[] data)
		{
			this.data = data;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00004B45 File Offset: 0x00002D45
		public unsafe override void ReadBytes(uint offset, void* destination, int length)
		{
			Marshal.Copy(this.data, (int)offset, (IntPtr)destination, length);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00004B5A File Offset: 0x00002D5A
		public override void ReadBytes(uint offset, byte[] destination, int destinationIndex, int length)
		{
			Array.Copy(this.data, (int)offset, destination, destinationIndex, length);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00004B6C File Offset: 0x00002D6C
		public override byte ReadByte(uint offset)
		{
			return this.data[(int)offset];
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00004B78 File Offset: 0x00002D78
		public override ushort ReadUInt16(uint offset)
		{
			byte[] array = this.data;
			byte[] array2 = array;
			int num = (int)(offset + 1U);
			return (ushort)(array2[(int)offset] | (int)array[num] << 8);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00004B9C File Offset: 0x00002D9C
		public override uint ReadUInt32(uint offset)
		{
			byte[] array = this.data;
			byte[] array2 = array;
			int num = (int)(offset + 1U);
			return (uint)(array2[(int)offset] | (int)array[num++] << 8 | (int)array[num++] << 16 | (int)array[num] << 24);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00004BD8 File Offset: 0x00002DD8
		public override ulong ReadUInt64(uint offset)
		{
			byte[] array = this.data;
			byte[] array2 = array;
			int num = (int)(offset + 1U);
			return array2[(int)offset] | (ulong)array[num++] << 8 | (ulong)array[num++] << 16 | (ulong)array[num++] << 24 | (ulong)array[num++] << 32 | (ulong)array[num++] << 40 | (ulong)array[num++] << 48 | (ulong)array[num] << 56;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00004C48 File Offset: 0x00002E48
		public unsafe override float ReadSingle(uint offset)
		{
			byte[] array = this.data;
			byte[] array2 = array;
			int num = (int)(offset + 1U);
			uint num2 = (uint)(array2[(int)offset] | (int)array[num++] << 8 | (int)array[num++] << 16 | (int)array[num] << 24);
			return *(float*)(&num2);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00004C88 File Offset: 0x00002E88
		public unsafe override double ReadDouble(uint offset)
		{
			byte[] array = this.data;
			byte[] array2 = array;
			int num = (int)(offset + 1U);
			ulong num2 = array2[(int)offset] | (ulong)array[num++] << 8 | (ulong)array[num++] << 16 | (ulong)array[num++] << 24 | (ulong)array[num++] << 32 | (ulong)array[num++] << 40 | (ulong)array[num++] << 48 | (ulong)array[num] << 56;
			return *(double*)(&num2);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00004CFC File Offset: 0x00002EFC
		public unsafe override string ReadUtf16String(uint offset, int chars)
		{
			byte[] array;
			byte* ptr;
			if ((array = this.data) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			return new string((char*)(ptr + offset), 0, chars);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00004D34 File Offset: 0x00002F34
		public unsafe override string ReadString(uint offset, int length, Encoding encoding)
		{
			byte[] array;
			byte* ptr;
			if ((array = this.data) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			return new string((sbyte*)(ptr + offset), 0, length, encoding);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00004D6C File Offset: 0x00002F6C
		public unsafe override bool TryGetOffsetOf(uint offset, uint endOffset, byte value, out uint valueOffset)
		{
			byte[] array;
			byte* ptr;
			if ((array = this.data) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			byte* ptr2 = ptr + offset;
			uint num = (endOffset - offset) / 4U;
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				if (*ptr2 == value)
				{
					valueOffset = (uint)((long)(ptr2 - ptr));
					return true;
				}
				ptr2++;
				if (*ptr2 == value)
				{
					valueOffset = (uint)((long)(ptr2 - ptr));
					return true;
				}
				ptr2++;
				if (*ptr2 == value)
				{
					valueOffset = (uint)((long)(ptr2 - ptr));
					return true;
				}
				ptr2++;
				if (*ptr2 == value)
				{
					valueOffset = (uint)((long)(ptr2 - ptr));
					return true;
				}
				ptr2++;
			}
			byte* ptr3 = ptr + endOffset;
			while (ptr2 != ptr3)
			{
				if (*ptr2 == value)
				{
					valueOffset = (uint)((long)(ptr2 - ptr));
					return true;
				}
				ptr2++;
			}
			valueOffset = 0U;
			return false;
		}

		// Token: 0x04000116 RID: 278
		private readonly byte[] data;
	}
}
