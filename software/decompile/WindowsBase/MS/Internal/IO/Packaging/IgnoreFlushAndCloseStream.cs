using System;
using System.IO;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000B9 RID: 185
	internal sealed class IgnoreFlushAndCloseStream : Stream
	{
		// Token: 0x060005FC RID: 1532 RVA: 0x00038FAB File Offset: 0x000375AB
		internal IgnoreFlushAndCloseStream(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this._stream = stream;
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00038FC8 File Offset: 0x000375C8
		public override bool CanRead
		{
			get
			{
				return !this._disposed && this._stream.CanRead;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00038FDF File Offset: 0x000375DF
		public override bool CanSeek
		{
			get
			{
				return !this._disposed && this._stream.CanSeek;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00038FF6 File Offset: 0x000375F6
		public override bool CanWrite
		{
			get
			{
				return !this._disposed && this._stream.CanWrite;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0003900D File Offset: 0x0003760D
		public override long Length
		{
			get
			{
				this.ThrowIfStreamDisposed();
				return this._stream.Length;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00039020 File Offset: 0x00037620
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x00039033 File Offset: 0x00037633
		public override long Position
		{
			get
			{
				this.ThrowIfStreamDisposed();
				return this._stream.Position;
			}
			set
			{
				this.ThrowIfStreamDisposed();
				this._stream.Position = value;
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00039047 File Offset: 0x00037647
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.ThrowIfStreamDisposed();
			return this._stream.Seek(offset, origin);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0003905C File Offset: 0x0003765C
		public override void SetLength(long newLength)
		{
			this.ThrowIfStreamDisposed();
			this._stream.SetLength(newLength);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00039070 File Offset: 0x00037670
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.ThrowIfStreamDisposed();
			return this._stream.Read(buffer, offset, count);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00039086 File Offset: 0x00037686
		public override void Write(byte[] buf, int offset, int count)
		{
			this.ThrowIfStreamDisposed();
			this._stream.Write(buf, offset, count);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0003909C File Offset: 0x0003769C
		public override void Flush()
		{
			this.ThrowIfStreamDisposed();
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x000390A4 File Offset: 0x000376A4
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					this._stream = null;
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x000390E4 File Offset: 0x000376E4
		private void ThrowIfStreamDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException(null, SR.Get("StreamObjectDisposed"));
			}
		}

		// Token: 0x04000C34 RID: 3124
		private Stream _stream;

		// Token: 0x04000C35 RID: 3125
		private bool _disposed;
	}
}
