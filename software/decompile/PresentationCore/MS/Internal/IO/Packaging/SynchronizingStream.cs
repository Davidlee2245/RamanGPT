using System;
using System.IO;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x0200031B RID: 795
	internal class SynchronizingStream : Stream
	{
		// Token: 0x06002119 RID: 8473 RVA: 0x000EAE01 File Offset: 0x000E9401
		internal SynchronizingStream(Stream stream, object syncRoot)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (syncRoot == null)
			{
				throw new ArgumentNullException("syncRoot");
			}
			this._baseStream = stream;
			this._syncRoot = syncRoot;
		}

		// Token: 0x0600211A RID: 8474 RVA: 0x000EAE34 File Offset: 0x000E9434
		public override int Read(byte[] buffer, int offset, int count)
		{
			object syncRoot = this._syncRoot;
			int result;
			lock (syncRoot)
			{
				this.CheckDisposed();
				result = this._baseStream.Read(buffer, offset, count);
			}
			return result;
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x000EAE84 File Offset: 0x000E9484
		public override int ReadByte()
		{
			object syncRoot = this._syncRoot;
			int result;
			lock (syncRoot)
			{
				this.CheckDisposed();
				result = this._baseStream.ReadByte();
			}
			return result;
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x000EAED4 File Offset: 0x000E94D4
		public override void WriteByte(byte b)
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				this.CheckDisposed();
				this._baseStream.WriteByte(b);
			}
		}

		// Token: 0x0600211D RID: 8477 RVA: 0x000EAF20 File Offset: 0x000E9520
		public override long Seek(long offset, SeekOrigin origin)
		{
			object syncRoot = this._syncRoot;
			long result;
			lock (syncRoot)
			{
				this.CheckDisposed();
				result = this._baseStream.Seek(offset, origin);
			}
			return result;
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x000EAF70 File Offset: 0x000E9570
		public override void SetLength(long newLength)
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				this.CheckDisposed();
				this._baseStream.SetLength(newLength);
			}
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x000EAFBC File Offset: 0x000E95BC
		public override void Write(byte[] buf, int offset, int count)
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				this.CheckDisposed();
				this._baseStream.Write(buf, offset, count);
			}
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x000EB00C File Offset: 0x000E960C
		public override void Flush()
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				this.CheckDisposed();
				this._baseStream.Flush();
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002121 RID: 8481 RVA: 0x000EB058 File Offset: 0x000E9658
		public override bool CanRead
		{
			get
			{
				object syncRoot = this._syncRoot;
				bool result;
				lock (syncRoot)
				{
					result = (this._baseStream != null && this._baseStream.CanRead);
				}
				return result;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06002122 RID: 8482 RVA: 0x000EB0AC File Offset: 0x000E96AC
		public override bool CanSeek
		{
			get
			{
				object syncRoot = this._syncRoot;
				bool result;
				lock (syncRoot)
				{
					result = (this._baseStream != null && this._baseStream.CanSeek);
				}
				return result;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06002123 RID: 8483 RVA: 0x000EB100 File Offset: 0x000E9700
		public override bool CanWrite
		{
			get
			{
				object syncRoot = this._syncRoot;
				bool result;
				lock (syncRoot)
				{
					result = (this._baseStream != null && this._baseStream.CanWrite);
				}
				return result;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06002124 RID: 8484 RVA: 0x000EB154 File Offset: 0x000E9754
		// (set) Token: 0x06002125 RID: 8485 RVA: 0x000EB1A4 File Offset: 0x000E97A4
		public override long Position
		{
			get
			{
				object syncRoot = this._syncRoot;
				long position;
				lock (syncRoot)
				{
					this.CheckDisposed();
					position = this._baseStream.Position;
				}
				return position;
			}
			set
			{
				object syncRoot = this._syncRoot;
				lock (syncRoot)
				{
					this.CheckDisposed();
					this._baseStream.Position = value;
				}
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002126 RID: 8486 RVA: 0x000EB1F0 File Offset: 0x000E97F0
		public override long Length
		{
			get
			{
				object syncRoot = this._syncRoot;
				long length;
				lock (syncRoot)
				{
					this.CheckDisposed();
					length = this._baseStream.Length;
				}
				return length;
			}
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x000EB240 File Offset: 0x000E9840
		protected override void Dispose(bool disposing)
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				try
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
					}
				}
				finally
				{
					base.Dispose(disposing);
					this._baseStream = null;
				}
			}
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x000EB2AC File Offset: 0x000E98AC
		private void CheckDisposed()
		{
			if (this._baseStream == null)
			{
				throw new ObjectDisposedException("Stream");
			}
		}

		// Token: 0x040015A0 RID: 5536
		private Stream _baseStream;

		// Token: 0x040015A1 RID: 5537
		private object _syncRoot;
	}
}
