using System;
using System.IO;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000ED RID: 237
	internal class VersionedStream : Stream
	{
		// Token: 0x060007AA RID: 1962 RVA: 0x00040614 File Offset: 0x0003EC14
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			this._versionOwner.ReadAttempt(this._stream.Length > 0L);
			return this._stream.Read(buffer, offset, count);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00040644 File Offset: 0x0003EC44
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			this._versionOwner.WriteAttempt();
			this._stream.Write(buffer, offset, count);
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00040665 File Offset: 0x0003EC65
		public override int ReadByte()
		{
			this.CheckDisposed();
			this._versionOwner.ReadAttempt(this._stream.Length > 0L);
			return this._stream.ReadByte();
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00040692 File Offset: 0x0003EC92
		public override void WriteByte(byte b)
		{
			this.CheckDisposed();
			this._versionOwner.WriteAttempt();
			this._stream.WriteByte(b);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x000406B1 File Offset: 0x0003ECB1
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckDisposed();
			return this._stream.Seek(offset, origin);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x000406C6 File Offset: 0x0003ECC6
		public override void SetLength(long newLength)
		{
			this.CheckDisposed();
			if (newLength < 0L)
			{
				throw new ArgumentOutOfRangeException("newLength");
			}
			this._versionOwner.WriteAttempt();
			this._stream.SetLength(newLength);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000406F5 File Offset: 0x0003ECF5
		public override void Flush()
		{
			this.CheckDisposed();
			this._stream.Flush();
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00040708 File Offset: 0x0003ED08
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x0003EEBE File Offset: 0x0003D4BE
		public override long Position
		{
			get
			{
				this.CheckDisposed();
				return this._stream.Position;
			}
			set
			{
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x0004071B File Offset: 0x0003ED1B
		public override long Length
		{
			get
			{
				this.CheckDisposed();
				return this._stream.Length;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0004072E File Offset: 0x0003ED2E
		public override bool CanRead
		{
			get
			{
				return this._stream != null && this._stream.CanRead && this._versionOwner.IsReadable;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00040752 File Offset: 0x0003ED52
		public override bool CanSeek
		{
			get
			{
				return this._stream != null && this._stream.CanSeek && this._versionOwner.IsReadable;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00040776 File Offset: 0x0003ED76
		public override bool CanWrite
		{
			get
			{
				return this._stream != null && this._stream.CanWrite && this._versionOwner.IsUpdatable;
			}
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0004079A File Offset: 0x0003ED9A
		internal VersionedStream(Stream baseStream, VersionedStreamOwner versionOwner)
		{
			if (baseStream == null)
			{
				throw new ArgumentNullException("baseStream");
			}
			if (versionOwner == null)
			{
				throw new ArgumentNullException("versionOwner");
			}
			this._stream = baseStream;
			this._versionOwner = versionOwner;
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x000407CC File Offset: 0x0003EDCC
		protected VersionedStream(Stream baseStream)
		{
			if (baseStream == null)
			{
				throw new ArgumentNullException("baseStream");
			}
			this._stream = baseStream;
			this._versionOwner = (VersionedStreamOwner)this;
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x000407F5 File Offset: 0x0003EDF5
		protected Stream BaseStream
		{
			get
			{
				return this._stream;
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00040800 File Offset: 0x0003EE00
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this._stream != null)
				{
					this._stream.Close();
				}
			}
			finally
			{
				this._stream = null;
				base.Dispose(disposing);
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00040844 File Offset: 0x0003EE44
		protected void CheckDisposed()
		{
			if (this._stream == null)
			{
				throw new ObjectDisposedException(null, SR.Get("StreamObjectDisposed"));
			}
		}

		// Token: 0x04000D5F RID: 3423
		private VersionedStreamOwner _versionOwner;

		// Token: 0x04000D60 RID: 3424
		private Stream _stream;
	}
}
