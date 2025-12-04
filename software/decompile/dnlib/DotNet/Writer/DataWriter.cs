using System;
using System.IO;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200016D RID: 365
	public sealed class DataWriter
	{
		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001399 RID: 5017 RVA: 0x00035010 File Offset: 0x00033210
		internal Stream InternalStream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x0600139A RID: 5018 RVA: 0x00035018 File Offset: 0x00033218
		// (set) Token: 0x0600139B RID: 5019 RVA: 0x00035025 File Offset: 0x00033225
		public long Position
		{
			get
			{
				return this.stream.Position;
			}
			set
			{
				this.stream.Position = value;
			}
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x00035033 File Offset: 0x00033233
		public DataWriter(Stream stream)
		{
			if (stream == null)
			{
				DataWriter.ThrowArgumentNullException("stream");
			}
			this.stream = stream;
			this.buffer = new byte[8];
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x0003505B File Offset: 0x0003325B
		private static void ThrowArgumentNullException(string paramName)
		{
			throw new ArgumentNullException(paramName);
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x00035063 File Offset: 0x00033263
		private static void ThrowArgumentOutOfRangeException(string message)
		{
			throw new ArgumentOutOfRangeException(message);
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x0003506B File Offset: 0x0003326B
		public void WriteBoolean(bool value)
		{
			this.stream.WriteByte(value ? 1 : 0);
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x0003507F File Offset: 0x0003327F
		public void WriteSByte(sbyte value)
		{
			this.stream.WriteByte((byte)value);
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x0003508E File Offset: 0x0003328E
		public void WriteByte(byte value)
		{
			this.stream.WriteByte(value);
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0003509C File Offset: 0x0003329C
		public void WriteInt16(short value)
		{
			byte[] array = this.buffer;
			array[0] = (byte)value;
			array[1] = (byte)(value >> 8);
			this.stream.Write(array, 0, 2);
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x000350CC File Offset: 0x000332CC
		public void WriteUInt16(ushort value)
		{
			byte[] array = this.buffer;
			array[0] = (byte)value;
			array[1] = (byte)(value >> 8);
			this.stream.Write(array, 0, 2);
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x000350FC File Offset: 0x000332FC
		public void WriteInt32(int value)
		{
			byte[] array = this.buffer;
			array[0] = (byte)value;
			array[1] = (byte)(value >> 8);
			array[2] = (byte)(value >> 16);
			array[3] = (byte)(value >> 24);
			this.stream.Write(array, 0, 4);
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x0003513C File Offset: 0x0003333C
		public void WriteUInt32(uint value)
		{
			byte[] array = this.buffer;
			array[0] = (byte)value;
			array[1] = (byte)(value >> 8);
			array[2] = (byte)(value >> 16);
			array[3] = (byte)(value >> 24);
			this.stream.Write(array, 0, 4);
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x0003517C File Offset: 0x0003337C
		public void WriteInt64(long value)
		{
			byte[] array = this.buffer;
			array[0] = (byte)value;
			array[1] = (byte)(value >> 8);
			array[2] = (byte)(value >> 16);
			array[3] = (byte)(value >> 24);
			array[4] = (byte)(value >> 32);
			array[5] = (byte)(value >> 40);
			array[6] = (byte)(value >> 48);
			array[7] = (byte)(value >> 56);
			this.stream.Write(array, 0, 8);
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x000351DC File Offset: 0x000333DC
		public void WriteUInt64(ulong value)
		{
			byte[] array = this.buffer;
			array[0] = (byte)value;
			array[1] = (byte)(value >> 8);
			array[2] = (byte)(value >> 16);
			array[3] = (byte)(value >> 24);
			array[4] = (byte)(value >> 32);
			array[5] = (byte)(value >> 40);
			array[6] = (byte)(value >> 48);
			array[7] = (byte)(value >> 56);
			this.stream.Write(array, 0, 8);
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x0003523C File Offset: 0x0003343C
		public unsafe void WriteSingle(float value)
		{
			uint num = *(uint*)(&value);
			byte[] array = this.buffer;
			array[0] = (byte)num;
			array[1] = (byte)(num >> 8);
			array[2] = (byte)(num >> 16);
			array[3] = (byte)(num >> 24);
			this.stream.Write(array, 0, 4);
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x00035280 File Offset: 0x00033480
		public unsafe void WriteDouble(double value)
		{
			ulong num = (ulong)(*(long*)(&value));
			byte[] array = this.buffer;
			array[0] = (byte)num;
			array[1] = (byte)(num >> 8);
			array[2] = (byte)(num >> 16);
			array[3] = (byte)(num >> 24);
			array[4] = (byte)(num >> 32);
			array[5] = (byte)(num >> 40);
			array[6] = (byte)(num >> 48);
			array[7] = (byte)(num >> 56);
			this.stream.Write(array, 0, 8);
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x000352E3 File Offset: 0x000334E3
		public void WriteBytes(byte[] source)
		{
			this.stream.Write(source, 0, source.Length);
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x000352F5 File Offset: 0x000334F5
		public void WriteBytes(byte[] source, int index, int length)
		{
			this.stream.Write(source, index, length);
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x00035308 File Offset: 0x00033508
		public void WriteCompressedUInt32(uint value)
		{
			Stream stream = this.stream;
			if (value <= 127U)
			{
				stream.WriteByte((byte)value);
				return;
			}
			if (value <= 16383U)
			{
				stream.WriteByte((byte)(value >> 8 | 128U));
				stream.WriteByte((byte)value);
				return;
			}
			if (value <= 536870911U)
			{
				byte[] array = this.buffer;
				array[0] = (byte)(value >> 24 | 192U);
				array[1] = (byte)(value >> 16);
				array[2] = (byte)(value >> 8);
				array[3] = (byte)value;
				stream.Write(array, 0, 4);
				return;
			}
			DataWriter.ThrowArgumentOutOfRangeException("UInt32 value can't be compressed");
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x00035390 File Offset: 0x00033590
		public void WriteCompressedInt32(int value)
		{
			Stream stream = this.stream;
			uint num = (uint)value >> 31;
			if (-64 <= value && value <= 63)
			{
				uint num2 = (uint)((value & 63) << 1 | (int)num);
				stream.WriteByte((byte)num2);
				return;
			}
			if (-8192 <= value && value <= 8191)
			{
				uint num3 = (uint)((value & 8191) << 1 | (int)num);
				stream.WriteByte((byte)(num3 >> 8 | 128U));
				stream.WriteByte((byte)num3);
				return;
			}
			if (-268435456 <= value && value <= 268435455)
			{
				uint num4 = (uint)((value & 268435455) << 1 | (int)num);
				byte[] array = this.buffer;
				array[0] = (byte)(num4 >> 24 | 192U);
				array[1] = (byte)(num4 >> 16);
				array[2] = (byte)(num4 >> 8);
				array[3] = (byte)num4;
				stream.Write(array, 0, 4);
				return;
			}
			DataWriter.ThrowArgumentOutOfRangeException("Int32 value can't be compressed");
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x0003545E File Offset: 0x0003365E
		public static int GetCompressedUInt32Length(uint value)
		{
			if (value <= 127U)
			{
				return 1;
			}
			if (value <= 16383U)
			{
				return 2;
			}
			if (value <= 536870911U)
			{
				return 4;
			}
			DataWriter.ThrowArgumentOutOfRangeException("UInt32 value can't be compressed");
			return 0;
		}

		// Token: 0x04000604 RID: 1540
		private readonly Stream stream;

		// Token: 0x04000605 RID: 1541
		private readonly byte[] buffer;

		// Token: 0x04000606 RID: 1542
		private const int BUFFER_LEN = 8;
	}
}
