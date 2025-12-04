using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Threading;
using MS.Internal.PresentationCore;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x0200031D RID: 797
	internal class NetStream : Stream
	{
		// Token: 0x06002142 RID: 8514 RVA: 0x000EBE0C File Offset: 0x000EA40C
		internal NetStream(Stream responseStream, long fullStreamLength, Uri uri, WebRequest originalRequest, WebResponse originalResponse)
		{
			Invariant.Assert(uri != null);
			Invariant.Assert(responseStream != null);
			Invariant.Assert(originalRequest != null);
			Invariant.Assert(originalResponse != null);
			this._uri = uri;
			this._fullStreamLength = fullStreamLength;
			this._responseStream = responseStream;
			this._originalRequest = originalRequest;
			if (fullStreamLength > 0L && (string.Compare(uri.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal) == 0 || string.Compare(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) == 0))
			{
				this._allowByteRangeRequests = true;
				this._readEventHandles[1] = new AutoResetEvent(false);
			}
			this._readEventHandles[0] = new AutoResetEvent(false);
			this.StartFullDownload();
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x000EBEE8 File Offset: 0x000EA4E8
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			PackagingUtilities.VerifyStreamReadArgs(this, buffer, offset, count);
			if (count == 0)
			{
				return count;
			}
			int num = 0;
			checked
			{
				if (offset + count > buffer.Length)
				{
					throw new ArgumentException(SR.Get("IOBufferOverflow"), "buffer");
				}
				count = Math.Min(this.GetData(new NetStream.Block(this._position, count)), count);
				if (count > 0)
				{
					try
					{
						this._tempFileMutex.WaitOne();
						object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
						lock (isolatedStorageFileLock)
						{
							this._tempFileStream.Seek(this._position, SeekOrigin.Begin);
							num = this._tempFileStream.Read(buffer, offset, count);
						}
					}
					finally
					{
						this._tempFileMutex.ReleaseMutex();
					}
					this._position += unchecked((long)num);
				}
				return num;
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x000EBFC8 File Offset: 0x000EA5C8
		public override bool CanRead
		{
			get
			{
				return !this._disposed;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06002145 RID: 8517 RVA: 0x000EBFC8 File Offset: 0x000EA5C8
		public override bool CanSeek
		{
			get
			{
				return !this._disposed;
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x000864F4 File Offset: 0x00084AF4
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002147 RID: 8519 RVA: 0x000EBFD8 File Offset: 0x000EA5D8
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
					num = this._position + offset;
					break;
				case SeekOrigin.End:
					num = this.Length + offset;
					break;
				default:
					throw new ArgumentOutOfRangeException("origin", SR.Get("SeekOriginInvalid"));
				}
				if (num < 0L)
				{
					throw new ArgumentException(SR.Get("SeekNegative"));
				}
				this._position = num;
				return this._position;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x000EC053 File Offset: 0x000EA653
		// (set) Token: 0x06002149 RID: 8521 RVA: 0x000EC061 File Offset: 0x000EA661
		public override long Position
		{
			get
			{
				this.CheckDisposed();
				return this._position;
			}
			set
			{
				this.CheckDisposed();
				if (value < 0L)
				{
					throw new ArgumentException(SR.Get("SeekNegative"));
				}
				this._position = value;
			}
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x000EC085 File Offset: 0x000EA685
		public override void SetLength(long newLength)
		{
			throw new NotSupportedException(SR.Get("SetLengthNotSupported"));
		}

		// Token: 0x0600214B RID: 8523 RVA: 0x000EC096 File Offset: 0x000EA696
		public override void Write(byte[] buf, int offset, int count)
		{
			throw new NotSupportedException(SR.Get("WriteNotSupported"));
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x0600214C RID: 8524 RVA: 0x000EC0A8 File Offset: 0x000EA6A8
		public override long Length
		{
			get
			{
				this.CheckDisposed();
				if (this._fullStreamLength < 0L)
				{
					long position = this._position;
					this._position = this._highWaterMark;
					byte[] array = new byte[4096];
					while (this.Read(array, 0, array.Length) > 0)
					{
					}
					this._position = position;
				}
				return this._fullStreamLength;
			}
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x00087B63 File Offset: 0x00086163
		public override void Flush()
		{
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x000EC100 File Offset: 0x000EA700
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					object syncObject = this._syncObject;
					lock (syncObject)
					{
						if (!this._disposed)
						{
							try
							{
								this._disposed = true;
								if (this._readEventHandles[0] != null)
								{
									this._readEventHandles[0].Set();
								}
								if (this._readEventHandles[1] != null)
								{
									this._readEventHandles[1].Set();
								}
								this.FreeByteRangeDownloader();
								if (this._readEventHandles[0] != null)
								{
									this._readEventHandles[0].Close();
									this._readEventHandles[0] = null;
								}
								if (this._readEventHandles[1] != null)
								{
									this._readEventHandles[1].Close();
									this._readEventHandles[1] = null;
								}
								if (this._responseStream != null)
								{
									this._responseStream.Close();
								}
								this.FreeTempFile();
							}
							finally
							{
								this._responseStream = null;
								this._readEventHandles = null;
								this._byteRangesAvailable = null;
								this._readBuf = null;
							}
						}
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600214F RID: 8527 RVA: 0x000EC228 File Offset: 0x000EA828
		private void StartFullDownload()
		{
			this._highWaterMark = 0L;
			this._readBuf = new byte[4096];
			object isoStoreSyncRoot = PackagingUtilities.IsoStoreSyncRoot;
			lock (isoStoreSyncRoot)
			{
				object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
				lock (isolatedStorageFileLock)
				{
					this._tempFileStream = PackagingUtilities.CreateUserScopedIsolatedStorageFileStreamWithRandomName(3, out this._tempFileName);
				}
			}
			this._responseStream.BeginRead(this._readBuf, 0, this._readBuf.Length, new AsyncCallback(this.ReadCallBack), this);
		}

		// Token: 0x06002150 RID: 8528 RVA: 0x000EC2DC File Offset: 0x000EA8DC
		private void CheckDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("Stream");
			}
		}

		// Token: 0x06002151 RID: 8529 RVA: 0x000EC2F4 File Offset: 0x000EA8F4
		private void ReadCallBack(IAsyncResult ar)
		{
			object syncObject = this._syncObject;
			checked
			{
				lock (syncObject)
				{
					try
					{
						if (this._disposed)
						{
							return;
						}
						int num = this._responseStream.EndRead(ar);
						if (num > 0)
						{
							try
							{
								this._tempFileMutex.WaitOne();
								object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
								lock (isolatedStorageFileLock)
								{
									this._tempFileStream.Seek(this._highWaterMark, SeekOrigin.Begin);
									this._tempFileStream.Write(this._readBuf, 0, num);
									this._tempFileStream.Flush();
								}
								this._highWaterMark += unchecked((long)num);
								goto IL_BF;
							}
							finally
							{
								this._tempFileMutex.ReleaseMutex();
							}
						}
						if (this._fullStreamLength < 0L)
						{
							this._fullStreamLength = this._highWaterMark;
						}
						IL_BF:
						if (this._fullStreamLength == this._highWaterMark)
						{
							this._fullDownloadComplete = true;
						}
					}
					finally
					{
						if (!this._disposed && this._readEventHandles[0] != null)
						{
							this._readEventHandles[0].Set();
						}
					}
				}
			}
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x000EC43C File Offset: 0x000EAA3C
		private void EnsureDownloader()
		{
			if (this._byteRangeDownloader == null)
			{
				this._byteRangeDownloader = new ByteRangeDownloader(this._uri, this._tempFileStream, this._readEventHandles[1].SafeWaitHandle, this._tempFileMutex);
				this._byteRangeDownloader.Proxy = this._originalRequest.Proxy;
				this._byteRangeDownloader.Credentials = this._originalRequest.Credentials;
				this._byteRangeDownloader.CachePolicy = this._originalRequest.CachePolicy;
				this._byteRangesAvailable = new ArrayList();
			}
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x000EC4C8 File Offset: 0x000EAAC8
		private void MakeByteRangeRequest(NetStream.Block block)
		{
			if (block.Offset > (long)(2147483647 - block.Length + 1))
			{
				return;
			}
			this.EnsureDownloader();
			if (block.Length < 4096)
			{
				block.Length = 4096;
			}
			this.TrimBlockToStreamLength(block);
			if (block.Length > 0)
			{
				int[,] array = new int[1, 2];
				array[0, 0] = checked((int)block.Offset);
				array[0, 1] = block.Length;
				this._byteRangeDownloader.RequestByteRanges(array);
				this._inAdditionalRequest = true;
			}
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x000EC554 File Offset: 0x000EAB54
		private void GetByteRangeData()
		{
			int[,] downloadedByteRanges = this._byteRangeDownloader.GetDownloadedByteRanges();
			if (downloadedByteRanges.GetLength(0) > 0)
			{
				this._byteRangesAvailable.Insert(0, new NetStream.Block(0L, (int)this._highWaterMark));
				for (int i = 0; i < downloadedByteRanges.GetLength(0); i++)
				{
					this._byteRangesAvailable.Add(new NetStream.Block((long)downloadedByteRanges[i, 0], downloadedByteRanges[i, 1]));
				}
				this._byteRangesAvailable.Sort();
				this.MergeByteRanges(this._byteRangesAvailable);
				this._inAdditionalRequest = false;
			}
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x000EC5E4 File Offset: 0x000EABE4
		private int BytesInByteRangeAvailable(NetStream.Block block)
		{
			int num = 0;
			if (this._byteRangesAvailable != null)
			{
				this.TrimBlockToStreamLength(block);
				foreach (object obj in this._byteRangesAvailable)
				{
					NetStream.Block block2 = (NetStream.Block)obj;
					if (block2.Offset <= block.Offset && block2.End > block.Offset)
					{
						num = Math.Min(block.Length, checked((int)(block2.End - block.Offset)));
					}
					if (num > 0)
					{
						break;
					}
					if (block2.Offset >= block.End)
					{
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x000EC698 File Offset: 0x000EAC98
		private int TrimByteRangeRequest(NetStream.Block block)
		{
			int num = 0;
			checked
			{
				if (this._byteRangesAvailable != null)
				{
					foreach (object obj in this._byteRangesAvailable)
					{
						NetStream.Block block2 = (NetStream.Block)obj;
						if (block.End <= block2.Offset)
						{
							break;
						}
						if (block.Offset >= block2.Offset && block2.End > block.Offset)
						{
							if (block.End <= block2.End)
							{
								num = block.Length;
							}
							else
							{
								num = (int)(block2.End - block.Offset);
								block.Offset = block2.End;
							}
							block.Length -= num;
						}
						if (block.Offset <= block2.Offset && block.End > block2.Offset && block.End <= block2.End)
						{
							block.Length = (int)(block2.Offset - block.Offset);
						}
						if (num > 0)
						{
							break;
						}
					}
				}
				return num;
			}
		}

		// Token: 0x06002157 RID: 8535 RVA: 0x000EC7B4 File Offset: 0x000EADB4
		private void MergeByteRanges(ArrayList ranges)
		{
			int num = 0;
			checked
			{
				while (num + 1 < ranges.Count)
				{
					NetStream.Block block = (NetStream.Block)ranges[num];
					while (block.Mergeable((NetStream.Block)ranges[num + 1]))
					{
						block.Merge((NetStream.Block)ranges[num + 1]);
						ranges.RemoveAt(num + 1);
						if (num + 1 >= ranges.Count)
						{
							break;
						}
					}
					num++;
				}
			}
		}

		// Token: 0x06002158 RID: 8536 RVA: 0x000EC824 File Offset: 0x000EAE24
		private int HandleByteRangeReadEvent(NetStream.Block block)
		{
			int num = 0;
			checked
			{
				if (this._highWaterMark > block.Offset)
				{
					num = (int)Math.Min(unchecked((long)block.Length), this._highWaterMark - block.Offset);
				}
				if (num == block.Length)
				{
					this._additionalRequestThreshold *= 2U;
				}
				else if (!this._byteRangeDownloader.ErroredOut)
				{
					this.GetByteRangeData();
					num = this.BytesInByteRangeAvailable(block);
				}
				else
				{
					this._allowByteRangeRequests = false;
				}
				return num;
			}
		}

		// Token: 0x06002159 RID: 8537 RVA: 0x000EC89C File Offset: 0x000EAE9C
		private int HandleFullDownloadReadEvent(NetStream.Block block)
		{
			int result = 0;
			if (this._fullDownloadComplete)
			{
				this.TrimBlockToStreamLength(block);
				result = block.Length;
			}
			else
			{
				this._responseStream.BeginRead(this._readBuf, 0, this._readBuf.Length, new AsyncCallback(this.ReadCallBack), this);
				if (this._highWaterMark > block.Offset)
				{
					result = checked((int)Math.Min(unchecked((long)block.Length), this._highWaterMark - block.Offset));
				}
			}
			return result;
		}

		// Token: 0x0600215A RID: 8538 RVA: 0x000EC918 File Offset: 0x000EAF18
		private int GetData(NetStream.Block block)
		{
			this.TrimBlockToStreamLength(block);
			if (block.Length == 0)
			{
				return 0;
			}
			int num = 0;
			while (num == 0)
			{
				object syncObject = this._syncObject;
				lock (syncObject)
				{
					if (this._highWaterMark > block.Offset)
					{
						num = (int)Math.Min((long)block.Length, this._highWaterMark - block.Offset);
					}
					else
					{
						num = this.TrimByteRangeRequest(block);
						if (this._allowByteRangeRequests && !this._inAdditionalRequest && this._highWaterMark <= (long)(9223372036854775807UL - (ulong)this._additionalRequestThreshold) && block.Offset > this._highWaterMark + (long)((ulong)this._additionalRequestThreshold) && (this._byteRangeDownloader == null || !this._byteRangeDownloader.ErroredOut) && block.Length > 0)
						{
							this.MakeByteRangeRequest(block);
						}
					}
				}
				if (num == 0)
				{
					NetStream.ReadEvent readEvent;
					if (this._allowByteRangeRequests)
					{
						WaitHandle[] readEventHandles = this._readEventHandles;
						int num2 = WaitHandle.WaitAny(readEventHandles);
						if (num2 > 128)
						{
							num2 -= 128;
						}
						readEvent = (NetStream.ReadEvent)num2;
					}
					else
					{
						readEvent = NetStream.ReadEvent.FullDownloadReadEvent;
						this._readEventHandles[(int)readEvent].WaitOne();
					}
					syncObject = this._syncObject;
					lock (syncObject)
					{
						if (readEvent == NetStream.ReadEvent.ByteRangeReadEvent)
						{
							num = this.HandleByteRangeReadEvent(block);
						}
						else
						{
							num = this.HandleFullDownloadReadEvent(block);
							if (this._fullDownloadComplete)
							{
								this.ReleaseFullDownloadResources();
								break;
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x0600215B RID: 8539 RVA: 0x000ECAA0 File Offset: 0x000EB0A0
		private void TrimBlockToStreamLength(NetStream.Block block)
		{
			if (this._fullStreamLength >= 0L)
			{
				block.Length = checked((int)Math.Min(unchecked((long)block.Length), this._fullStreamLength - block.Offset));
			}
		}

		// Token: 0x0600215C RID: 8540 RVA: 0x000ECACC File Offset: 0x000EB0CC
		private void ReleaseFullDownloadResources()
		{
			if (this._readBuf != null)
			{
				this._byteRangesAvailable = null;
				this._readBuf = null;
				try
				{
					try
					{
						this.FreeByteRangeDownloader();
						if (this._readEventHandles[0] != null)
						{
							this._readEventHandles[0].Close();
							this._readEventHandles[0] = null;
						}
					}
					finally
					{
						if (this._responseStream != null)
						{
							this._responseStream.Close();
						}
					}
				}
				finally
				{
					this._responseStream = null;
				}
			}
		}

		// Token: 0x0600215D RID: 8541 RVA: 0x000ECB50 File Offset: 0x000EB150
		private void FreeByteRangeDownloader()
		{
			if (this._byteRangeDownloader != null)
			{
				try
				{
					((IDisposable)this._byteRangeDownloader).Dispose();
					if (this._readEventHandles[1] != null)
					{
						this._readEventHandles[1].Close();
						this._readEventHandles[1] = null;
					}
				}
				finally
				{
					this._byteRangeDownloader = null;
				}
			}
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x000ECBAC File Offset: 0x000EB1AC
		private void FreeTempFile()
		{
			bool flag = false;
			Invariant.Assert(this._tempFileStream != null);
			try
			{
				flag = this._tempFileMutex.WaitOne(5000, false);
				object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
				lock (isolatedStorageFileLock)
				{
					this._tempFileStream.Close();
				}
			}
			finally
			{
				if (flag)
				{
					this._tempFileMutex.ReleaseMutex();
					this._tempFileMutex.Close();
				}
				this._tempFileStream = null;
				this._tempFileName = null;
				this._tempFileMutex = null;
			}
		}

		// Token: 0x040015BA RID: 5562
		private Uri _uri;

		// Token: 0x040015BB RID: 5563
		private WebRequest _originalRequest;

		// Token: 0x040015BC RID: 5564
		private Stream _tempFileStream;

		// Token: 0x040015BD RID: 5565
		private long _position;

		// Token: 0x040015BE RID: 5566
		private object _syncObject = new object();

		// Token: 0x040015BF RID: 5567
		private volatile bool _disposed;

		// Token: 0x040015C0 RID: 5568
		private const int _readTimeOut = 40000;

		// Token: 0x040015C1 RID: 5569
		private const int _additionalRequestMinSize = 4096;

		// Token: 0x040015C2 RID: 5570
		private const int _bufferSize = 4096;

		// Token: 0x040015C3 RID: 5571
		private const int _tempFileSyncTimeout = 5000;

		// Token: 0x040015C4 RID: 5572
		private uint _additionalRequestThreshold = 16384U;

		// Token: 0x040015C5 RID: 5573
		private Stream _responseStream;

		// Token: 0x040015C6 RID: 5574
		private byte[] _readBuf;

		// Token: 0x040015C7 RID: 5575
		private string _tempFileName;

		// Token: 0x040015C8 RID: 5576
		private long _fullStreamLength;

		// Token: 0x040015C9 RID: 5577
		private volatile bool _fullDownloadComplete;

		// Token: 0x040015CA RID: 5578
		private long _highWaterMark;

		// Token: 0x040015CB RID: 5579
		private EventWaitHandle[] _readEventHandles = new EventWaitHandle[2];

		// Token: 0x040015CC RID: 5580
		private Mutex _tempFileMutex = new Mutex(false);

		// Token: 0x040015CD RID: 5581
		private bool _allowByteRangeRequests;

		// Token: 0x040015CE RID: 5582
		private ByteRangeDownloader _byteRangeDownloader;

		// Token: 0x040015CF RID: 5583
		private bool _inAdditionalRequest;

		// Token: 0x040015D0 RID: 5584
		private ArrayList _byteRangesAvailable;

		// Token: 0x0200031E RID: 798
		private class Block : IComparable
		{
			// Token: 0x0600215F RID: 8543 RVA: 0x000ECC50 File Offset: 0x000EB250
			internal Block(long offset, int length)
			{
				this._offset = offset;
				this._length = length;
			}

			// Token: 0x1700068B RID: 1675
			// (get) Token: 0x06002160 RID: 8544 RVA: 0x000ECC66 File Offset: 0x000EB266
			internal long End
			{
				get
				{
					return checked(this._offset + unchecked((long)this._length));
				}
			}

			// Token: 0x1700068C RID: 1676
			// (get) Token: 0x06002161 RID: 8545 RVA: 0x000ECC76 File Offset: 0x000EB276
			// (set) Token: 0x06002162 RID: 8546 RVA: 0x000ECC7E File Offset: 0x000EB27E
			internal long Offset
			{
				get
				{
					return this._offset;
				}
				set
				{
					this._offset = value;
				}
			}

			// Token: 0x1700068D RID: 1677
			// (get) Token: 0x06002163 RID: 8547 RVA: 0x000ECC87 File Offset: 0x000EB287
			// (set) Token: 0x06002164 RID: 8548 RVA: 0x000ECC8F File Offset: 0x000EB28F
			internal int Length
			{
				get
				{
					return this._length;
				}
				set
				{
					this._length = value;
				}
			}

			// Token: 0x06002165 RID: 8549 RVA: 0x000ECC98 File Offset: 0x000EB298
			int IComparable.CompareTo(object x)
			{
				NetStream.Block block = (NetStream.Block)x;
				if (this._offset < block._offset)
				{
					return -1;
				}
				if (this._offset > block._offset)
				{
					return 1;
				}
				if (this._length == block._length)
				{
					return 0;
				}
				if (this._length < block._length)
				{
					return -1;
				}
				return 1;
			}

			// Token: 0x06002166 RID: 8550 RVA: 0x000ECCF0 File Offset: 0x000EB2F0
			internal bool Mergeable(NetStream.Block b)
			{
				checked
				{
					if (this._offset <= b._offset)
					{
						return this._offset + unchecked((long)this._length) - b._offset >= 0L;
					}
					return b._offset + unchecked((long)b._length) - this._offset >= 0L;
				}
			}

			// Token: 0x06002167 RID: 8551 RVA: 0x000ECD44 File Offset: 0x000EB344
			internal void Merge(NetStream.Block b)
			{
				this._length = checked((int)(Math.Max(this._offset + unchecked((long)this._length), b._offset + unchecked((long)b._length)) - this._offset));
			}

			// Token: 0x040015D1 RID: 5585
			private long _offset;

			// Token: 0x040015D2 RID: 5586
			private int _length;
		}

		// Token: 0x0200031F RID: 799
		private enum ReadEvent
		{
			// Token: 0x040015D4 RID: 5588
			FullDownloadReadEvent,
			// Token: 0x040015D5 RID: 5589
			ByteRangeReadEvent,
			// Token: 0x040015D6 RID: 5590
			MaxReadEventEnum
		}
	}
}
