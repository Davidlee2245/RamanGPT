using System;
using System.Collections.Generic;
using System.IO;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000D3 RID: 211
	internal class SparseMemoryStream : Stream
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0003C7F2 File Offset: 0x0003ADF2
		public override bool CanRead
		{
			get
			{
				return !this._disposedFlag;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0003C7F2 File Offset: 0x0003ADF2
		public override bool CanSeek
		{
			get
			{
				return !this._disposedFlag;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0003C7F2 File Offset: 0x0003ADF2
		public override bool CanWrite
		{
			get
			{
				return !this._disposedFlag;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0003C7FD File Offset: 0x0003ADFD
		public override long Length
		{
			get
			{
				this.CheckDisposed();
				return this._currentStreamLength;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0003C80B File Offset: 0x0003AE0B
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x0003C819 File Offset: 0x0003AE19
		public override long Position
		{
			get
			{
				this.CheckDisposed();
				return this._currentStreamPosition;
			}
			set
			{
				this.CheckDisposed();
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0003C82C File Offset: 0x0003AE2C
		public override void SetLength(long newLength)
		{
			this.CheckDisposed();
			if (newLength < 0L)
			{
				throw new ArgumentOutOfRangeException("newLength");
			}
			if (this._currentStreamLength != newLength)
			{
				if (this._isolatedStorageMode)
				{
					object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
					lock (isolatedStorageFileLock)
					{
						this._isolatedStorageStream.SetLength(newLength);
						goto IL_F5;
					}
				}
				if (this._currentStreamLength > newLength)
				{
					int num = this._memoryStreamList.BinarySearch(this.GetSearchBlockForOffset(newLength));
					checked
					{
						if (num < 0)
						{
							num = ~num;
						}
						else
						{
							MemoryStreamBlock memoryStreamBlock = this._memoryStreamList[num];
							long num2 = newLength - memoryStreamBlock.Offset;
							if (num2 > 0L)
							{
								memoryStreamBlock.Stream.SetLength(num2);
								num++;
							}
						}
					}
					for (int i = num; i < this._memoryStreamList.Count; i++)
					{
						this._memoryStreamList[i].Stream.Close();
					}
					this._memoryStreamList.RemoveRange(num, this._memoryStreamList.Count - num);
				}
				IL_F5:
				this._currentStreamLength = newLength;
				if (this._currentStreamPosition > this._currentStreamLength)
				{
					this._currentStreamPosition = this._currentStreamLength;
				}
			}
			this.SwitchModeIfNecessary();
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0003C968 File Offset: 0x0003AF68
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckDisposed();
			long num = this._currentStreamPosition;
			checked
			{
				if (origin == SeekOrigin.Begin)
				{
					num = offset;
				}
				else if (origin == SeekOrigin.Current)
				{
					num += offset;
				}
				else
				{
					if (origin != SeekOrigin.End)
					{
						throw new ArgumentOutOfRangeException("origin");
					}
					num = this._currentStreamLength + offset;
				}
				if (num < 0L)
				{
					throw new ArgumentException(SR.Get("SeekNegative"));
				}
				this._currentStreamPosition = num;
				return this._currentStreamPosition;
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0003C9D0 File Offset: 0x0003AFD0
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			PackagingUtilities.VerifyStreamReadArgs(this, buffer, offset, count);
			if (count == 0)
			{
				return 0;
			}
			if (this._currentStreamLength <= this._currentStreamPosition)
			{
				return 0;
			}
			int num = (int)Math.Min((long)count, this._currentStreamLength - this._currentStreamPosition);
			int num2;
			if (this._isolatedStorageMode)
			{
				object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
				lock (isolatedStorageFileLock)
				{
					this._isolatedStorageStream.Seek(this._currentStreamPosition, SeekOrigin.Begin);
					num2 = this._isolatedStorageStream.Read(buffer, offset, num);
					goto IL_12F;
				}
			}
			Array.Clear(buffer, offset, num);
			int i = this._memoryStreamList.BinarySearch(this.GetSearchBlockForOffset(this._currentStreamPosition));
			if (i < 0)
			{
				i = ~i;
			}
			while (i < this._memoryStreamList.Count)
			{
				MemoryStreamBlock memoryStreamBlock = this._memoryStreamList[i];
				long num3;
				long num4;
				PackagingUtilities.CalculateOverlap(memoryStreamBlock.Offset, (long)(checked((int)memoryStreamBlock.Stream.Length)), this._currentStreamPosition, (long)num, out num3, out num4);
				if (num4 <= 0L)
				{
					break;
				}
				checked
				{
					Array.Copy(memoryStreamBlock.Stream.GetBuffer(), (int)(num3 - memoryStreamBlock.Offset), buffer, (int)(unchecked((long)offset) + num3 - this._currentStreamPosition), (int)num4);
					i++;
				}
			}
			num2 = num;
			IL_12F:
			checked
			{
				this._currentStreamPosition += unchecked((long)num2);
				return num2;
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0003CB2C File Offset: 0x0003B12C
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			PackagingUtilities.VerifyStreamWriteArgs(this, buffer, offset, count);
			if (count == 0)
			{
				return;
			}
			checked
			{
				if (this._isolatedStorageMode)
				{
					object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
					lock (isolatedStorageFileLock)
					{
						this._isolatedStorageStream.Seek(this._currentStreamPosition, SeekOrigin.Begin);
						this._isolatedStorageStream.Write(buffer, offset, count);
					}
					this._currentStreamPosition += unchecked((long)count);
				}
				else
				{
					this.WriteAndCollapseBlocks(buffer, offset, count);
				}
				this._currentStreamLength = Math.Max(this._currentStreamLength, this._currentStreamPosition);
				this.SwitchModeIfNecessary();
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0003CBD8 File Offset: 0x0003B1D8
		public override void Flush()
		{
			this.CheckDisposed();
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0003CBE0 File Offset: 0x0003B1E0
		internal void WriteToStream(Stream stream)
		{
			if (this._isolatedStorageMode)
			{
				object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
				lock (isolatedStorageFileLock)
				{
					this._isolatedStorageStream.Seek(0L, SeekOrigin.Begin);
					PackagingUtilities.CopyStream(this._isolatedStorageStream, stream, long.MaxValue, 524288);
					return;
				}
			}
			this.CopyMemoryBlocksToStream(stream);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0003CC54 File Offset: 0x0003B254
		internal SparseMemoryStream(long lowWaterMark, long highWaterMark) : this(lowWaterMark, highWaterMark, true)
		{
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0003CC60 File Offset: 0x0003B260
		internal SparseMemoryStream(long lowWaterMark, long highWaterMark, bool autoCloseSmallBlockGaps)
		{
			Invariant.Assert(lowWaterMark >= 0L && highWaterMark >= 0L);
			Invariant.Assert(lowWaterMark < highWaterMark);
			Invariant.Assert(lowWaterMark <= 2147483647L);
			this._memoryStreamList = new List<MemoryStreamBlock>(5);
			this._lowWaterMark = lowWaterMark;
			this._highWaterMark = highWaterMark;
			this._autoCloseSmallBlockGaps = autoCloseSmallBlockGaps;
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0003CCD0 File Offset: 0x0003B2D0
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && !this._disposedFlag)
				{
					foreach (MemoryStreamBlock memoryStreamBlock in this._memoryStreamList)
					{
						memoryStreamBlock.Stream.Close();
					}
					if (this._isolatedStorageStream != null)
					{
						this._isolatedStorageStream.Close();
					}
				}
			}
			finally
			{
				this._disposedFlag = true;
				this._isolatedStorageStream = null;
				this._memoryStreamList = null;
				base.Dispose(disposing);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x0003CD70 File Offset: 0x0003B370
		internal List<MemoryStreamBlock> MemoryBlockCollection
		{
			get
			{
				this.CheckDisposed();
				return this._memoryStreamList;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0003CD7E File Offset: 0x0003B37E
		internal long MemoryConsumption
		{
			get
			{
				this.CheckDisposed();
				return this._trackingMemoryStreamFactory.CurrentMemoryConsumption;
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0003CD91 File Offset: 0x0003B391
		private void CheckDisposed()
		{
			if (this._disposedFlag)
			{
				throw new ObjectDisposedException(SR.Get("StreamObjectDisposed"));
			}
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0003CDAB File Offset: 0x0003B3AB
		private MemoryStreamBlock GetSearchBlockForOffset(long offset)
		{
			if (this._searchBlock == null)
			{
				this._searchBlock = new MemoryStreamBlock(null, offset);
			}
			else
			{
				this._searchBlock.Offset = offset;
			}
			return this._searchBlock;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0003CDD8 File Offset: 0x0003B3D8
		private bool CanCollapseWithPreviousBlock(MemoryStreamBlock memStreamBlock, long offset, long length)
		{
			if (!this._autoCloseSmallBlockGaps || memStreamBlock == null)
			{
				return false;
			}
			checked
			{
				long num = offset - (memStreamBlock.Offset + memStreamBlock.Stream.Length);
				return num <= 100L && num + length + memStreamBlock.Stream.Length <= 2147483647L;
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0003CE28 File Offset: 0x0003B428
		private void WriteAndCollapseBlocks(byte[] buffer, int offset, int count)
		{
			int num = this._memoryStreamList.BinarySearch(this.GetSearchBlockForOffset(this._currentStreamPosition));
			bool flag = false;
			MemoryStreamBlock memoryStreamBlock = null;
			checked
			{
				if (num < 0)
				{
					num = ~num;
					if (num != 0)
					{
						memoryStreamBlock = this._memoryStreamList[num - 1];
					}
					if (this.CanCollapseWithPreviousBlock(memoryStreamBlock, this._currentStreamPosition, unchecked((long)count)))
					{
						memoryStreamBlock.Stream.Seek(0L, SeekOrigin.End);
						this.SkipWrite(memoryStreamBlock.Stream, memoryStreamBlock.EndOffset, this._currentStreamPosition);
						memoryStreamBlock.Stream.Write(buffer, offset, count);
						flag = true;
					}
				}
				else
				{
					memoryStreamBlock = this._memoryStreamList[num];
					if (memoryStreamBlock.Stream.Length + unchecked((long)count) <= 2147483647L)
					{
						memoryStreamBlock.Stream.Seek(this._currentStreamPosition - memoryStreamBlock.Offset, SeekOrigin.Begin);
						memoryStreamBlock.Stream.Write(buffer, offset, count);
						flag = true;
						num++;
					}
					else
					{
						memoryStreamBlock.Stream.SetLength(this._currentStreamPosition - memoryStreamBlock.Offset);
					}
				}
				if (!flag)
				{
					memoryStreamBlock = this.ConstructMemoryStreamFromWriteRequest(buffer, this._currentStreamPosition, count, offset);
					this._memoryStreamList.Insert(num, memoryStreamBlock);
					num++;
				}
				this._currentStreamPosition += unchecked((long)count);
				int num2 = num;
				while (num2 < this._memoryStreamList.Count && this._memoryStreamList[num2].EndOffset <= this._currentStreamPosition)
				{
					this._memoryStreamList[num2].Stream.Close();
					num2++;
				}
				if (num2 - num > 0)
				{
					this._memoryStreamList.RemoveRange(num, num2 - num);
				}
				long num3 = -1L;
				MemoryStreamBlock memoryStreamBlock2;
				if (num < this._memoryStreamList.Count)
				{
					memoryStreamBlock2 = this._memoryStreamList[num];
					num3 = this._currentStreamPosition - memoryStreamBlock2.Offset;
				}
				else
				{
					memoryStreamBlock2 = null;
				}
				if (num3 <= 0L)
				{
					if (memoryStreamBlock2 != null && this.CanCollapseWithPreviousBlock(memoryStreamBlock, memoryStreamBlock2.Offset, memoryStreamBlock2.Stream.Length))
					{
						this._memoryStreamList.RemoveAt(num);
						memoryStreamBlock.Stream.Seek(0L, SeekOrigin.End);
						this.SkipWrite(memoryStreamBlock.Stream, this._currentStreamPosition, memoryStreamBlock2.Offset);
						memoryStreamBlock.Stream.Write(memoryStreamBlock2.Stream.GetBuffer(), 0, (int)memoryStreamBlock2.Stream.Length);
						return;
					}
				}
				else
				{
					this._memoryStreamList.RemoveAt(num);
					int num4 = (int)(memoryStreamBlock2.Stream.Length - num3);
					if (memoryStreamBlock.Stream.Length + unchecked((long)num4) <= 2147483647L)
					{
						memoryStreamBlock.Stream.Seek(0L, SeekOrigin.End);
						memoryStreamBlock.Stream.Write(memoryStreamBlock2.Stream.GetBuffer(), (int)num3, num4);
						return;
					}
					memoryStreamBlock2 = this.ConstructMemoryStreamFromWriteRequest(memoryStreamBlock2.Stream.GetBuffer(), this._currentStreamPosition, num4, (int)num3);
					this._memoryStreamList.Insert(num, memoryStreamBlock2);
				}
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0003D0F6 File Offset: 0x0003B6F6
		private MemoryStreamBlock ConstructMemoryStreamFromWriteRequest(byte[] buffer, long writeRequestOffset, int writeRequestSize, int bufferOffset)
		{
			MemoryStreamBlock memoryStreamBlock = new MemoryStreamBlock(this._trackingMemoryStreamFactory.Create(writeRequestSize), writeRequestOffset);
			memoryStreamBlock.Stream.Seek(0L, SeekOrigin.Begin);
			memoryStreamBlock.Stream.Write(buffer, bufferOffset, writeRequestSize);
			return memoryStreamBlock;
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0003D128 File Offset: 0x0003B728
		private void SwitchModeIfNecessary()
		{
			if (this._isolatedStorageMode)
			{
				if (this._isolatedStorageStream.Length >= this._lowWaterMark)
				{
					return;
				}
				object obj;
				if (this._isolatedStorageStream.Length > 0L)
				{
					MemoryStreamBlock memoryStreamBlock = new MemoryStreamBlock(this._trackingMemoryStreamFactory.Create((int)this._isolatedStorageStream.Length), 0L);
					obj = PackagingUtilities.IsolatedStorageFileLock;
					lock (obj)
					{
						this._isolatedStorageStream.Seek(0L, SeekOrigin.Begin);
						memoryStreamBlock.Stream.Seek(0L, SeekOrigin.Begin);
						PackagingUtilities.CopyStream(this._isolatedStorageStream, memoryStreamBlock.Stream, long.MaxValue, 524288);
					}
					this._memoryStreamList.Add(memoryStreamBlock);
				}
				this._isolatedStorageMode = false;
				obj = PackagingUtilities.IsolatedStorageFileLock;
				lock (obj)
				{
					this._isolatedStorageStream.SetLength(0L);
					this._isolatedStorageStream.Flush();
					return;
				}
			}
			if (this._trackingMemoryStreamFactory.CurrentMemoryConsumption > this._highWaterMark)
			{
				object obj = PackagingUtilities.IsoStoreSyncRoot;
				lock (obj)
				{
					object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
					lock (isolatedStorageFileLock)
					{
						this.EnsureIsolatedStoreStream();
						this.CopyMemoryBlocksToStream(this._isolatedStorageStream);
					}
				}
				this._isolatedStorageMode = true;
				foreach (MemoryStreamBlock memoryStreamBlock2 in this._memoryStreamList)
				{
					memoryStreamBlock2.Stream.Close();
				}
				this._memoryStreamList.Clear();
			}
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0003D318 File Offset: 0x0003B918
		private void CopyMemoryBlocksToStream(Stream targetStream)
		{
			long num = 0L;
			checked
			{
				foreach (MemoryStreamBlock memoryStreamBlock in this._memoryStreamList)
				{
					num = this.SkipWrite(targetStream, num, memoryStreamBlock.Offset);
					targetStream.Write(memoryStreamBlock.Stream.GetBuffer(), 0, (int)memoryStreamBlock.Stream.Length);
					num += memoryStreamBlock.Stream.Length;
				}
				if (num < this._currentStreamLength)
				{
					num = this.SkipWrite(targetStream, num, this._currentStreamLength);
				}
				targetStream.Flush();
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0003D3C0 File Offset: 0x0003B9C0
		private long SkipWrite(Stream targetStream, long currentPos, long offset)
		{
			long num = offset - currentPos;
			if (num > 0L)
			{
				byte[] array = new byte[Math.Min(524288L, num)];
				while (num > 0L)
				{
					int num2 = (int)Math.Min(num, (long)array.Length);
					targetStream.Write(array, 0, num2);
					num -= (long)num2;
				}
			}
			return offset;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0003D40B File Offset: 0x0003BA0B
		private void EnsureIsolatedStoreStream()
		{
			if (this._isolatedStorageStream == null)
			{
				this._isolatedStorageStream = PackagingUtilities.CreateUserScopedIsolatedStorageFileStreamWithRandomName(3, out this._isolatedStorageStreamFileName);
			}
		}

		// Token: 0x04000CC6 RID: 3270
		private TrackingMemoryStreamFactory _trackingMemoryStreamFactory = new TrackingMemoryStreamFactory();

		// Token: 0x04000CC7 RID: 3271
		private string _isolatedStorageStreamFileName;

		// Token: 0x04000CC8 RID: 3272
		private Stream _isolatedStorageStream;

		// Token: 0x04000CC9 RID: 3273
		private const int _fixBlockInMemoryOverhead = 100;

		// Token: 0x04000CCA RID: 3274
		private bool _disposedFlag;

		// Token: 0x04000CCB RID: 3275
		private bool _isolatedStorageMode;

		// Token: 0x04000CCC RID: 3276
		private long _currentStreamLength;

		// Token: 0x04000CCD RID: 3277
		private long _currentStreamPosition;

		// Token: 0x04000CCE RID: 3278
		private List<MemoryStreamBlock> _memoryStreamList;

		// Token: 0x04000CCF RID: 3279
		private MemoryStreamBlock _searchBlock;

		// Token: 0x04000CD0 RID: 3280
		private long _lowWaterMark;

		// Token: 0x04000CD1 RID: 3281
		private long _highWaterMark;

		// Token: 0x04000CD2 RID: 3282
		private bool _autoCloseSmallBlockGaps;
	}
}
