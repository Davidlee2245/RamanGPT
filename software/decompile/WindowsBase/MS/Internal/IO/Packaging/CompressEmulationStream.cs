using System;
using System.IO;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000B7 RID: 183
	internal class CompressEmulationStream : Stream
	{
		// Token: 0x060005E5 RID: 1509 RVA: 0x000388B4 File Offset: 0x00036EB4
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			PackagingUtilities.VerifyStreamReadArgs(this, buffer, offset, count);
			return this._tempStream.Read(buffer, offset, count);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x000388D4 File Offset: 0x00036ED4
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
					num = this._tempStream.Position + offset;
					break;
				case SeekOrigin.End:
					num = this._tempStream.Length + offset;
					break;
				default:
					throw new ArgumentOutOfRangeException("origin", SR.Get("SeekOriginInvalid"));
				}
				if (num < 0L)
				{
					throw new ArgumentException(SR.Get("SeekNegative"));
				}
				return this._tempStream.Seek(offset, origin);
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00038959 File Offset: 0x00036F59
		public override void SetLength(long newLength)
		{
			this.CheckDisposed();
			this._tempStream.SetLength(newLength);
			if (newLength < this._tempStream.Position)
			{
				this._tempStream.Position = newLength;
			}
			this._dirty = true;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0003898E File Offset: 0x00036F8E
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			PackagingUtilities.VerifyStreamWriteArgs(this, buffer, offset, count);
			if (count == 0)
			{
				return;
			}
			this._tempStream.Write(buffer, offset, count);
			this._dirty = true;
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x000389B8 File Offset: 0x00036FB8
		public override void Flush()
		{
			this.CheckDisposed();
			if (this._dirty)
			{
				long position = this._tempStream.Position;
				this._tempStream.Position = 0L;
				this._baseStream.Position = 0L;
				this._transformer.Compress(this._tempStream, this._baseStream);
				this._tempStream.Position = position;
				this._baseStream.Flush();
				this._dirty = false;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00038A2E File Offset: 0x0003702E
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x00038A41 File Offset: 0x00037041
		public override long Position
		{
			get
			{
				this.CheckDisposed();
				return this._tempStream.Position;
			}
			set
			{
				this.CheckDisposed();
				if (value < 0L)
				{
					throw new ArgumentException(SR.Get("SeekNegative"));
				}
				this._tempStream.Position = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00038A6A File Offset: 0x0003706A
		public override long Length
		{
			get
			{
				this.CheckDisposed();
				return this._tempStream.Length;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00038A7D File Offset: 0x0003707D
		public override bool CanRead
		{
			get
			{
				return !this._disposed && this._baseStream.CanRead;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00038A94 File Offset: 0x00037094
		public override bool CanSeek
		{
			get
			{
				return !this._disposed && this._baseStream.CanSeek;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00038AAB File Offset: 0x000370AB
		public override bool CanWrite
		{
			get
			{
				return !this._disposed && this._baseStream.CanWrite;
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00038AC4 File Offset: 0x000370C4
		internal CompressEmulationStream(Stream baseStream, Stream tempStream, long position, IDeflateTransform transformer)
		{
			if (position < 0L)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			if (baseStream == null)
			{
				throw new ArgumentNullException("baseStream");
			}
			if (!baseStream.CanSeek)
			{
				throw new InvalidOperationException(SR.Get("SeekNotSupported"));
			}
			if (!baseStream.CanRead)
			{
				throw new InvalidOperationException(SR.Get("ReadNotSupported"));
			}
			if (tempStream == null)
			{
				throw new ArgumentNullException("tempStream");
			}
			if (transformer == null)
			{
				throw new ArgumentNullException("transformer");
			}
			this._baseStream = baseStream;
			this._tempStream = tempStream;
			this._transformer = transformer;
			this._baseStream.Position = 0L;
			this._tempStream.Position = 0L;
			this._transformer.Decompress(baseStream, tempStream);
			this._tempStream.Position = position;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00038B8C File Offset: 0x0003718C
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && !this._disposed)
				{
					this.Flush();
					this._tempStream.Close();
					this._tempStream = null;
					this._baseStream = null;
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00038BE4 File Offset: 0x000371E4
		protected void CheckDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException(null, SR.Get("StreamObjectDisposed"));
			}
		}

		// Token: 0x04000C28 RID: 3112
		private bool _disposed;

		// Token: 0x04000C29 RID: 3113
		private bool _dirty;

		// Token: 0x04000C2A RID: 3114
		protected Stream _baseStream;

		// Token: 0x04000C2B RID: 3115
		protected Stream _tempStream;

		// Token: 0x04000C2C RID: 3116
		private IDeflateTransform _transformer;
	}
}
