using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using dnlib.DotNet.Writer;

namespace dnlib.IO
{
	// Token: 0x0200003A RID: 58
	[DebuggerDisplay("{StartOffset,h}-{EndOffset,h} Length={Length} BytesLeft={BytesLeft}")]
	public struct DataReader
	{
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000196 RID: 406 RVA: 0x000051C4 File Offset: 0x000033C4
		public readonly uint StartOffset
		{
			get
			{
				return this.startOffset;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000197 RID: 407 RVA: 0x000051CC File Offset: 0x000033CC
		public readonly uint EndOffset
		{
			get
			{
				return this.endOffset;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000198 RID: 408 RVA: 0x000051D4 File Offset: 0x000033D4
		public readonly uint Length
		{
			get
			{
				return this.endOffset - this.startOffset;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000199 RID: 409 RVA: 0x000051E3 File Offset: 0x000033E3
		// (set) Token: 0x0600019A RID: 410 RVA: 0x000051EB File Offset: 0x000033EB
		public uint CurrentOffset
		{
			readonly get
			{
				return this.currentOffset;
			}
			set
			{
				if (value < this.startOffset || value > this.endOffset)
				{
					DataReader.ThrowDataReaderException("Invalid new CurrentOffset");
				}
				this.currentOffset = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00005210 File Offset: 0x00003410
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000521F File Offset: 0x0000341F
		public uint Position
		{
			readonly get
			{
				return this.currentOffset - this.startOffset;
			}
			set
			{
				if (value > this.Length)
				{
					DataReader.ThrowDataReaderException("Invalid new Position");
				}
				this.currentOffset = this.startOffset + value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00005242 File Offset: 0x00003442
		public readonly uint BytesLeft
		{
			get
			{
				return this.endOffset - this.currentOffset;
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00005251 File Offset: 0x00003451
		public DataReader(DataStream stream, uint offset, uint length)
		{
			this.stream = stream;
			this.startOffset = offset;
			this.endOffset = offset + length;
			this.currentOffset = offset;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00005271 File Offset: 0x00003471
		[Conditional("DEBUG")]
		private readonly void VerifyState()
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00005273 File Offset: 0x00003473
		private static void ThrowNoMoreBytesLeft()
		{
			throw new DataReaderException("There's not enough bytes left to read");
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000527F File Offset: 0x0000347F
		private static void ThrowDataReaderException(string message)
		{
			throw new DataReaderException(message);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00005287 File Offset: 0x00003487
		private static void ThrowInvalidOperationException()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000528E File Offset: 0x0000348E
		private static void ThrowArgumentNullException(string paramName)
		{
			throw new ArgumentNullException(paramName);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00005296 File Offset: 0x00003496
		private static void ThrowInvalidArgument(string paramName)
		{
			throw new DataReaderException("Invalid argument value");
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000052A2 File Offset: 0x000034A2
		public void Reset()
		{
			this.currentOffset = this.startOffset;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000052B0 File Offset: 0x000034B0
		public readonly DataReader Slice(uint start, uint length)
		{
			if ((ulong)start + (ulong)length > (ulong)this.Length)
			{
				DataReader.ThrowInvalidArgument("length");
			}
			return new DataReader(this.stream, this.startOffset + start, length);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000052DE File Offset: 0x000034DE
		public readonly DataReader Slice(uint start)
		{
			if (start > this.Length)
			{
				DataReader.ThrowInvalidArgument("start");
			}
			return this.Slice(start, this.Length - start);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00005302 File Offset: 0x00003502
		public readonly DataReader Slice(int start, int length)
		{
			if (start < 0)
			{
				DataReader.ThrowInvalidArgument("start");
			}
			if (length < 0)
			{
				DataReader.ThrowInvalidArgument("length");
			}
			return this.Slice((uint)start, (uint)length);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00005328 File Offset: 0x00003528
		public readonly DataReader Slice(int start)
		{
			if (start < 0)
			{
				DataReader.ThrowInvalidArgument("start");
			}
			if (start > (int)this.Length)
			{
				DataReader.ThrowInvalidArgument("start");
			}
			return this.Slice((uint)start, this.Length - (uint)start);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000535A File Offset: 0x0000355A
		public readonly bool CanRead(int length)
		{
			return length >= 0 && length <= (int)this.BytesLeft;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000536E File Offset: 0x0000356E
		public readonly bool CanRead(uint length)
		{
			return length <= this.BytesLeft;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000537C File Offset: 0x0000357C
		public bool ReadBoolean()
		{
			return this.ReadByte() > 0;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00005387 File Offset: 0x00003587
		public char ReadChar()
		{
			return (char)this.ReadUInt16();
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000538F File Offset: 0x0000358F
		public sbyte ReadSByte()
		{
			return (sbyte)this.ReadByte();
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00005398 File Offset: 0x00003598
		public byte ReadByte()
		{
			uint num = this.currentOffset;
			if (num == this.endOffset)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			byte result = this.stream.ReadByte(num);
			this.currentOffset = num + 1U;
			return result;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000053CF File Offset: 0x000035CF
		public short ReadInt16()
		{
			return (short)this.ReadUInt16();
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000053D8 File Offset: 0x000035D8
		public ushort ReadUInt16()
		{
			uint num = this.currentOffset;
			if (this.endOffset - num < 2U)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			ushort result = this.stream.ReadUInt16(num);
			this.currentOffset = num + 2U;
			return result;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00005411 File Offset: 0x00003611
		public int ReadInt32()
		{
			return (int)this.ReadUInt32();
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000541C File Offset: 0x0000361C
		public uint ReadUInt32()
		{
			uint num = this.currentOffset;
			if (this.endOffset - num < 4U)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			uint result = this.stream.ReadUInt32(num);
			this.currentOffset = num + 4U;
			return result;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00005458 File Offset: 0x00003658
		internal byte Unsafe_ReadByte()
		{
			uint num = this.currentOffset;
			byte result = this.stream.ReadByte(num);
			this.currentOffset = num + 1U;
			return result;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00005484 File Offset: 0x00003684
		internal ushort Unsafe_ReadUInt16()
		{
			uint num = this.currentOffset;
			ushort result = this.stream.ReadUInt16(num);
			this.currentOffset = num + 2U;
			return result;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000054B0 File Offset: 0x000036B0
		internal uint Unsafe_ReadUInt32()
		{
			uint num = this.currentOffset;
			uint result = this.stream.ReadUInt32(num);
			this.currentOffset = num + 4U;
			return result;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000054D9 File Offset: 0x000036D9
		public long ReadInt64()
		{
			return (long)this.ReadUInt64();
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x000054E4 File Offset: 0x000036E4
		public ulong ReadUInt64()
		{
			uint num = this.currentOffset;
			if (this.endOffset - num < 8U)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			ulong result = this.stream.ReadUInt64(num);
			this.currentOffset = num + 8U;
			return result;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00005520 File Offset: 0x00003720
		public float ReadSingle()
		{
			uint num = this.currentOffset;
			if (this.endOffset - num < 4U)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			float result = this.stream.ReadSingle(num);
			this.currentOffset = num + 4U;
			return result;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000555C File Offset: 0x0000375C
		public double ReadDouble()
		{
			uint num = this.currentOffset;
			if (this.endOffset - num < 8U)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			double result = this.stream.ReadDouble(num);
			this.currentOffset = num + 8U;
			return result;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00005598 File Offset: 0x00003798
		public Guid ReadGuid()
		{
			uint num = this.currentOffset;
			if (this.endOffset - num < 16U)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			Guid result = this.stream.ReadGuid(num);
			this.currentOffset = num + 16U;
			return result;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000055D3 File Offset: 0x000037D3
		public decimal ReadDecimal()
		{
			return new decimal(new int[]
			{
				this.ReadInt32(),
				this.ReadInt32(),
				this.ReadInt32(),
				this.ReadInt32()
			});
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00005604 File Offset: 0x00003804
		public string ReadUtf16String(int chars)
		{
			if (chars < 0)
			{
				DataReader.ThrowInvalidArgument("chars");
			}
			if (chars == 0)
			{
				return string.Empty;
			}
			uint num = (uint)(chars * 2);
			uint num2 = this.currentOffset;
			if (this.endOffset - num2 < num)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			string result = (num == 0U) ? string.Empty : this.stream.ReadUtf16String(num2, chars);
			this.currentOffset = num2 + num;
			return result;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00005664 File Offset: 0x00003864
		public unsafe void ReadBytes(void* destination, int length)
		{
			if (destination == null && length != 0)
			{
				DataReader.ThrowArgumentNullException("destination");
			}
			if (length < 0)
			{
				DataReader.ThrowInvalidArgument("length");
			}
			if (length == 0)
			{
				return;
			}
			uint num = this.currentOffset;
			if (this.endOffset - num < (uint)length)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			this.stream.ReadBytes(num, destination, length);
			this.currentOffset = num + (uint)length;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000056C4 File Offset: 0x000038C4
		public void ReadBytes(byte[] destination, int destinationIndex, int length)
		{
			if (destination == null)
			{
				DataReader.ThrowArgumentNullException("destination");
			}
			if (destinationIndex < 0)
			{
				DataReader.ThrowInvalidArgument("destinationIndex");
			}
			if (length < 0)
			{
				DataReader.ThrowInvalidArgument("length");
			}
			if (length == 0)
			{
				return;
			}
			uint num = this.currentOffset;
			if (this.endOffset - num < (uint)length)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			this.stream.ReadBytes(num, destination, destinationIndex, length);
			this.currentOffset = num + (uint)length;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00005730 File Offset: 0x00003930
		public byte[] ReadBytes(int length)
		{
			if (length < 0)
			{
				DataReader.ThrowInvalidArgument("length");
			}
			if (length == 0)
			{
				return Array2.Empty<byte>();
			}
			byte[] array = new byte[length];
			this.ReadBytes(array, 0, length);
			return array;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00005768 File Offset: 0x00003968
		public bool TryReadCompressedUInt32(out uint value)
		{
			uint num = this.currentOffset;
			uint num2 = this.endOffset - num;
			if (num2 == 0U)
			{
				value = 0U;
				return false;
			}
			DataStream dataStream = this.stream;
			byte b = dataStream.ReadByte(num++);
			if ((b & 128) == 0)
			{
				value = (uint)b;
				this.currentOffset = num;
				return true;
			}
			if ((b & 192) == 128)
			{
				if (num2 < 2U)
				{
					value = 0U;
					return false;
				}
				value = (uint)((int)(b & 63) << 8 | (int)dataStream.ReadByte(num++));
				this.currentOffset = num;
				return true;
			}
			else
			{
				if (num2 < 4U)
				{
					value = 0U;
					return false;
				}
				value = (uint)((int)(b & 31) << 24 | (int)dataStream.ReadByte(num++) << 16 | (int)dataStream.ReadByte(num++) << 8 | (int)dataStream.ReadByte(num++));
				this.currentOffset = num;
				return true;
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000582C File Offset: 0x00003A2C
		public uint ReadCompressedUInt32()
		{
			uint result;
			if (!this.TryReadCompressedUInt32(out result))
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			return result;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000584C File Offset: 0x00003A4C
		public bool TryReadCompressedInt32(out int value)
		{
			uint num = this.currentOffset;
			uint num2 = this.endOffset - num;
			if (num2 == 0U)
			{
				value = 0;
				return false;
			}
			DataStream dataStream = this.stream;
			byte b = dataStream.ReadByte(num++);
			if ((b & 128) == 0)
			{
				if ((b & 1) != 0)
				{
					value = (-64 | b >> 1);
				}
				else
				{
					value = b >> 1;
				}
				this.currentOffset = num;
				return true;
			}
			if ((b & 192) == 128)
			{
				if (num2 < 2U)
				{
					value = 0;
					return false;
				}
				uint num3 = (uint)((int)(b & 63) << 8 | (int)dataStream.ReadByte(num++));
				if ((num3 & 1U) != 0U)
				{
					value = (int)(4294959104U | num3 >> 1);
				}
				else
				{
					value = (int)(num3 >> 1);
				}
				this.currentOffset = num;
				return true;
			}
			else
			{
				if ((b & 224) != 192)
				{
					value = 0;
					return false;
				}
				if (num2 < 4U)
				{
					value = 0;
					return false;
				}
				uint num4 = (uint)((int)(b & 31) << 24 | (int)dataStream.ReadByte(num++) << 16 | (int)dataStream.ReadByte(num++) << 8 | (int)dataStream.ReadByte(num++));
				if ((num4 & 1U) != 0U)
				{
					value = (int)(4026531840U | num4 >> 1);
				}
				else
				{
					value = (int)(num4 >> 1);
				}
				this.currentOffset = num;
				return true;
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00005968 File Offset: 0x00003B68
		public int ReadCompressedInt32()
		{
			int result;
			if (!this.TryReadCompressedInt32(out result))
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			return result;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00005988 File Offset: 0x00003B88
		public uint Read7BitEncodedUInt32()
		{
			uint num = 0U;
			int num2 = 0;
			for (int i = 0; i < 5; i++)
			{
				byte b = this.ReadByte();
				num |= (uint)((uint)(b & 127) << num2);
				if ((b & 128) == 0)
				{
					return num;
				}
				num2 += 7;
			}
			DataReader.ThrowDataReaderException("Invalid encoded UInt32");
			return 0U;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000059D2 File Offset: 0x00003BD2
		public int Read7BitEncodedInt32()
		{
			return (int)this.Read7BitEncodedUInt32();
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000059DA File Offset: 0x00003BDA
		public string ReadSerializedString()
		{
			return this.ReadSerializedString(Encoding.UTF8);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000059E8 File Offset: 0x00003BE8
		public string ReadSerializedString(Encoding encoding)
		{
			if (encoding == null)
			{
				DataReader.ThrowArgumentNullException("encoding");
			}
			int num = this.Read7BitEncodedInt32();
			if (num < 0)
			{
				DataReader.ThrowNoMoreBytesLeft();
			}
			if (num == 0)
			{
				return string.Empty;
			}
			return this.ReadString(num, encoding);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00005A24 File Offset: 0x00003C24
		public readonly byte[] ToArray()
		{
			int length = (int)this.Length;
			if (length < 0)
			{
				DataReader.ThrowInvalidOperationException();
			}
			if (length == 0)
			{
				return Array2.Empty<byte>();
			}
			byte[] array = new byte[length];
			this.stream.ReadBytes(this.startOffset, array, 0, array.Length);
			return array;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00005A68 File Offset: 0x00003C68
		public byte[] ReadRemainingBytes()
		{
			int bytesLeft = (int)this.BytesLeft;
			if (bytesLeft < 0)
			{
				DataReader.ThrowInvalidOperationException();
			}
			return this.ReadBytes(bytesLeft);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00005A8C File Offset: 0x00003C8C
		public byte[] TryReadBytesUntil(byte value)
		{
			uint num = this.currentOffset;
			uint num2 = this.endOffset;
			if (num == num2)
			{
				return null;
			}
			uint num3;
			if (!this.stream.TryGetOffsetOf(num, num2, value, out num3))
			{
				return null;
			}
			int num4 = (int)(num3 - num);
			if (num4 < 0)
			{
				return null;
			}
			return this.ReadBytes(num4);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00005AD2 File Offset: 0x00003CD2
		public string TryReadZeroTerminatedUtf8String()
		{
			return this.TryReadZeroTerminatedString(Encoding.UTF8);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00005AE0 File Offset: 0x00003CE0
		public string TryReadZeroTerminatedString(Encoding encoding)
		{
			if (encoding == null)
			{
				DataReader.ThrowArgumentNullException("encoding");
			}
			uint num = this.currentOffset;
			uint num2 = this.endOffset;
			if (num == num2)
			{
				return null;
			}
			uint num3;
			if (!this.stream.TryGetOffsetOf(num, num2, 0, out num3))
			{
				return null;
			}
			int num4 = (int)(num3 - num);
			if (num4 < 0)
			{
				return null;
			}
			string result = (num4 == 0) ? string.Empty : this.stream.ReadString(num, num4, encoding);
			this.currentOffset = num3 + 1U;
			return result;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00005B4D File Offset: 0x00003D4D
		public string ReadUtf8String(int byteCount)
		{
			return this.ReadString(byteCount, Encoding.UTF8);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00005B5C File Offset: 0x00003D5C
		public string ReadString(int byteCount, Encoding encoding)
		{
			if (byteCount < 0)
			{
				DataReader.ThrowInvalidArgument("byteCount");
			}
			if (encoding == null)
			{
				DataReader.ThrowArgumentNullException("encoding");
			}
			if (byteCount == 0)
			{
				return string.Empty;
			}
			if (byteCount > (int)this.Length)
			{
				DataReader.ThrowInvalidArgument("byteCount");
			}
			uint num = this.currentOffset;
			string result = this.stream.ReadString(num, byteCount, encoding);
			this.currentOffset = num + (uint)byteCount;
			return result;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00005BBE File Offset: 0x00003DBE
		public readonly Stream AsStream()
		{
			return new DataReaderStream(ref this);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00005BC6 File Offset: 0x00003DC6
		private readonly byte[] AllocTempBuffer()
		{
			return new byte[Math.Min(8192U, this.BytesLeft)];
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00005BDD File Offset: 0x00003DDD
		public void CopyTo(DataWriter destination)
		{
			if (destination == null)
			{
				DataReader.ThrowArgumentNullException("destination");
			}
			if (this.Position >= this.Length)
			{
				return;
			}
			this.CopyTo(destination.InternalStream, this.AllocTempBuffer());
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00005C0D File Offset: 0x00003E0D
		public void CopyTo(DataWriter destination, byte[] dataBuffer)
		{
			if (destination == null)
			{
				DataReader.ThrowArgumentNullException("destination");
			}
			this.CopyTo(destination.InternalStream, dataBuffer);
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00005C29 File Offset: 0x00003E29
		public void CopyTo(BinaryWriter destination)
		{
			if (destination == null)
			{
				DataReader.ThrowArgumentNullException("destination");
			}
			if (this.Position >= this.Length)
			{
				return;
			}
			this.CopyTo(destination.BaseStream, this.AllocTempBuffer());
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00005C59 File Offset: 0x00003E59
		public void CopyTo(BinaryWriter destination, byte[] dataBuffer)
		{
			if (destination == null)
			{
				DataReader.ThrowArgumentNullException("destination");
			}
			this.CopyTo(destination.BaseStream, dataBuffer);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00005C75 File Offset: 0x00003E75
		public void CopyTo(Stream destination)
		{
			if (destination == null)
			{
				DataReader.ThrowArgumentNullException("destination");
			}
			if (this.Position >= this.Length)
			{
				return;
			}
			this.CopyTo(destination, this.AllocTempBuffer());
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00005CA0 File Offset: 0x00003EA0
		public void CopyTo(Stream destination, byte[] dataBuffer)
		{
			if (destination == null)
			{
				DataReader.ThrowArgumentNullException("destination");
			}
			if (dataBuffer == null)
			{
				DataReader.ThrowArgumentNullException("dataBuffer");
			}
			if (this.Position >= this.Length)
			{
				return;
			}
			if (dataBuffer.Length == 0)
			{
				DataReader.ThrowInvalidArgument("dataBuffer");
			}
			uint num = this.BytesLeft;
			while (num > 0U)
			{
				int num2 = (int)Math.Min((uint)dataBuffer.Length, num);
				num -= (uint)num2;
				this.ReadBytes(dataBuffer, 0, num2);
				destination.Write(dataBuffer, 0, num2);
			}
		}

		// Token: 0x0400011C RID: 284
		private readonly DataStream stream;

		// Token: 0x0400011D RID: 285
		private readonly uint startOffset;

		// Token: 0x0400011E RID: 286
		private readonly uint endOffset;

		// Token: 0x0400011F RID: 287
		private uint currentOffset;
	}
}
