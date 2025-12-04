using System;
using System.Collections;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000311 RID: 785
	internal sealed class HexCachedBufferStreamImpl : HexCachedBufferStream
	{
		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001B8E RID: 7054 RVA: 0x0006D157 File Offset: 0x0006B357
		public override HexSpan Span
		{
			get
			{
				return this.simpleStream.Span;
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001B8F RID: 7055 RVA: 0x0006D164 File Offset: 0x0006B364
		public override string Name
		{
			get
			{
				return this.simpleStream.Name;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x0006D171 File Offset: 0x0006B371
		public override bool IsReadOnly
		{
			get
			{
				return this.simpleStream.IsReadOnly;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x0006D17E File Offset: 0x0006B37E
		public override bool IsVolatile
		{
			get
			{
				return this.simpleStream.IsVolatile;
			}
		}

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x06001B92 RID: 7058 RVA: 0x0006D18C File Offset: 0x0006B38C
		// (remove) Token: 0x06001B93 RID: 7059 RVA: 0x0006D1C4 File Offset: 0x0006B3C4
		public override event EventHandler<HexBufferStreamSpanInvalidatedEventArgs> BufferStreamSpanInvalidated;

		// Token: 0x06001B94 RID: 7060 RVA: 0x0006D1FC File Offset: 0x0006B3FC
		public HexCachedBufferStreamImpl(HexSimpleBufferStream simpleStream, bool disposeStream)
		{
			this.lockObj = new object();
			if (simpleStream == null)
			{
				throw new ArgumentNullException("simpleStream");
			}
			this.simpleStream = simpleStream;
			this.disposeStream = disposeStream;
			this.pageSize = simpleStream.PageSize;
			if (this.pageSize == 0UL || !HexCachedBufferStreamImpl.IsPowerOfTwo(this.pageSize))
			{
				this.pageSize = 4096UL;
			}
			if (this.pageSize > 4096UL)
			{
				this.pageSize = 4096UL;
			}
			if (this.pageSize < 512UL)
			{
				this.pageSize = 512UL;
			}
			this.pageSizeMask = this.pageSize - 1UL;
			int numCachedPages = (int)((16384UL + this.pageSizeMask) / this.pageSize);
			this.cachedPages = new HexCachedBufferStreamImpl.CachedPage[numCachedPages];
			for (int i = 0; i < this.cachedPages.Length; i++)
			{
				this.cachedPages[i] = new HexCachedBufferStreamImpl.CachedPage(i, (int)this.pageSize);
			}
		}

		// Token: 0x06001B95 RID: 7061 RVA: 0x0006D2F1 File Offset: 0x0006B4F1
		private static bool IsPowerOfTwo(ulong v)
		{
			return v != 0UL && (v & v - 1UL) == 0UL;
		}

		// Token: 0x06001B96 RID: 7062 RVA: 0x0006D304 File Offset: 0x0006B504
		private HexCachedBufferStreamImpl.CachedPage GetCachedPage_NoLock(HexPosition position)
		{
			ulong pageOffset = position.ToUInt64() & ~this.pageSizeMask;
			for (int i = 0; i < this.cachedPages.Length; i++)
			{
				HexCachedBufferStreamImpl.CachedPage cp = this.cachedPages[(i + this.lastHitIndex) % this.cachedPages.Length];
				if (cp.IsInitialized && cp.Offset == pageOffset)
				{
					return cp;
				}
			}
			HexCachedBufferStreamImpl.CachedPage foundCp = null;
			for (int j = 0; j < this.cachedPages.Length; j++)
			{
				HexCachedBufferStreamImpl.CachedPage cp2 = this.cachedPages[(j + this.lastHitIndex) % this.cachedPages.Length];
				if (!cp2.IsInitialized)
				{
					foundCp = cp2;
					break;
				}
			}
			if (foundCp == null)
			{
				foundCp = this.cachedPages[(this.lastHitIndex + 1) % this.cachedPages.Length];
			}
			this.lastHitIndex = foundCp.Index;
			this.Initialize_NoLock(foundCp, pageOffset);
			return foundCp;
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x0006D3D4 File Offset: 0x0006B5D4
		private void Initialize_NoLock(HexCachedBufferStreamImpl.CachedPage cp, ulong pageOffset)
		{
			int sizeRead = (int)this.simpleStream.Read(pageOffset, cp.Data, 0L, (long)cp.Data.Length).ToUInt64();
			cp.DataSize = sizeRead;
			cp.Offset = pageOffset;
			cp.IsInitialized = true;
			if (sizeRead != cp.Data.Length)
			{
				Array.Clear(cp.Data, sizeRead, cp.Data.Length - sizeRead);
			}
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x0006D444 File Offset: 0x0006B644
		private void InvalidateCore(HexSpan span)
		{
			if (span.IsEmpty)
			{
				return;
			}
			ulong startPage = span.Start.ToUInt64() & ~this.pageSizeMask;
			ulong endPage = span.End.ToUInt64() - 1UL & ~this.pageSizeMask;
			object obj = this.lockObj;
			lock (obj)
			{
				for (int i = 0; i < this.cachedPages.Length; i++)
				{
					HexCachedBufferStreamImpl.CachedPage cp = this.cachedPages[i];
					if (cp.IsInitialized && startPage <= cp.Offset && cp.Offset <= endPage)
					{
						cp.IsInitialized = false;
					}
				}
			}
		}

		// Token: 0x06001B99 RID: 7065 RVA: 0x0006D504 File Offset: 0x0006B704
		public override HexSpanInfo GetSpanInfo(HexPosition position)
		{
			return this.simpleStream.GetSpanInfo(position);
		}

		// Token: 0x06001B9A RID: 7066 RVA: 0x0006D514 File Offset: 0x0006B714
		public override int TryReadByte(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			int result;
			lock (obj)
			{
				HexCachedBufferStreamImpl.CachedPage cp = this.GetCachedPage_NoLock(position);
				if (index >= cp.DataSize)
				{
					result = -1;
				}
				else
				{
					result = (int)cp.Data[index];
				}
			}
			return result;
		}

		// Token: 0x06001B9B RID: 7067 RVA: 0x0006D580 File Offset: 0x0006B780
		private byte[] ReadSlow(HexPosition position, int size)
		{
			byte[] slowBuf = new byte[size];
			for (int i = 0; i < size; i++)
			{
				int b = (int)this.ReadByte(position);
				position += 1;
				slowBuf[i] = (byte)((b < 0) ? 0 : b);
			}
			return slowBuf;
		}

		// Token: 0x06001B9C RID: 7068 RVA: 0x0006D5C4 File Offset: 0x0006B7C4
		public override byte ReadByte(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			byte result;
			lock (obj)
			{
				HexCachedBufferStreamImpl.CachedPage cp = this.GetCachedPage_NoLock(position);
				if (index >= cp.DataSize)
				{
					result = 0;
				}
				else
				{
					result = cp.Data[index];
				}
			}
			return result;
		}

		// Token: 0x06001B9D RID: 7069 RVA: 0x0006D630 File Offset: 0x0006B830
		public override sbyte ReadSByte(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			sbyte result;
			lock (obj)
			{
				HexCachedBufferStreamImpl.CachedPage cp = this.GetCachedPage_NoLock(position);
				if (index >= cp.DataSize)
				{
					result = 0;
				}
				else
				{
					result = (sbyte)cp.Data[index];
				}
			}
			return result;
		}

		// Token: 0x06001B9E RID: 7070 RVA: 0x0006D6A0 File Offset: 0x0006B8A0
		public override short ReadInt16(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			short result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 1 < data.Length)
				{
					result = (short)((int)data[index] | (int)data[index + 1] << 8);
				}
				else
				{
					result = BitConverter.ToInt16(this.ReadSlow(position, 2), 0);
				}
			}
			return result;
		}

		// Token: 0x06001B9F RID: 7071 RVA: 0x0006D724 File Offset: 0x0006B924
		public override ushort ReadUInt16(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			ushort result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 1 < data.Length)
				{
					result = (ushort)((int)data[index] | (int)data[index + 1] << 8);
				}
				else
				{
					result = BitConverter.ToUInt16(this.ReadSlow(position, 2), 0);
				}
			}
			return result;
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x0006D7A8 File Offset: 0x0006B9A8
		public override int ReadInt32(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			int result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 3 < data.Length)
				{
					result = ((int)data[index] | (int)data[index + 1] << 8 | (int)data[index + 2] << 16 | (int)data[index + 3] << 24);
				}
				else
				{
					result = BitConverter.ToInt32(this.ReadSlow(position, 4), 0);
				}
			}
			return result;
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x0006D83C File Offset: 0x0006BA3C
		public override uint ReadUInt32(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			uint result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 3 < data.Length)
				{
					result = (uint)((int)data[index] | (int)data[index + 1] << 8 | (int)data[index + 2] << 16 | (int)data[index + 3] << 24);
				}
				else
				{
					result = BitConverter.ToUInt32(this.ReadSlow(position, 4), 0);
				}
			}
			return result;
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x0006D8D0 File Offset: 0x0006BAD0
		public override long ReadInt64(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			long result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 7 < data.Length)
				{
					result = (long)((ulong)data[index] | (ulong)data[index + 1] << 8 | (ulong)data[index + 2] << 16 | (ulong)data[index + 3] << 24 | (ulong)data[index + 4] << 32 | (ulong)data[index + 5] << 40 | (ulong)data[index + 6] << 48 | (ulong)data[index + 7] << 56);
				}
				else
				{
					result = BitConverter.ToInt64(this.ReadSlow(position, 8), 0);
				}
			}
			return result;
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x0006D990 File Offset: 0x0006BB90
		public override ulong ReadUInt64(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			ulong result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 7 < data.Length)
				{
					result = ((ulong)data[index] | (ulong)data[index + 1] << 8 | (ulong)data[index + 2] << 16 | (ulong)data[index + 3] << 24 | (ulong)data[index + 4] << 32 | (ulong)data[index + 5] << 40 | (ulong)data[index + 6] << 48 | (ulong)data[index + 7] << 56);
				}
				else
				{
					result = BitConverter.ToUInt64(this.ReadSlow(position, 8), 0);
				}
			}
			return result;
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x0006DA50 File Offset: 0x0006BC50
		public unsafe override float ReadSingle(HexPosition position)
		{
			int v = this.ReadInt32(position);
			return *(float*)(&v);
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x0006DA6C File Offset: 0x0006BC6C
		public unsafe override double ReadDouble(HexPosition position)
		{
			long v = this.ReadInt64(position);
			return *(double*)(&v);
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x0006DA88 File Offset: 0x0006BC88
		public override short ReadInt16BigEndian(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			short result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 1 >= data.Length)
				{
					data = this.ReadSlow(position, 2);
					index = 0;
				}
				result = (short)((int)data[index + 1] | (int)data[index] << 8);
			}
			return result;
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x0006DB04 File Offset: 0x0006BD04
		public override ushort ReadUInt16BigEndian(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			ushort result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 1 >= data.Length)
				{
					data = this.ReadSlow(position, 2);
					index = 0;
				}
				result = (ushort)((int)data[index + 1] | (int)data[index] << 8);
			}
			return result;
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x0006DB80 File Offset: 0x0006BD80
		public override int ReadInt32BigEndian(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			int result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 3 >= data.Length)
				{
					data = this.ReadSlow(position, 4);
					index = 0;
				}
				result = ((int)data[index + 3] | (int)data[index + 2] << 8 | (int)data[index + 1] << 16 | (int)data[index] << 24);
			}
			return result;
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x0006DC0C File Offset: 0x0006BE0C
		public override uint ReadUInt32BigEndian(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			uint result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 3 >= data.Length)
				{
					data = this.ReadSlow(position, 4);
					index = 0;
				}
				result = (uint)((int)data[index + 3] | (int)data[index + 2] << 8 | (int)data[index + 1] << 16 | (int)data[index] << 24);
			}
			return result;
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x0006DC98 File Offset: 0x0006BE98
		public override long ReadInt64BigEndian(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			long result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 7 >= data.Length)
				{
					data = this.ReadSlow(position, 8);
					index = 0;
				}
				result = (long)((ulong)data[index + 7] | (ulong)data[index + 6] << 8 | (ulong)data[index + 5] << 16 | (ulong)data[index + 4] << 24 | (ulong)data[index + 3] << 32 | (ulong)data[index + 2] << 40 | (ulong)data[index + 1] << 48 | (ulong)data[index] << 56);
			}
			return result;
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x0006DD50 File Offset: 0x0006BF50
		public override ulong ReadUInt64BigEndian(HexPosition position)
		{
			int index = (int)(position.ToUInt64() & this.pageSizeMask);
			object obj = this.lockObj;
			ulong result;
			lock (obj)
			{
				byte[] data = this.GetCachedPage_NoLock(position).Data;
				if (index + 7 >= data.Length)
				{
					data = this.ReadSlow(position, 8);
					index = 0;
				}
				result = ((ulong)data[index + 7] | (ulong)data[index + 6] << 8 | (ulong)data[index + 5] << 16 | (ulong)data[index + 4] << 24 | (ulong)data[index + 3] << 32 | (ulong)data[index + 2] << 40 | (ulong)data[index + 1] << 48 | (ulong)data[index] << 56);
			}
			return result;
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x0006DE08 File Offset: 0x0006C008
		public unsafe override float ReadSingleBigEndian(HexPosition position)
		{
			int v = this.ReadInt32BigEndian(position);
			return *(float*)(&v);
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x0006DE24 File Offset: 0x0006C024
		public unsafe override double ReadDoubleBigEndian(HexPosition position)
		{
			long v = this.ReadInt64BigEndian(position);
			return *(double*)(&v);
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x0006DE40 File Offset: 0x0006C040
		public override byte[] ReadBytes(HexPosition position, long length)
		{
			byte[] res = new byte[length];
			this.ReadBytes(position, res, 0L, (long)res.Length);
			return res;
		}

		// Token: 0x06001BAF RID: 7087 RVA: 0x0006DE64 File Offset: 0x0006C064
		public override void ReadBytes(HexPosition position, byte[] destination, long destinationIndex, long length)
		{
			object obj = this.lockObj;
			lock (obj)
			{
				while (length > 0L)
				{
					HexCachedBufferStreamImpl.CachedPage cp = this.GetCachedPage_NoLock(position);
					long srcIndex = (long)(position.ToUInt64() - cp.Offset);
					int partSize = (int)(this.pageSize - (ulong)srcIndex);
					if ((long)partSize > length)
					{
						partSize = (int)length;
					}
					Array.Copy(cp.Data, srcIndex, destination, destinationIndex, (long)partSize);
					position += (ulong)((long)partSize);
					length -= (long)partSize;
					destinationIndex += (long)partSize;
				}
			}
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x0006DF04 File Offset: 0x0006C104
		public override HexBytes ReadHexBytes(HexPosition position, long length)
		{
			if (length == 0L)
			{
				return HexBytes.Empty;
			}
			BitArray bitArray = null;
			byte[] destination = new byte[length];
			long destinationIndex = 0L;
			long invalidBytes = 0L;
			long validBytes = 0L;
			long bytesRead = 0L;
			HexPosition pos = position;
			object obj = this.lockObj;
			lock (obj)
			{
				while (length > 0L)
				{
					HexCachedBufferStreamImpl.CachedPage cp = this.GetCachedPage_NoLock(pos);
					long srcIndex = (long)(pos.ToUInt64() - cp.Offset);
					int partSize = (int)(this.pageSize - (ulong)srcIndex);
					if ((long)partSize > length)
					{
						partSize = (int)length;
					}
					if (srcIndex + (long)partSize > (long)cp.DataSize)
					{
						if (srcIndex >= (long)cp.DataSize && bytesRead == invalidBytes)
						{
							invalidBytes += (long)partSize;
						}
						else
						{
							if (bitArray == null)
							{
								bitArray = HexCachedBufferStreamImpl.CreateBitArray(destination, invalidBytes, bytesRead);
							}
							int validCount = cp.DataSize - (int)srcIndex;
							for (int i = 0; i < validCount; i++)
							{
								long j = bytesRead + (long)i;
								if (j > 2147483647L)
								{
									break;
								}
								bitArray.Set((int)j, true);
							}
						}
					}
					else if (bytesRead == validBytes)
					{
						validBytes += (long)partSize;
					}
					else
					{
						if (bitArray == null)
						{
							bitArray = HexCachedBufferStreamImpl.CreateBitArray(destination, invalidBytes, bytesRead);
						}
						for (int k = 0; k < partSize; k++)
						{
							long l = bytesRead + (long)k;
							if (l > 2147483647L)
							{
								break;
							}
							bitArray.Set((int)l, true);
						}
					}
					Array.Copy(cp.Data, srcIndex, destination, destinationIndex, (long)partSize);
					pos += (ulong)((long)partSize);
					length -= (long)partSize;
					destinationIndex += (long)partSize;
					bytesRead += (long)partSize;
				}
			}
			if (bitArray != null)
			{
				return new HexBytes(destination, bitArray);
			}
			if (invalidBytes == bytesRead)
			{
				return new HexBytes(destination, false);
			}
			return new HexBytes(destination);
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x0006E0C8 File Offset: 0x0006C2C8
		private static BitArray CreateBitArray(byte[] destination, long invalidBytes, long bytesRead)
		{
			BitArray bitArray = new BitArray((int)Math.Min(2147483647L, (long)destination.Length), false);
			long len = bytesRead - invalidBytes;
			for (long i = 0L; i < len; i += 1L)
			{
				long j = invalidBytes + i;
				if (j > 2147483647L)
				{
					break;
				}
				bitArray.Set((int)j, true);
			}
			return bitArray;
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x0006E114 File Offset: 0x0006C314
		public override void Write(HexPosition position, byte[] source, long sourceIndex, long length)
		{
			this.simpleStream.Write(position, source, sourceIndex, length);
			this.InvalidateCore(new HexSpan(position, (ulong)length));
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x0006E138 File Offset: 0x0006C338
		private void ClearAll()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				HexCachedBufferStreamImpl.CachedPage[] array = this.cachedPages;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].IsInitialized = false;
				}
				this.lastHitIndex = 0;
			}
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x0006E198 File Offset: 0x0006C398
		public override void Invalidate(HexSpan span)
		{
			if (span.Start <= this.Span.Start && span.End >= this.Span.End)
			{
				this.ClearAll();
			}
			else
			{
				this.InvalidateCore(span);
			}
			EventHandler<HexBufferStreamSpanInvalidatedEventArgs> bufferStreamSpanInvalidated = this.BufferStreamSpanInvalidated;
			if (bufferStreamSpanInvalidated == null)
			{
				return;
			}
			bufferStreamSpanInvalidated(this, new HexBufferStreamSpanInvalidatedEventArgs(span));
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x0006E203 File Offset: 0x0006C403
		public override void ClearCache()
		{
			this.simpleStream.ClearCache();
			this.ClearAll();
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x0006E216 File Offset: 0x0006C416
		protected override void DisposeCore()
		{
			if (this.disposeStream)
			{
				HexSimpleBufferStream hexSimpleBufferStream = this.simpleStream;
				if (hexSimpleBufferStream != null)
				{
					hexSimpleBufferStream.Dispose();
				}
			}
			this.simpleStream = null;
		}

		// Token: 0x04000A4E RID: 2638
		private const ulong DEFAULT_PAGE_SIZE = 4096UL;

		// Token: 0x04000A4F RID: 2639
		private const ulong MAX_PAGE_SIZE = 4096UL;

		// Token: 0x04000A50 RID: 2640
		private const ulong MIN_PAGE_SIZE = 512UL;

		// Token: 0x04000A51 RID: 2641
		private const ulong CACHE_SIZE = 16384UL;

		// Token: 0x04000A52 RID: 2642
		private HexSimpleBufferStream simpleStream;

		// Token: 0x04000A53 RID: 2643
		private readonly HexCachedBufferStreamImpl.CachedPage[] cachedPages;

		// Token: 0x04000A54 RID: 2644
		private int lastHitIndex;

		// Token: 0x04000A55 RID: 2645
		private readonly object lockObj;

		// Token: 0x04000A56 RID: 2646
		private readonly ulong pageSize;

		// Token: 0x04000A57 RID: 2647
		private readonly ulong pageSizeMask;

		// Token: 0x04000A58 RID: 2648
		private readonly bool disposeStream;

		// Token: 0x02000A12 RID: 2578
		private sealed class CachedPage
		{
			// Token: 0x06004154 RID: 16724 RVA: 0x000F36AD File Offset: 0x000F18AD
			public CachedPage(int index, int size)
			{
				this.Index = index;
				this.IsInitialized = false;
				this.Data = new byte[size];
			}

			// Token: 0x04001B7F RID: 7039
			public readonly int Index;

			// Token: 0x04001B80 RID: 7040
			public ulong Offset;

			// Token: 0x04001B81 RID: 7041
			public bool IsInitialized;

			// Token: 0x04001B82 RID: 7042
			public readonly byte[] Data;

			// Token: 0x04001B83 RID: 7043
			public int DataSize;
		}
	}
}
