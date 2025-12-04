using System;
using System.IO;
using System.IO.Packaging;
using MS.Utility;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x02000323 RID: 803
	internal class ResponseStream : Stream
	{
		// Token: 0x0600218E RID: 8590 RVA: 0x000ED17D File Offset: 0x000EB77D
		internal ResponseStream(Stream s, PackWebResponse response, Stream owningStream, Package container)
		{
			this.Init(s, response, owningStream, container);
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x000ED190 File Offset: 0x000EB790
		internal ResponseStream(Stream s, PackWebResponse response)
		{
			this.Init(s, response, null, null);
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x000ED1A2 File Offset: 0x000EB7A2
		private void Init(Stream s, PackWebResponse response, Stream owningStream, Package container)
		{
			this._innerStream = s;
			this._response = response;
			this._owningStream = owningStream;
			this._container = container;
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x000ED1C4 File Offset: 0x000EB7C4
		public override int Read(byte[] buffer, int offset, int count)
		{
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordXPS, EventTrace.Level.Verbose, EventTrace.Event.WClientDRXReadStreamBegin, count);
			this.CheckDisposed();
			int num = this._innerStream.Read(buffer, offset, count);
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordXPS, EventTrace.Level.Verbose, EventTrace.Event.WClientDRXReadStreamEnd, num);
			return num;
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x000ED20D File Offset: 0x000EB80D
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckDisposed();
			return this._innerStream.Seek(offset, origin);
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x000ED222 File Offset: 0x000EB822
		public override void SetLength(long newLength)
		{
			this.CheckDisposed();
			this._innerStream.SetLength(newLength);
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x000ED236 File Offset: 0x000EB836
		public override void Write(byte[] buf, int offset, int count)
		{
			this.CheckDisposed();
			this._innerStream.Write(buf, offset, count);
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x000ED24C File Offset: 0x000EB84C
		public override void Flush()
		{
			this.CheckDisposed();
			this._innerStream.Flush();
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x000ED25F File Offset: 0x000EB85F
		public override bool CanRead
		{
			get
			{
				return !this._closed && this._innerStream.CanRead;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x000ED276 File Offset: 0x000EB876
		public override bool CanSeek
		{
			get
			{
				return !this._closed && this._innerStream.CanSeek;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x000ED28D File Offset: 0x000EB88D
		public override bool CanWrite
		{
			get
			{
				return !this._closed && this._innerStream.CanWrite;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x000ED2A4 File Offset: 0x000EB8A4
		// (set) Token: 0x0600219A RID: 8602 RVA: 0x000ED2B7 File Offset: 0x000EB8B7
		public override long Position
		{
			get
			{
				this.CheckDisposed();
				return this._innerStream.Position;
			}
			set
			{
				this.CheckDisposed();
				this._innerStream.Position = value;
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x000ED2CB File Offset: 0x000EB8CB
		public override long Length
		{
			get
			{
				this.CheckDisposed();
				return this._innerStream.Length;
			}
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x000ED2E0 File Offset: 0x000EB8E0
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && !this._closed)
				{
					this._container = null;
					this._innerStream.Close();
					if (this._owningStream != null)
					{
						this._owningStream.Close();
					}
				}
			}
			finally
			{
				this._innerStream = null;
				this._owningStream = null;
				this._response = null;
				this._closed = true;
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x000ED354 File Offset: 0x000EB954
		private void CheckDisposed()
		{
			if (this._closed)
			{
				throw new ObjectDisposedException("ResponseStream");
			}
		}

		// Token: 0x040015E9 RID: 5609
		private bool _closed;

		// Token: 0x040015EA RID: 5610
		private Stream _innerStream;

		// Token: 0x040015EB RID: 5611
		private Package _container;

		// Token: 0x040015EC RID: 5612
		private Stream _owningStream;

		// Token: 0x040015ED RID: 5613
		private PackWebResponse _response;
	}
}
