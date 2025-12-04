using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000163 RID: 355
	public struct ArrayWriter
	{
		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x00033002 File Offset: 0x00031202
		public int Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0003300A File Offset: 0x0003120A
		public ArrayWriter(byte[] data)
		{
			this.data = data;
			this.position = 0;
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0003301C File Offset: 0x0003121C
		public void WriteSByte(sbyte value)
		{
			byte[] array = this.data;
			int num = this.position;
			this.position = num + 1;
			array[num] = (byte)value;
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x00033044 File Offset: 0x00031244
		public void WriteByte(byte value)
		{
			byte[] array = this.data;
			int num = this.position;
			this.position = num + 1;
			array[num] = value;
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0003306C File Offset: 0x0003126C
		public void WriteInt16(short value)
		{
			byte[] array = this.data;
			int num = this.position;
			this.position = num + 1;
			array[num] = (byte)value;
			byte[] array2 = this.data;
			num = this.position;
			this.position = num + 1;
			array2[num] = (byte)(value >> 8);
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x000330B0 File Offset: 0x000312B0
		public void WriteUInt16(ushort value)
		{
			byte[] array = this.data;
			int num = this.position;
			this.position = num + 1;
			array[num] = (byte)value;
			byte[] array2 = this.data;
			num = this.position;
			this.position = num + 1;
			array2[num] = (byte)(value >> 8);
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x000330F4 File Offset: 0x000312F4
		public unsafe void WriteInt32(int value)
		{
			int num = this.position;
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
			*(int*)(ptr + num) = value;
			array = null;
			this.position = num + 4;
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x00033138 File Offset: 0x00031338
		public unsafe void WriteUInt32(uint value)
		{
			int num = this.position;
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
			*(int*)(ptr + num) = (int)value;
			array = null;
			this.position = num + 4;
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x0003317C File Offset: 0x0003137C
		public unsafe void WriteInt64(long value)
		{
			int num = this.position;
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
			*(long*)(ptr + num) = value;
			array = null;
			this.position = num + 8;
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x000331C0 File Offset: 0x000313C0
		public unsafe void WriteUInt64(ulong value)
		{
			int num = this.position;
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
			*(long*)(ptr + num) = (long)value;
			array = null;
			this.position = num + 8;
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x00033204 File Offset: 0x00031404
		public unsafe void WriteSingle(float value)
		{
			int num = this.position;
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
			*(float*)(ptr + num) = value;
			array = null;
			this.position = num + 4;
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x00033248 File Offset: 0x00031448
		public unsafe void WriteDouble(double value)
		{
			int num = this.position;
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
			*(double*)(ptr + num) = value;
			array = null;
			this.position = num + 8;
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x00033289 File Offset: 0x00031489
		public void WriteBytes(byte[] source)
		{
			this.WriteBytes(source, 0, source.Length);
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x00033296 File Offset: 0x00031496
		public void WriteBytes(byte[] source, int index, int length)
		{
			Array.Copy(source, index, this.data, this.position, length);
			this.position += length;
		}

		// Token: 0x040005E1 RID: 1505
		private readonly byte[] data;

		// Token: 0x040005E2 RID: 1506
		private int position;
	}
}
