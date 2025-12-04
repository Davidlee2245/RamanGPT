using System;
using System.Runtime.InteropServices;
using System.Text;

namespace dnlib.IO
{
	// Token: 0x02000047 RID: 71
	internal sealed class UnalignedByteArrayDataStream : DataStream
	{
		// Token: 0x06000236 RID: 566 RVA: 0x000065C0 File Offset: 0x000047C0
		public UnalignedByteArrayDataStream(byte[] data)
		{
			this.data = data;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000065CF File Offset: 0x000047CF
		public unsafe override void ReadBytes(uint offset, void* destination, int length)
		{
			Marshal.Copy(this.data, (int)offset, (IntPtr)destination, length);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000065E4 File Offset: 0x000047E4
		public override void ReadBytes(uint offset, byte[] destination, int destinationIndex, int length)
		{
			Array.Copy(this.data, (int)offset, destination, destinationIndex, length);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000065F6 File Offset: 0x000047F6
		public override byte ReadByte(uint offset)
		{
			return this.data[(int)offset];
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00006600 File Offset: 0x00004800
		public override ushort ReadUInt16(uint offset)
		{
			byte[] array = this.data;
			byte[] array2 = array;
			int num = (int)(offset + 1U);
			return (ushort)(array2[(int)offset] | (int)array[num] << 8);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00006624 File Offset: 0x00004824
		public unsafe override uint ReadUInt32(uint offset)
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
			return *(uint*)(ptr + offset);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00006654 File Offset: 0x00004854
		public unsafe override ulong ReadUInt64(uint offset)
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
			return (ulong)(*(long*)(ptr + offset));
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00006684 File Offset: 0x00004884
		public unsafe override float ReadSingle(uint offset)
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
			return *(float*)(ptr + offset);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x000066B4 File Offset: 0x000048B4
		public unsafe override double ReadDouble(uint offset)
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
			return *(double*)(ptr + offset);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x000066E4 File Offset: 0x000048E4
		public unsafe override Guid ReadGuid(uint offset)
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
			return *(Guid*)(ptr + offset);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00006718 File Offset: 0x00004918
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

		// Token: 0x06000241 RID: 577 RVA: 0x00006750 File Offset: 0x00004950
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

		// Token: 0x06000242 RID: 578 RVA: 0x00006788 File Offset: 0x00004988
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

		// Token: 0x04000136 RID: 310
		private readonly byte[] data;
	}
}
