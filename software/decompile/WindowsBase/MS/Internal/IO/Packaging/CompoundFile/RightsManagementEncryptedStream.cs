using System;
using System.Collections.Generic;
using System.IO;
using System.Security.RightsManagement;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000E9 RID: 233
	internal class RightsManagementEncryptedStream : Stream
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0003EE03 File Offset: 0x0003D403
		public override bool CanRead
		{
			get
			{
				return this._baseStream != null && this._baseStream.CanRead && this._baseStream.CanSeek && this._cryptoProvider.CanDecrypt;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x0003EE34 File Offset: 0x0003D434
		public override bool CanSeek
		{
			get
			{
				return this._baseStream != null && this._baseStream.CanSeek;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x0003EE4C File Offset: 0x0003D44C
		public override bool CanWrite
		{
			get
			{
				return this._baseStream != null && this._baseStream.CanWrite && this._baseStream.CanRead && this._baseStream.CanSeek && this._cryptoProvider.CanDecrypt && this._cryptoProvider.CanEncrypt;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x0003EEA2 File Offset: 0x0003D4A2
		public override long Length
		{
			get
			{
				this.CheckDisposed();
				return this._streamCachedLength;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x0003EEB0 File Offset: 0x0003D4B0
		// (set) Token: 0x06000751 RID: 1873 RVA: 0x0003EEBE File Offset: 0x0003D4BE
		public override long Position
		{
			get
			{
				this.CheckDisposed();
				return this._streamPosition;
			}
			set
			{
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0003EEC9 File Offset: 0x0003D4C9
		public override void Flush()
		{
			this.CheckDisposed();
			this.FlushCache();
			this._baseStream.Flush();
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0003EEE4 File Offset: 0x0003D4E4
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckDisposed();
			checked
			{
				long num;
				switch (origin)
				{
				case SeekOrigin.Begin:
					num = offset;
					break;
				case SeekOrigin.Current:
					num = this._streamPosition + offset;
					break;
				case SeekOrigin.End:
					num = this.Length + offset;
					break;
				default:
					throw new ArgumentOutOfRangeException("origin", SR.Get("SeekOriginInvalid"));
				}
				if (num < 0L)
				{
					throw new ArgumentOutOfRangeException("offset", SR.Get("SeekNegative"));
				}
				this._streamPosition = num;
				return this._streamPosition;
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0003EF64 File Offset: 0x0003D564
		public override void SetLength(long newLength)
		{
			this.CheckDisposed();
			if (newLength < 0L)
			{
				throw new ArgumentOutOfRangeException("newLength", SR.Get("CannotMakeStreamLengthNegative"));
			}
			this._streamCachedLength = newLength;
			this.FlushLength();
			if (this._streamPosition > this.Length)
			{
				this._streamPosition = this.Length;
			}
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0003EFB8 File Offset: 0x0003D5B8
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			PackagingUtilities.VerifyStreamReadArgs(this, buffer, offset, count);
			int num = this.InternalRead(this._streamPosition, buffer, offset, count);
			this.FlushCacheIfNecessary();
			checked
			{
				this._streamPosition += unchecked((long)num);
				return num;
			}
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0003EFFC File Offset: 0x0003D5FC
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			PackagingUtilities.VerifyStreamWriteArgs(this, buffer, offset, count);
			this._writeCache.Seek(this.Position, SeekOrigin.Begin);
			this._writeCache.Write(buffer, offset, count);
			if (this._writeCache.Length > this.Length)
			{
				this.SetLength(this._writeCache.Length);
			}
			checked
			{
				this._streamPosition += unchecked((long)count);
				this.FlushCacheIfNecessary();
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0003F074 File Offset: 0x0003D674
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this._baseStream != null)
				{
					this.FlushCache();
					this._baseStream.Close();
					this._readCache.Close();
					this._writeCache.Close();
				}
			}
			finally
			{
				this._baseStream = null;
				this._readCache = null;
				this._writeCache = null;
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0003F0E4 File Offset: 0x0003D6E4
		internal RightsManagementEncryptedStream(Stream baseStream, CryptoProvider cryptoProvider)
		{
			if (!cryptoProvider.CanDecrypt)
			{
				throw new ArgumentException(SR.Get("CryptoProviderCanNotDecrypt"), "cryptoProvider");
			}
			if (!cryptoProvider.CanMergeBlocks)
			{
				throw new ArgumentException(SR.Get("CryptoProviderCanNotMergeBlocks"), "cryptoProvider");
			}
			this._baseStream = baseStream;
			this._cryptoProvider = cryptoProvider;
			this.ParseStreamLength();
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0003F18C File Offset: 0x0003D78C
		private void ParseStreamLength()
		{
			if (this._streamCachedLength < 0L)
			{
				this._baseStream.Seek(0L, SeekOrigin.Begin);
				byte[] array = new byte[8];
				int num = PackagingUtilities.ReliableRead(this._baseStream, array, 0, array.Length);
				if (num == 0)
				{
					this._streamOnDiskLength = 0L;
				}
				else
				{
					if (num < 8)
					{
						throw new FileFormatException(SR.Get("EncryptedDataStreamCorrupt"));
					}
					this._streamOnDiskLength = checked((long)BitConverter.ToUInt64(array, 0));
				}
				this._streamCachedLength = this._streamOnDiskLength;
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0003F208 File Offset: 0x0003D808
		private int InternalRead(long streamPosition, byte[] buffer, int offset, int count)
		{
			int num = count;
			checked
			{
				if (streamPosition + unchecked((long)count) > this.Length)
				{
					num = (int)(this.Length - streamPosition);
				}
				if (num <= 0)
				{
					return 0;
				}
				int num2 = this.ReadFromCache(this._writeCache, streamPosition, num, buffer, offset);
				if (num2 > 0)
				{
					return num2;
				}
				long num3 = this.FindOffsetOfNextAvailableBlockAfter(this._writeCache, streamPosition);
				if (num3 >= 0L && streamPosition + unchecked((long)num) > num3)
				{
					num = (int)(num3 - streamPosition);
				}
				num2 = this.ReadFromCache(this._readCache, streamPosition, num, buffer, offset);
				if (num2 > 0)
				{
					return num2;
				}
				long num4 = this.FindOffsetOfNextAvailableBlockAfter(this._readCache, streamPosition);
				if (num4 >= 0L && streamPosition + unchecked((long)num) > num4)
				{
					num = (int)(num4 - streamPosition);
				}
				this.FetchBlockIntoReadCache(streamPosition, num);
				return this.ReadFromCache(this._readCache, streamPosition, num, buffer, offset);
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0003F2C4 File Offset: 0x0003D8C4
		private int ReadFromCache(SparseMemoryStream cache, long start, int count, byte[] buffer, int bufferOffset)
		{
			IList<MemoryStreamBlock> memoryBlockCollection = cache.MemoryBlockCollection;
			bool flag;
			int index = this.FindIndexOfBlockAtOffset(cache, start, out flag);
			int result = 0;
			if (flag)
			{
				MemoryStreamBlock memoryStreamBlock = memoryBlockCollection[index];
				long num;
				long num2;
				PackagingUtilities.CalculateOverlap(memoryStreamBlock.Offset, memoryStreamBlock.Stream.Length, start, (long)count, out num, out num2);
				checked
				{
					if (num2 > 0L)
					{
						memoryStreamBlock.Stream.Seek(num - memoryStreamBlock.Offset, SeekOrigin.Begin);
						result = memoryStreamBlock.Stream.Read(buffer, bufferOffset, (int)num2);
					}
				}
			}
			return result;
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x0003F344 File Offset: 0x0003D944
		private int FindIndexOfBlockAtOffset(SparseMemoryStream cache, long start, out bool match)
		{
			if (cache.MemoryBlockCollection.Count == 0)
			{
				match = false;
				return 0;
			}
			if (this._comparisonBlock == null)
			{
				this._comparisonBlock = new MemoryStreamBlock(null, start);
			}
			else
			{
				this._comparisonBlock.Offset = start;
			}
			int num = cache.MemoryBlockCollection.BinarySearch(this._comparisonBlock);
			if (num < 0)
			{
				num = ~num;
				match = false;
			}
			else
			{
				match = true;
			}
			return num;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0003F3A8 File Offset: 0x0003D9A8
		private long FindOffsetOfNextAvailableBlockAfter(SparseMemoryStream cache, long start)
		{
			bool flag;
			int num = this.FindIndexOfBlockAtOffset(cache, start, out flag);
			if (num >= cache.MemoryBlockCollection.Count)
			{
				return -1L;
			}
			return cache.MemoryBlockCollection[num].Offset;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0003F3E4 File Offset: 0x0003D9E4
		private void FetchBlockIntoReadCache(long start, int count)
		{
			int blockSize = this._cryptoProvider.BlockSize;
			long num;
			long num2;
			RightsManagementEncryptedStream.CalcBlockData(start, (long)count, this._cryptoProvider.CanMergeBlocks, ref blockSize, out num, out num2);
			checked
			{
				this._baseStream.Seek(8L + num, SeekOrigin.Begin);
				int num3 = (int)(num2 * unchecked((long)blockSize));
				byte[] array = new byte[num3];
				int num4 = PackagingUtilities.ReliableRead(this._baseStream, array, 0, num3, this._cryptoProvider.BlockSize);
				if (num4 < this._cryptoProvider.BlockSize)
				{
					throw new FileFormatException(SR.Get("EncryptedDataStreamCorrupt"));
				}
				int num5 = this._cryptoProvider.BlockSize;
				int num6 = num4 / num5;
				if (this._cryptoProvider.CanMergeBlocks)
				{
					num5 *= num6;
					num6 = 1;
				}
				byte[] array2 = new byte[num5];
				this._readCache.Seek(num, SeekOrigin.Begin);
				for (long num7 = 0L; num7 < unchecked((long)num6); num7 += 1L)
				{
					Array.Copy(array, num7 * unchecked((long)num5), array2, 0L, unchecked((long)num5));
					byte[] buffer = this._cryptoProvider.Decrypt(array2);
					this._readCache.Write(buffer, 0, num5);
				}
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0003F4F4 File Offset: 0x0003DAF4
		private void FlushLength()
		{
			if (this._streamCachedLength >= 0L && this._streamCachedLength != this._streamOnDiskLength)
			{
				this._baseStream.Seek(0L, SeekOrigin.Begin);
				byte[] bytes = BitConverter.GetBytes((ulong)this._streamCachedLength);
				this._baseStream.Write(bytes, 0, bytes.Length);
				int blockSize = this._cryptoProvider.BlockSize;
				long length = checked(8L + RightsManagementEncryptedStream.GetBlockSpanCount(unchecked((long)blockSize), 0L, this._streamCachedLength) * unchecked((long)blockSize));
				this._baseStream.SetLength(length);
				this._streamOnDiskLength = this._streamCachedLength;
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0003F57E File Offset: 0x0003DB7E
		private static long GetBlockNo(long blockSize, long index)
		{
			return index / blockSize;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0003F583 File Offset: 0x0003DB83
		private static long GetBlockSpanCount(long blockSize, long index, long size)
		{
			if (size == 0L)
			{
				return 0L;
			}
			return checked(RightsManagementEncryptedStream.GetBlockNo(blockSize, index + size - 1L) - RightsManagementEncryptedStream.GetBlockNo(blockSize, index) + 1L);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0003F5A4 File Offset: 0x0003DBA4
		private static void CalcBlockData(long start, long size, bool canMergeBlocks, ref int blockSize, out long firstBlockOffset, out long blockCount)
		{
			long blockNo = RightsManagementEncryptedStream.GetBlockNo((long)blockSize, start);
			firstBlockOffset = checked(blockNo * unchecked((long)blockSize));
			blockCount = RightsManagementEncryptedStream.GetBlockSpanCount((long)blockSize, start, size);
			if (canMergeBlocks)
			{
				blockSize = checked((int)(unchecked((long)blockSize) * blockCount));
				blockCount = 1L;
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0003F5E2 File Offset: 0x0003DBE2
		private void CheckDisposed()
		{
			if (this._baseStream == null)
			{
				throw new ObjectDisposedException(null, SR.Get("StreamObjectDisposed"));
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0003F5FD File Offset: 0x0003DBFD
		private void FlushCacheIfNecessary()
		{
			if (checked(this._readCache.MemoryConsumption + this._writeCache.MemoryConsumption) > 16384L)
			{
				this.FlushCache();
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0003F624 File Offset: 0x0003DC24
		private void FlushCache()
		{
			this.FlushLength();
			long num = 0L;
			byte[] array = null;
			checked
			{
				foreach (MemoryStreamBlock memoryStreamBlock in this._writeCache.MemoryBlockCollection)
				{
					long num2 = memoryStreamBlock.Offset;
					long num3 = memoryStreamBlock.Stream.Length;
					if (num2 < num)
					{
						num3 = num2 + num3 - num;
						num2 = num;
					}
					if (num3 > 0L)
					{
						int blockSize = this._cryptoProvider.BlockSize;
						long num4;
						long num5;
						RightsManagementEncryptedStream.CalcBlockData(num2, num3, this._cryptoProvider.CanMergeBlocks, ref blockSize, out num4, out num5);
						int num6 = (int)(num5 * unchecked((long)blockSize));
						if (array == null || array.Length < num6)
						{
							array = new byte[Math.Max(4096, num6)];
						}
						int num7 = this.InternalReliableRead(num4, array, 0, num6);
						if (num7 < num6)
						{
							this.RandomFillUp(array, num7, num6 - num7);
						}
						byte[] buffer = this._cryptoProvider.Encrypt(array);
						this._baseStream.Seek(num4 + 8L, SeekOrigin.Begin);
						this._baseStream.Write(buffer, 0, num6);
						num = num4 + unchecked((long)num6);
					}
				}
				this._writeCache.SetLength(0L);
				this._readCache.SetLength(0L);
			}
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0003F770 File Offset: 0x0003DD70
		private int InternalReliableRead(long streamPosition, byte[] buffer, int offset, int count)
		{
			checked
			{
				int i;
				int num;
				for (i = 0; i < count; i += num)
				{
					num = this.InternalRead(streamPosition + unchecked((long)i), buffer, offset + i, count - i);
					if (num == 0)
					{
						break;
					}
				}
				return i;
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x0003F7A4 File Offset: 0x0003DDA4
		private void RandomFillUp(byte[] buffer, int offset, int count)
		{
			if (count == 0)
			{
				return;
			}
			if (this._random == null)
			{
				this._random = new Random();
			}
			if (this._randomBuffer == null || this._randomBuffer.Length < count)
			{
				this._randomBuffer = new byte[Math.Max(16, count)];
			}
			this._random.NextBytes(this._randomBuffer);
			Array.Copy(this._randomBuffer, 0, buffer, offset, count);
		}

		// Token: 0x04000D39 RID: 3385
		private Random _random;

		// Token: 0x04000D3A RID: 3386
		private Stream _baseStream;

		// Token: 0x04000D3B RID: 3387
		private long _streamCachedLength = -1L;

		// Token: 0x04000D3C RID: 3388
		private long _streamOnDiskLength = -1L;

		// Token: 0x04000D3D RID: 3389
		private long _streamPosition;

		// Token: 0x04000D3E RID: 3390
		private CryptoProvider _cryptoProvider;

		// Token: 0x04000D3F RID: 3391
		private const int _prefixLengthSize = 8;

		// Token: 0x04000D40 RID: 3392
		private byte[] _randomBuffer;

		// Token: 0x04000D41 RID: 3393
		private MemoryStreamBlock _comparisonBlock;

		// Token: 0x04000D42 RID: 3394
		private SparseMemoryStream _readCache = new SparseMemoryStream(2147483647L, long.MaxValue, false);

		// Token: 0x04000D43 RID: 3395
		private SparseMemoryStream _writeCache = new SparseMemoryStream(2147483647L, long.MaxValue, false);

		// Token: 0x04000D44 RID: 3396
		private const long _autoFlushHighWaterMark = 16384L;
	}
}
