using System;
using System.Runtime.InteropServices;
using System.Text;

namespace dnlib.IO
{
	// Token: 0x02000048 RID: 72
	internal sealed class UnalignedNativeMemoryDataStream : DataStream
	{
		// Token: 0x06000243 RID: 579 RVA: 0x00006848 File Offset: 0x00004A48
		public unsafe UnalignedNativeMemoryDataStream(byte* data)
		{
			this.data = data;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00006858 File Offset: 0x00004A58
		public unsafe override void ReadBytes(uint offset, void* destination, int length)
		{
			byte* ptr = this.data + offset;
			byte* ptr2 = (byte*)destination;
			int num = length / 4;
			length %= 4;
			for (int i = 0; i < num; i++)
			{
				*(int*)ptr2 = (int)(*(uint*)ptr);
				ptr2 += 4;
				ptr += 4;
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

		// Token: 0x06000245 RID: 581 RVA: 0x000068AE File Offset: 0x00004AAE
		public unsafe override void ReadBytes(uint offset, byte[] destination, int destinationIndex, int length)
		{
			Marshal.Copy((IntPtr)((void*)(this.data + offset)), destination, destinationIndex, length);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x000068C7 File Offset: 0x00004AC7
		public unsafe override byte ReadByte(uint offset)
		{
			return this.data[offset];
		}

		// Token: 0x06000247 RID: 583 RVA: 0x000068D3 File Offset: 0x00004AD3
		public unsafe override ushort ReadUInt16(uint offset)
		{
			return *(ushort*)(this.data + offset);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x000068DF File Offset: 0x00004ADF
		public unsafe override uint ReadUInt32(uint offset)
		{
			return *(uint*)(this.data + offset);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x000068EB File Offset: 0x00004AEB
		public unsafe override ulong ReadUInt64(uint offset)
		{
			return (ulong)(*(long*)(this.data + offset));
		}

		// Token: 0x0600024A RID: 586 RVA: 0x000068F7 File Offset: 0x00004AF7
		public unsafe override float ReadSingle(uint offset)
		{
			return *(float*)(this.data + offset);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00006903 File Offset: 0x00004B03
		public unsafe override double ReadDouble(uint offset)
		{
			return *(double*)(this.data + offset);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000690F File Offset: 0x00004B0F
		public unsafe override Guid ReadGuid(uint offset)
		{
			return *(Guid*)(this.data + offset);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000691F File Offset: 0x00004B1F
		public unsafe override string ReadUtf16String(uint offset, int chars)
		{
			return new string((char*)(this.data + offset), 0, chars);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00006931 File Offset: 0x00004B31
		public unsafe override string ReadString(uint offset, int length, Encoding encoding)
		{
			return new string((sbyte*)(this.data + offset), 0, length, encoding);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00006944 File Offset: 0x00004B44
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

		// Token: 0x04000137 RID: 311
		private unsafe readonly byte* data;
	}
}
