using System;
using System.Runtime.InteropServices;
using System.Text;

namespace dnlib.IO
{
	// Token: 0x02000037 RID: 55
	internal sealed class AlignedNativeMemoryDataStream : DataStream
	{
		// Token: 0x0600017F RID: 383 RVA: 0x00004E2C File Offset: 0x0000302C
		public unsafe AlignedNativeMemoryDataStream(byte* data)
		{
			this.data = data;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00004E3C File Offset: 0x0000303C
		public unsafe override void ReadBytes(uint offset, void* destination, int length)
		{
			byte* ptr = this.data + offset;
			byte* ptr2 = (byte*)destination;
			int num = length / 4;
			length %= 4;
			for (int i = 0; i < num; i++)
			{
				*ptr2 = *ptr;
				ptr2++;
				ptr++;
				*ptr2 = *ptr;
				ptr2++;
				ptr++;
				*ptr2 = *ptr;
				ptr2++;
				ptr++;
				*ptr2 = *ptr;
				ptr2++;
				ptr++;
			}
			int j = 0;
			while (j < length)
			{
				*ptr2 = *ptr;
				j++;
				ptr++;
				ptr2++;
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00004EB6 File Offset: 0x000030B6
		public unsafe override void ReadBytes(uint offset, byte[] destination, int destinationIndex, int length)
		{
			Marshal.Copy((IntPtr)((void*)(this.data + offset)), destination, destinationIndex, length);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00004ECF File Offset: 0x000030CF
		public unsafe override byte ReadByte(uint offset)
		{
			return this.data[offset];
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00004EDC File Offset: 0x000030DC
		public unsafe override ushort ReadUInt16(uint offset)
		{
			byte* ptr = this.data + offset;
			return (ushort)((int)(*(ptr++)) | (int)(*ptr) << 8);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00004F00 File Offset: 0x00003100
		public unsafe override uint ReadUInt32(uint offset)
		{
			byte* ptr = this.data + offset;
			return (uint)((int)(*(ptr++)) | (int)(*(ptr++)) << 8 | (int)(*(ptr++)) << 16 | (int)(*ptr) << 24);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00004F38 File Offset: 0x00003138
		public unsafe override ulong ReadUInt64(uint offset)
		{
			byte* ptr = this.data + offset;
			return (ulong)(*(ptr++)) | (ulong)(*(ptr++)) << 8 | (ulong)(*(ptr++)) << 16 | (ulong)(*(ptr++)) << 24 | (ulong)(*(ptr++)) << 32 | (ulong)(*(ptr++)) << 40 | (ulong)(*(ptr++)) << 48 | (ulong)(*ptr) << 56;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00004FA0 File Offset: 0x000031A0
		public unsafe override float ReadSingle(uint offset)
		{
			byte* ptr = this.data + offset;
			uint num = (uint)((int)(*(ptr++)) | (int)(*(ptr++)) << 8 | (int)(*(ptr++)) << 16 | (int)(*ptr) << 24);
			return *(float*)(&num);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00004FDC File Offset: 0x000031DC
		public unsafe override double ReadDouble(uint offset)
		{
			byte* ptr = this.data + offset;
			ulong num = (ulong)(*(ptr++)) | (ulong)(*(ptr++)) << 8 | (ulong)(*(ptr++)) << 16 | (ulong)(*(ptr++)) << 24 | (ulong)(*(ptr++)) << 32 | (ulong)(*(ptr++)) << 40 | (ulong)(*(ptr++)) << 48 | (ulong)(*ptr) << 56;
			return *(double*)(&num);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00005047 File Offset: 0x00003247
		public unsafe override string ReadUtf16String(uint offset, int chars)
		{
			return new string((char*)(this.data + offset), 0, chars);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00005059 File Offset: 0x00003259
		public unsafe override string ReadString(uint offset, int length, Encoding encoding)
		{
			return new string((sbyte*)(this.data + offset), 0, length, encoding);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000506C File Offset: 0x0000326C
		public unsafe override bool TryGetOffsetOf(uint offset, uint endOffset, byte value, out uint valueOffset)
		{
			byte* ptr = this.data;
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

		// Token: 0x04000117 RID: 279
		private unsafe readonly byte* data;
	}
}
