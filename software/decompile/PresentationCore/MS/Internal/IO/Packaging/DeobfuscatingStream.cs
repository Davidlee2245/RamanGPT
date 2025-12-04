using System;
using System.IO;
using System.IO.Packaging;
using MS.Internal.PresentationCore;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020002E5 RID: 741
	internal class DeobfuscatingStream : Stream
	{
		// Token: 0x06001F04 RID: 7940 RVA: 0x000E6A10 File Offset: 0x000E5010
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			long position = this._obfuscatedStream.Position;
			int num = this._obfuscatedStream.Read(buffer, offset, count);
			this.Deobfuscate(buffer, offset, num, position);
			return num;
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x000E6A49 File Offset: 0x000E5049
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.CheckDisposed();
			throw new NotSupportedException(SR.Get("WriteNotSupported"));
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x000E6A60 File Offset: 0x000E5060
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckDisposed();
			return this._obfuscatedStream.Seek(offset, origin);
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x000E6A75 File Offset: 0x000E5075
		public override void SetLength(long newLength)
		{
			this.CheckDisposed();
			throw new NotSupportedException(SR.Get("SetLengthNotSupported"));
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x000E6A8C File Offset: 0x000E508C
		public override void Flush()
		{
			this.CheckDisposed();
			this._obfuscatedStream.Flush();
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06001F09 RID: 7945 RVA: 0x000E6A9F File Offset: 0x000E509F
		// (set) Token: 0x06001F0A RID: 7946 RVA: 0x000E6AB2 File Offset: 0x000E50B2
		public override long Position
		{
			get
			{
				this.CheckDisposed();
				return this._obfuscatedStream.Position;
			}
			set
			{
				this.CheckDisposed();
				this._obfuscatedStream.Position = value;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06001F0B RID: 7947 RVA: 0x000E6AC6 File Offset: 0x000E50C6
		public override long Length
		{
			get
			{
				return this._obfuscatedStream.Length;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001F0C RID: 7948 RVA: 0x000E6AD3 File Offset: 0x000E50D3
		public override bool CanRead
		{
			get
			{
				return this._obfuscatedStream != null && this._obfuscatedStream.CanRead;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001F0D RID: 7949 RVA: 0x000E6AEA File Offset: 0x000E50EA
		public override bool CanSeek
		{
			get
			{
				return this._obfuscatedStream != null && this._obfuscatedStream.CanSeek;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001F0E RID: 7950 RVA: 0x000864F4 File Offset: 0x00084AF4
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x000E6B04 File Offset: 0x000E5104
		internal DeobfuscatingStream(Stream obfuscatedStream, Uri streamUri, bool leaveOpen)
		{
			if (obfuscatedStream == null)
			{
				throw new ArgumentNullException("obfuscatedStream");
			}
			if (PackUriHelper.GetPartUri(streamUri) == null)
			{
				throw new InvalidOperationException(SR.Get("InvalidPartName"));
			}
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(streamUri.GetComponents(UriComponents.Path | UriComponents.KeepDelimiter, UriFormat.UriEscaped));
			this._guid = DeobfuscatingStream.GetGuidByteArray(fileNameWithoutExtension);
			this._obfuscatedStream = obfuscatedStream;
			this._ownObfuscatedStream = !leaveOpen;
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x000E6B74 File Offset: 0x000E5174
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					if (this._obfuscatedStream != null && this._ownObfuscatedStream)
					{
						this._obfuscatedStream.Close();
					}
					this._obfuscatedStream = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x000E6BC0 File Offset: 0x000E51C0
		private void CheckDisposed()
		{
			if (this._obfuscatedStream == null)
			{
				throw new ObjectDisposedException(null, SR.Get("Media_StreamClosed"));
			}
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x000E6BDC File Offset: 0x000E51DC
		private void Deobfuscate(byte[] buffer, int offset, int count, long readPosition)
		{
			if (readPosition >= 32L || count <= 0)
			{
				return;
			}
			int i = (int)(Math.Min(32L, readPosition + (long)count) - readPosition);
			int num = this._guid.Length - (int)readPosition % this._guid.Length - 1;
			int num2 = offset;
			while (i > 0)
			{
				if (num < 0)
				{
					num = this._guid.Length - 1;
				}
				int num3 = num2;
				buffer[num3] ^= this._guid[num];
				i--;
				num2++;
				num--;
			}
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x000E6C58 File Offset: 0x000E5258
		private static byte[] GetGuidByteArray(string guidString)
		{
			if (guidString.IndexOf('-') == -1)
			{
				throw new ArgumentException(SR.Get("InvalidPartName"));
			}
			Guid guid = new Guid(guidString);
			string text = guid.ToString("N");
			byte[] array = new byte[16];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToByte(text.Substring(i * 2, 2), 16);
			}
			return array;
		}

		// Token: 0x04001522 RID: 5410
		private Stream _obfuscatedStream;

		// Token: 0x04001523 RID: 5411
		private byte[] _guid;

		// Token: 0x04001524 RID: 5412
		private bool _ownObfuscatedStream;

		// Token: 0x04001525 RID: 5413
		private const long ObfuscatedLength = 32L;
	}
}
