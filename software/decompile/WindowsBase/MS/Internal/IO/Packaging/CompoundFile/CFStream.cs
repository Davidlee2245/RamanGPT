using System;
using System.ComponentModel;
using System.IO;
using System.IO.Packaging;
using System.Runtime.InteropServices.ComTypes;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000D8 RID: 216
	internal class CFStream : Stream
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0003D9D1 File Offset: 0x0003BFD1
		public override bool CanRead
		{
			get
			{
				return !this.StreamDisposed && (FileAccess.Read == (this.access & FileAccess.Read) || FileAccess.ReadWrite == (this.access & FileAccess.ReadWrite));
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0003D9F5 File Offset: 0x0003BFF5
		public override bool CanSeek
		{
			get
			{
				return !this.StreamDisposed;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0003DA00 File Offset: 0x0003C000
		public override bool CanWrite
		{
			get
			{
				return !this.StreamDisposed && (FileAccess.Write == (this.access & FileAccess.Write) || FileAccess.ReadWrite == (this.access & FileAccess.ReadWrite));
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0003DA24 File Offset: 0x0003C024
		public override long Length
		{
			get
			{
				this.CheckDisposedStatus();
				STATSTG statstg;
				this._safeIStream.Stat(out statstg, 1);
				return statstg.cbSize;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0003DA4C File Offset: 0x0003C04C
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x0003DA74 File Offset: 0x0003C074
		public override long Position
		{
			get
			{
				this.CheckDisposedStatus();
				long result = 0L;
				this._safeIStream.Seek(0L, 1, out result);
				return result;
			}
			set
			{
				this.CheckDisposedStatus();
				if (!this.CanSeek)
				{
					throw new NotSupportedException(SR.Get("SetPositionNotSupported"));
				}
				long num = 0L;
				this._safeIStream.Seek(value, 0, out num);
				if (value != num)
				{
					throw new IOException(SR.Get("SeekFailed"));
				}
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0003DAC5 File Offset: 0x0003C0C5
		public override void Flush()
		{
			this.CheckDisposedStatus();
			this._safeIStream.Commit(0);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0003DADC File Offset: 0x0003C0DC
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckDisposedStatus();
			if (!this.CanSeek)
			{
				throw new NotSupportedException(SR.Get("SeekNotSupported"));
			}
			long result = 0L;
			int dwOrigin;
			switch (origin)
			{
			case SeekOrigin.Begin:
				dwOrigin = 0;
				if (0L > offset)
				{
					throw new ArgumentOutOfRangeException("offset", SR.Get("SeekNegative"));
				}
				break;
			case SeekOrigin.Current:
				dwOrigin = 1;
				break;
			case SeekOrigin.End:
				dwOrigin = 2;
				break;
			default:
				throw new InvalidEnumArgumentException("origin", (int)origin, typeof(SeekOrigin));
			}
			this._safeIStream.Seek(offset, dwOrigin, out result);
			return result;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0003DB6C File Offset: 0x0003C16C
		public override void SetLength(long newLength)
		{
			this.CheckDisposedStatus();
			if (!this.CanWrite)
			{
				throw new NotSupportedException(SR.Get("SetLengthNotSupported"));
			}
			if (0L > newLength)
			{
				throw new ArgumentOutOfRangeException("newLength", SR.Get("StreamLengthNegative"));
			}
			this._safeIStream.SetSize(newLength);
			if (newLength < this.Position)
			{
				this.Position = newLength;
			}
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0003DBD0 File Offset: 0x0003C1D0
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.CheckDisposedStatus();
			PackagingUtilities.VerifyStreamReadArgs(this, buffer, offset, count);
			int num = 0;
			if (offset == 0)
			{
				this._safeIStream.Read(buffer, count, out num);
			}
			else
			{
				byte[] array = new byte[count];
				this._safeIStream.Read(array, count, out num);
				if (num > 0)
				{
					Array.Copy(array, 0, buffer, offset, num);
				}
			}
			return num;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0003DC28 File Offset: 0x0003C228
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.CheckDisposedStatus();
			PackagingUtilities.VerifyStreamWriteArgs(this, buffer, offset, count);
			int num = 0;
			if (offset == 0)
			{
				this._safeIStream.Write(buffer, count, out num);
			}
			else
			{
				byte[] array = new byte[count];
				Array.Copy(buffer, offset, array, 0, count);
				this._safeIStream.Write(array, count, out num);
			}
			if (count != num)
			{
				throw new IOException(SR.Get("WriteFailure"));
			}
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0003DC8E File Offset: 0x0003C28E
		internal void CheckDisposedStatus()
		{
			if (this.StreamDisposed)
			{
				throw new ObjectDisposedException(null, SR.Get("StreamObjectDisposed"));
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0003DCA9 File Offset: 0x0003C2A9
		internal bool StreamDisposed
		{
			get
			{
				return this.backReference.StreamInfoDisposed || this._safeIStream == null;
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0003DCC3 File Offset: 0x0003C2C3
		internal CFStream(IStream underlyingStream, FileAccess openAccess, StreamInfo creator)
		{
			this._safeIStream = underlyingStream;
			this.access = openAccess;
			this.backReference = creator;
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0003DCE0 File Offset: 0x0003C2E0
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this._safeIStream != null)
				{
					this._safeIStream = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x04000CF8 RID: 3320
		private IStream _safeIStream;

		// Token: 0x04000CF9 RID: 3321
		private FileAccess access;

		// Token: 0x04000CFA RID: 3322
		private StreamInfo backReference;
	}
}
