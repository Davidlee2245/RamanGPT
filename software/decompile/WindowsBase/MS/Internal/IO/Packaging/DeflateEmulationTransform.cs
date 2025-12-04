using System;
using System.IO;
using System.IO.Compression;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000B5 RID: 181
	internal class DeflateEmulationTransform : IDeflateTransform
	{
		// Token: 0x060005DF RID: 1503 RVA: 0x000387C0 File Offset: 0x00036DC0
		public void Decompress(Stream source, Stream sink)
		{
			using (DeflateStream deflateStream = new DeflateStream(source, CompressionMode.Decompress, true))
			{
				int num;
				do
				{
					num = deflateStream.Read(this.Buffer, 0, this.Buffer.Length);
					if (num > 0)
					{
						sink.Write(this.Buffer, 0, num);
					}
				}
				while (num > 0);
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00038820 File Offset: 0x00036E20
		public void Compress(Stream source, Stream sink)
		{
			using (DeflateStream deflateStream = new DeflateStream(sink, CompressionMode.Compress, true))
			{
				int num;
				do
				{
					num = source.Read(this.Buffer, 0, this.Buffer.Length);
					if (num > 0)
					{
						deflateStream.Write(this.Buffer, 0, num);
					}
				}
				while (num > 0);
			}
			if (sink.CanSeek)
			{
				sink.SetLength(sink.Position);
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00038894 File Offset: 0x00036E94
		private byte[] Buffer
		{
			get
			{
				if (this._buffer == null)
				{
					this._buffer = new byte[4096];
				}
				return this._buffer;
			}
		}

		// Token: 0x04000C27 RID: 3111
		private byte[] _buffer;
	}
}
