using System;
using System.Collections;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200030A RID: 778
	internal sealed class ByteArrayHexBufferStream : HexBufferStream
	{
		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x0006A262 File Offset: 0x00068462
		public override bool IsVolatile
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x0006A265 File Offset: 0x00068465
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06001AE5 RID: 6885 RVA: 0x0006A268 File Offset: 0x00068468
		public override HexSpan Span { get; }

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x0006A270 File Offset: 0x00068470
		public override string Name { get; }

		// Token: 0x14000083 RID: 131
		// (add) Token: 0x06001AE7 RID: 6887 RVA: 0x0006A278 File Offset: 0x00068478
		// (remove) Token: 0x06001AE8 RID: 6888 RVA: 0x0006A27A File Offset: 0x0006847A
		public override event EventHandler<HexBufferStreamSpanInvalidatedEventArgs> BufferStreamSpanInvalidated
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x0006A27C File Offset: 0x0006847C
		public ByteArrayHexBufferStream(byte[] data, string name)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this.Span = new HexSpan(0, (ulong)((long)data.Length));
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.Name = name;
			this.data = data;
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x0006A2CE File Offset: 0x000684CE
		public override HexSpanInfo GetSpanInfo(HexPosition position)
		{
			return base.GetSpanInfo(position, new HexSpan(HexPosition.Zero, (ulong)((long)this.data.Length)));
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x0006A2EC File Offset: 0x000684EC
		public override int TryReadByte(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos >= (ulong)((long)d.Length))
			{
				return -1;
			}
			return (int)d[(int)(checked((IntPtr)pos))];
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x0006A314 File Offset: 0x00068514
		public override byte ReadByte(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos >= (ulong)((long)d.Length))
			{
				return 0;
			}
			return d[(int)(checked((IntPtr)pos))];
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x0006A33C File Offset: 0x0006853C
		public override sbyte ReadSByte(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos >= (ulong)((long)d.Length))
			{
				return 0;
			}
			return (sbyte)d[(int)(checked((IntPtr)pos))];
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x0006A368 File Offset: 0x00068568
		public override short ReadInt16(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 1UL >= pos && pos + 1UL < (ulong)((long)d.Length))
			{
				return (short)(checked((int)d[(int)((IntPtr)pos)] | (int)d[(int)((IntPtr)(unchecked(pos + 1UL)))] << 8));
			}
			if (pos >= (ulong)((long)d.Length))
			{
				return 0;
			}
			return (short)d[(int)(checked((IntPtr)pos))];
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x0006A3B0 File Offset: 0x000685B0
		public override ushort ReadUInt16(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 1UL >= pos && pos + 1UL < (ulong)((long)d.Length))
			{
				return (ushort)(checked((int)d[(int)((IntPtr)pos)] | (int)d[(int)((IntPtr)(unchecked(pos + 1UL)))] << 8));
			}
			if (pos >= (ulong)((long)d.Length))
			{
				return 0;
			}
			return (ushort)d[(int)(checked((IntPtr)pos))];
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x0006A3F8 File Offset: 0x000685F8
		public override int ReadInt32(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 3UL < pos)
			{
				return 0;
			}
			if (pos + 3UL >= (ulong)((long)d.Length))
			{
				int res = 0;
				if (pos < (ulong)((long)d.Length))
				{
					res = (int)d[(int)(checked((IntPtr)pos))];
				}
				if (pos + 1UL < (ulong)((long)d.Length))
				{
					res |= (int)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))] << 8;
				}
				if (pos + 2UL < (ulong)((long)d.Length))
				{
					res |= (int)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))] << 16;
				}
				return res;
			}
			return checked((int)d[(int)((IntPtr)pos)] | (int)d[(int)((IntPtr)(unchecked(pos + 1UL)))] << 8 | (int)d[(int)((IntPtr)(unchecked(pos + 2UL)))] << 16 | (int)d[(int)((IntPtr)(unchecked(pos + 3UL)))] << 24);
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x0006A484 File Offset: 0x00068684
		public override uint ReadUInt32(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 3UL < pos)
			{
				return 0U;
			}
			if (pos + 3UL >= (ulong)((long)d.Length))
			{
				int res = 0;
				if (pos < (ulong)((long)d.Length))
				{
					res = (int)d[(int)(checked((IntPtr)pos))];
				}
				if (pos + 1UL < (ulong)((long)d.Length))
				{
					res |= (int)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))] << 8;
				}
				if (pos + 2UL < (ulong)((long)d.Length))
				{
					res |= (int)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))] << 16;
				}
				return (uint)res;
			}
			return (uint)(checked((int)d[(int)((IntPtr)pos)] | (int)d[(int)((IntPtr)(unchecked(pos + 1UL)))] << 8 | (int)d[(int)((IntPtr)(unchecked(pos + 2UL)))] << 16 | (int)d[(int)((IntPtr)(unchecked(pos + 3UL)))] << 24));
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x0006A510 File Offset: 0x00068710
		public override long ReadInt64(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 7UL < pos)
			{
				return 0L;
			}
			if (pos + 7UL >= (ulong)((long)d.Length))
			{
				long res = 0L;
				if (pos < (ulong)((long)d.Length))
				{
					res = (long)((ulong)d[(int)(checked((IntPtr)pos))]);
				}
				if (pos + 1UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))]) << 8);
				}
				if (pos + 2UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))]) << 16);
				}
				if (pos + 3UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 3UL))))]) << 24);
				}
				if (pos + 4UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 4UL))))]) << 32);
				}
				if (pos + 5UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 5UL))))]) << 40);
				}
				if (pos + 6UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 6UL))))]) << 48);
				}
				return res;
			}
			return (long)((ulong)d[(int)(checked((IntPtr)pos))] | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))] << 8 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))] << 16 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 3UL))))] << 24 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 4UL))))] << 32 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 5UL))))] << 40 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 6UL))))] << 48 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 7UL))))] << 56);
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x0006A634 File Offset: 0x00068834
		public override ulong ReadUInt64(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 7UL < pos)
			{
				return 0UL;
			}
			if (pos + 7UL >= (ulong)((long)d.Length))
			{
				ulong res = 0UL;
				if (pos < (ulong)((long)d.Length))
				{
					res = (ulong)d[(int)(checked((IntPtr)pos))];
				}
				if (pos + 1UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))] << 8;
				}
				if (pos + 2UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))] << 16;
				}
				if (pos + 3UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 3UL))))] << 24;
				}
				if (pos + 4UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 4UL))))] << 32;
				}
				if (pos + 5UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 5UL))))] << 40;
				}
				if (pos + 6UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 6UL))))] << 48;
				}
				return res;
			}
			return (ulong)d[(int)(checked((IntPtr)pos))] | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))] << 8 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))] << 16 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 3UL))))] << 24 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 4UL))))] << 32 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 5UL))))] << 40 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 6UL))))] << 48 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 7UL))))] << 56;
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x0006A758 File Offset: 0x00068958
		public unsafe override float ReadSingle(HexPosition position)
		{
			int v = this.ReadInt32(position);
			return *(float*)(&v);
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x0006A774 File Offset: 0x00068974
		public unsafe override double ReadDouble(HexPosition position)
		{
			long v = this.ReadInt64(position);
			return *(double*)(&v);
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x0006A790 File Offset: 0x00068990
		public override short ReadInt16BigEndian(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 1UL >= pos && pos + 1UL < (ulong)((long)d.Length))
			{
				return (short)(checked((int)d[(int)((IntPtr)(unchecked(pos + 1UL)))] | (int)d[(int)((IntPtr)pos)] << 8));
			}
			if (pos >= (ulong)((long)d.Length))
			{
				return 0;
			}
			return (short)(d[(int)(checked((IntPtr)pos))] << 8);
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x0006A7DC File Offset: 0x000689DC
		public override ushort ReadUInt16BigEndian(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 1UL >= pos && pos + 1UL < (ulong)((long)d.Length))
			{
				return (ushort)(checked((int)d[(int)((IntPtr)(unchecked(pos + 1UL)))] | (int)d[(int)((IntPtr)pos)] << 8));
			}
			if (pos >= (ulong)((long)d.Length))
			{
				return 0;
			}
			return (ushort)(d[(int)(checked((IntPtr)pos))] << 8);
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x0006A828 File Offset: 0x00068A28
		public override int ReadInt32BigEndian(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 3UL < pos)
			{
				return 0;
			}
			if (pos + 3UL >= (ulong)((long)d.Length))
			{
				int res = 0;
				if (pos < (ulong)((long)d.Length))
				{
					res = (int)d[(int)(checked((IntPtr)pos))] << 24;
				}
				if (pos + 1UL < (ulong)((long)d.Length))
				{
					res |= (int)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))] << 16;
				}
				if (pos + 2UL < (ulong)((long)d.Length))
				{
					res |= (int)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))] << 8;
				}
				return res;
			}
			return checked((int)d[(int)((IntPtr)(unchecked(pos + 3UL)))] | (int)d[(int)((IntPtr)(unchecked(pos + 2UL)))] << 8 | (int)d[(int)((IntPtr)(unchecked(pos + 1UL)))] << 16 | (int)d[(int)((IntPtr)pos)] << 24);
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x0006A8B8 File Offset: 0x00068AB8
		public override uint ReadUInt32BigEndian(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 3UL < pos)
			{
				return 0U;
			}
			if (pos + 3UL >= (ulong)((long)d.Length))
			{
				int res = 0;
				if (pos < (ulong)((long)d.Length))
				{
					res = (int)d[(int)(checked((IntPtr)pos))] << 24;
				}
				if (pos + 1UL < (ulong)((long)d.Length))
				{
					res |= (int)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))] << 16;
				}
				if (pos + 2UL < (ulong)((long)d.Length))
				{
					res |= (int)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))] << 8;
				}
				return (uint)res;
			}
			return (uint)(checked((int)d[(int)((IntPtr)(unchecked(pos + 3UL)))] | (int)d[(int)((IntPtr)(unchecked(pos + 2UL)))] << 8 | (int)d[(int)((IntPtr)(unchecked(pos + 1UL)))] << 16 | (int)d[(int)((IntPtr)pos)] << 24));
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x0006A948 File Offset: 0x00068B48
		public override long ReadInt64BigEndian(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 7UL < pos)
			{
				return 0L;
			}
			if (pos + 7UL >= (ulong)((long)d.Length))
			{
				long res = 0L;
				if (pos < (ulong)((long)d.Length))
				{
					res = (long)((long)((ulong)d[(int)(checked((IntPtr)pos))]) << 56);
				}
				if (pos + 1UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))]) << 48);
				}
				if (pos + 2UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))]) << 40);
				}
				if (pos + 3UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 3UL))))]) << 32);
				}
				if (pos + 4UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 4UL))))]) << 24);
				}
				if (pos + 5UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 5UL))))]) << 16);
				}
				if (pos + 6UL < (ulong)((long)d.Length))
				{
					res |= (long)((long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 6UL))))]) << 8);
				}
				return res;
			}
			return (long)((ulong)d[(int)(checked((IntPtr)(unchecked(pos + 7UL))))] | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 6UL))))] << 8 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 5UL))))] << 16 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 4UL))))] << 24 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 3UL))))] << 32 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))] << 40 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))] << 48 | (ulong)d[(int)(checked((IntPtr)pos))] << 56);
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x0006AA70 File Offset: 0x00068C70
		public override ulong ReadUInt64BigEndian(HexPosition position)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos + 7UL < pos)
			{
				return 0UL;
			}
			if (pos + 7UL >= (ulong)((long)d.Length))
			{
				ulong res = 0UL;
				if (pos < (ulong)((long)d.Length))
				{
					res = (ulong)d[(int)(checked((IntPtr)pos))] << 56;
				}
				if (pos + 1UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))] << 48;
				}
				if (pos + 2UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))] << 40;
				}
				if (pos + 3UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 3UL))))] << 32;
				}
				if (pos + 4UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 4UL))))] << 24;
				}
				if (pos + 5UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 5UL))))] << 16;
				}
				if (pos + 6UL < (ulong)((long)d.Length))
				{
					res |= (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 6UL))))] << 8;
				}
				return res;
			}
			return (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 7UL))))] | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 6UL))))] << 8 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 5UL))))] << 16 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 4UL))))] << 24 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 3UL))))] << 32 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 2UL))))] << 40 | (ulong)d[(int)(checked((IntPtr)(unchecked(pos + 1UL))))] << 48 | (ulong)d[(int)(checked((IntPtr)pos))] << 56;
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x0006AB98 File Offset: 0x00068D98
		public unsafe override float ReadSingleBigEndian(HexPosition position)
		{
			int v = this.ReadInt32BigEndian(position);
			return *(float*)(&v);
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x0006ABB4 File Offset: 0x00068DB4
		public unsafe override double ReadDoubleBigEndian(HexPosition position)
		{
			long v = this.ReadInt64BigEndian(position);
			return *(double*)(&v);
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x0006ABD0 File Offset: 0x00068DD0
		public override byte[] ReadBytes(HexPosition position, long length)
		{
			byte[] res = new byte[length];
			this.ReadBytes(position, res, 0L, (long)res.Length);
			return res;
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x0006ABF4 File Offset: 0x00068DF4
		public override void ReadBytes(HexPosition position, byte[] destination, long destinationIndex, long length)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos >= (ulong)((long)d.Length))
			{
				ByteArrayHexBufferStream.Clear(destination, destinationIndex, length);
				return;
			}
			long bytesLeft = (long)d.Length - (long)pos;
			long validBytes = (length <= bytesLeft) ? length : bytesLeft;
			Array.Copy(d, (long)pos, destination, destinationIndex, validBytes);
			length -= validBytes;
			if (length > 0L)
			{
				ByteArrayHexBufferStream.Clear(destination, destinationIndex + validBytes, length);
			}
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x0006AC54 File Offset: 0x00068E54
		private static void Clear(byte[] array, long index, long length)
		{
			if (length == 0L)
			{
				return;
			}
			if (index <= 2147483647L && length <= 2147483647L && index + length - 1L <= 2147483647L)
			{
				Array.Clear(array, (int)index, (int)length);
				return;
			}
			long i = index;
			for (;;)
			{
				long num = length;
				length = num - 1L;
				if (num <= 0L)
				{
					break;
				}
				long num2 = i;
				i = num2 + 1L;
				array[(int)(checked((IntPtr)num2))] = 0;
			}
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x0006ACAC File Offset: 0x00068EAC
		public override HexBytes ReadHexBytes(HexPosition position, long length)
		{
			if (length == 0L)
			{
				return HexBytes.Empty;
			}
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos >= (ulong)((long)d.Length))
			{
				return new HexBytes(new byte[length], false);
			}
			byte[] ary = new byte[length];
			if (pos + (ulong)length > (ulong)((long)d.Length))
			{
				BitArray bitArray = new BitArray((length > 2147483647L) ? int.MaxValue : ((int)length));
				long len = (long)d.Length - (long)pos;
				Array.Copy(d, (long)pos, ary, 0L, len);
				long bits = (len > 2147483647L) ? 2147483647L : len;
				for (long i = 0L; i < bits; i += 1L)
				{
					bitArray.Set((int)i, true);
				}
				return new HexBytes(ary, bitArray);
			}
			Array.Copy(d, (long)pos, ary, 0L, length);
			return new HexBytes(ary);
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x0006AD6C File Offset: 0x00068F6C
		public override void Write(HexPosition position, byte[] source, long sourceIndex, long length)
		{
			ulong pos = position.ToUInt64();
			byte[] d = this.data;
			if (pos >= (ulong)((long)d.Length))
			{
				return;
			}
			long bytesLeft = (long)d.Length - (long)pos;
			long validBytes = (length <= bytesLeft) ? length : bytesLeft;
			Array.Copy(source, sourceIndex, d, (long)pos, validBytes);
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x0006ADAA File Offset: 0x00068FAA
		protected override void DisposeCore()
		{
			this.data = null;
		}

		// Token: 0x04000A14 RID: 2580
		private byte[] data;
	}
}
