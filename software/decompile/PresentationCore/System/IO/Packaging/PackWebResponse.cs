using System;
using System.Net;
using System.Threading;
using MS.Internal;
using MS.Internal.IO.Packaging;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.IO.Packaging
{
	// Token: 0x02000324 RID: 804
	public sealed class PackWebResponse : WebResponse
	{
		// Token: 0x0600219F RID: 8607 RVA: 0x000ED36C File Offset: 0x000EB96C
		internal PackWebResponse(Uri uri, Uri innerUri, Uri partName, WebRequest innerRequest)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (innerUri == null)
			{
				throw new ArgumentNullException("innerUri");
			}
			if (innerRequest == null)
			{
				throw new ArgumentNullException("innerRequest");
			}
			this._lockObject = new object();
			this._uri = uri;
			this._innerUri = innerUri;
			this._partName = partName;
			this._webRequest = innerRequest;
			this._mimeType = null;
			this._responseAvailable = new ManualResetEvent(false);
			if (innerRequest.Timeout != -1)
			{
				this._timeoutTimer = new Timer(new TimerCallback(this.TimeoutCallback), null, innerRequest.Timeout, -1);
			}
			this._webRequest.BeginGetResponse(new AsyncCallback(this.ResponseCallback), this);
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x000ED434 File Offset: 0x000EBA34
		internal PackWebResponse(Uri uri, Uri innerUri, Uri partName, Package cacheEntry, bool cachedPackageIsThreadSafe)
		{
			this._lockObject = new object();
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (innerUri == null)
			{
				throw new ArgumentNullException("innerUri");
			}
			if (partName == null)
			{
				throw new ArgumentNullException("partName");
			}
			if (cacheEntry == null)
			{
				throw new ArgumentNullException("cacheEntry");
			}
			this._uri = uri;
			this._innerUri = innerUri;
			this._partName = partName;
			this._mimeType = null;
			this._cachedResponse = new PackWebResponse.CachedResponse(this, cacheEntry, cachedPackageIsThreadSafe);
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x000ED4CC File Offset: 0x000EBACC
		public override Stream GetResponseStream()
		{
			this.CheckDisposed();
			if (this.FromPackageCache)
			{
				return this._cachedResponse.GetResponseStream();
			}
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordXPS, EventTrace.Event.WClientDRXGetStreamBegin);
			if (this._responseStream == null)
			{
				this.WaitForResponse();
				long contentLength = this._fullResponse.ContentLength;
				this._responseStream = this._fullResponse.GetResponseStream();
				if (!this._responseStream.CanSeek || !this._innerUri.IsFile)
				{
					this._responseStream = new NetStream(this._responseStream, contentLength, this._innerUri, this._webRequest, this._fullResponse);
					this._responseStream = new BufferedStream(this._responseStream);
				}
				if (this._partName == null)
				{
					this._fullStreamLength = contentLength;
					this._mimeType = WpfWebRequestHelper.GetContentType(this._fullResponse);
					this._responseStream = new ResponseStream(this._responseStream, this);
				}
				else
				{
					Package package = Package.Open(this._responseStream);
					if (!package.PartExists(this._partName))
					{
						throw new WebException(SR.Get("WebResponsePartNotFound"));
					}
					PackagePart part = package.GetPart(this._partName);
					Stream seekableStream = part.GetSeekableStream(FileMode.Open, FileAccess.Read);
					this._mimeType = new ContentType(part.ContentType);
					this._fullStreamLength = seekableStream.Length;
					this._responseStream = new ResponseStream(seekableStream, this, this._responseStream, package);
				}
				if (this._fullStreamLength >= 0L)
				{
					this._lengthAvailable = true;
				}
			}
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordXPS, EventTrace.Event.WClientDRXGetStreamEnd);
			return this._responseStream;
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x000ED64A File Offset: 0x000EBC4A
		public override void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060021A3 RID: 8611 RVA: 0x000ED653 File Offset: 0x000EBC53
		public WebResponse InnerResponse
		{
			get
			{
				this.CheckDisposed();
				if (this.FromPackageCache)
				{
					return null;
				}
				this.WaitForResponse();
				return this._fullResponse;
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060021A4 RID: 8612 RVA: 0x000ED671 File Offset: 0x000EBC71
		public override WebHeaderCollection Headers
		{
			get
			{
				this.CheckDisposed();
				if (this.FromPackageCache)
				{
					return this._cachedResponse.Headers;
				}
				this.WaitForResponse();
				return this._fullResponse.Headers;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060021A5 RID: 8613 RVA: 0x000ED69E File Offset: 0x000EBC9E
		public override Uri ResponseUri
		{
			get
			{
				this.CheckDisposed();
				if (this.FromPackageCache)
				{
					return this._uri;
				}
				this.WaitForResponse();
				return PackUriHelper.Create(this._fullResponse.ResponseUri, this._partName);
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060021A6 RID: 8614 RVA: 0x000ED6D1 File Offset: 0x000EBCD1
		public override bool IsFromCache
		{
			get
			{
				this.CheckDisposed();
				if (this.FromPackageCache)
				{
					return true;
				}
				this.WaitForResponse();
				return this._fullResponse.IsFromCache;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x000ED6F4 File Offset: 0x000EBCF4
		public override string ContentType
		{
			get
			{
				this.CheckDisposed();
				if (!this.FromPackageCache)
				{
					this.WaitForResponse();
				}
				if (this._mimeType == null)
				{
					this.GetResponseStream();
				}
				return this._mimeType.ToString();
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x000ED724 File Offset: 0x000EBD24
		public override long ContentLength
		{
			get
			{
				this.CheckDisposed();
				if (this.FromPackageCache)
				{
					return this._cachedResponse.ContentLength;
				}
				this.WaitForResponse();
				if (!this._lengthAvailable)
				{
					this._fullStreamLength = this.GetResponseStream().Length;
					this._lengthAvailable = true;
				}
				return this._fullStreamLength;
			}
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x000ED778 File Offset: 0x000EBD78
		private void AbortResponse()
		{
			try
			{
				if (!this._responseAvailable.WaitOne(0, false))
				{
					this._webRequest.Abort();
				}
			}
			catch (NotImplementedException)
			{
			}
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x000ED7B4 File Offset: 0x000EBDB4
		protected override void Dispose(bool disposing)
		{
			if (!this._disposed && disposing)
			{
				if (this._disposed)
				{
					return;
				}
				if (this.FromPackageCache)
				{
					this._cachedResponse.Close();
					this._cachedResponse = null;
					return;
				}
				object lockObject = this._lockObject;
				lock (lockObject)
				{
					try
					{
						this.AbortResponse();
						this._disposed = true;
						if (this._responseStream != null)
						{
							this._responseStream.Close();
						}
						if (this._fullResponse != null)
						{
							((IDisposable)this._fullResponse).Dispose();
						}
						this._responseAvailable.Close();
						if (this._timeoutTimer != null)
						{
							this._timeoutTimer.Dispose();
						}
					}
					finally
					{
						this._timeoutTimer = null;
						this._responseStream = null;
						this._fullResponse = null;
						this._responseAvailable = null;
					}
				}
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060021AB RID: 8619 RVA: 0x000ED8A0 File Offset: 0x000EBEA0
		private bool FromPackageCache
		{
			get
			{
				return this._cachedResponse != null;
			}
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x000ED8AB File Offset: 0x000EBEAB
		private void CheckDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("PackWebResponse");
			}
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x000ED8C0 File Offset: 0x000EBEC0
		private void ResponseCallback(IAsyncResult ar)
		{
			object lockObject = this._lockObject;
			lock (lockObject)
			{
				try
				{
					if (!this._disposed)
					{
						if (this._timeoutTimer != null)
						{
							this._timeoutTimer.Dispose();
						}
						this._fullResponse = WpfWebRequestHelper.EndGetResponse(this._webRequest, ar);
					}
				}
				catch (WebException responseException)
				{
					this._responseException = responseException;
					this._responseError = true;
				}
				catch
				{
					this._responseError = true;
					throw;
				}
				finally
				{
					this._timeoutTimer = null;
					if (!this._disposed)
					{
						this._responseAvailable.Set();
					}
				}
			}
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x000ED984 File Offset: 0x000EBF84
		private void WaitForResponse()
		{
			this._responseAvailable.WaitOne();
			if (!this._responseError)
			{
				return;
			}
			if (this._responseException == null)
			{
				throw new WebException(SR.Get("WebResponseFailure"));
			}
			throw this._responseException;
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x000ED9BC File Offset: 0x000EBFBC
		private void TimeoutCallback(object stateInfo)
		{
			object lockObject = this._lockObject;
			lock (lockObject)
			{
				if (!this._disposed)
				{
					try
					{
						if (!this._responseAvailable.WaitOne(0, false))
						{
							this._responseError = true;
							this._responseException = new WebException(SR.Get("WebRequestTimeout", null), WebExceptionStatus.Timeout);
						}
						if (this._timeoutTimer != null)
						{
							this._timeoutTimer.Dispose();
						}
					}
					finally
					{
						this._timeoutTimer = null;
						if (!this._disposed)
						{
							this._responseAvailable.Set();
						}
					}
				}
			}
		}

		// Token: 0x040015EE RID: 5614
		private ContentType _mimeType;

		// Token: 0x040015EF RID: 5615
		private const int _bufferSize = 4096;

		// Token: 0x040015F0 RID: 5616
		private Uri _uri;

		// Token: 0x040015F1 RID: 5617
		private Uri _innerUri;

		// Token: 0x040015F2 RID: 5618
		private Uri _partName;

		// Token: 0x040015F3 RID: 5619
		private bool _disposed;

		// Token: 0x040015F4 RID: 5620
		private WebRequest _webRequest;

		// Token: 0x040015F5 RID: 5621
		private WebResponse _fullResponse;

		// Token: 0x040015F6 RID: 5622
		private long _fullStreamLength;

		// Token: 0x040015F7 RID: 5623
		private Stream _responseStream;

		// Token: 0x040015F8 RID: 5624
		private bool _responseError;

		// Token: 0x040015F9 RID: 5625
		private Exception _responseException;

		// Token: 0x040015FA RID: 5626
		private Timer _timeoutTimer;

		// Token: 0x040015FB RID: 5627
		private ManualResetEvent _responseAvailable;

		// Token: 0x040015FC RID: 5628
		private bool _lengthAvailable;

		// Token: 0x040015FD RID: 5629
		private PackWebResponse.CachedResponse _cachedResponse;

		// Token: 0x040015FE RID: 5630
		private object _lockObject;

		// Token: 0x0200039A RID: 922
		private class CachedResponse
		{
			// Token: 0x06002639 RID: 9785 RVA: 0x0010A3B7 File Offset: 0x001089B7
			internal CachedResponse(PackWebResponse parent, Package cacheEntry, bool cachedPackageIsThreadSafe)
			{
				this._parent = parent;
				this._cacheEntry = cacheEntry;
				this._cachedPackageIsThreadSafe = cachedPackageIsThreadSafe;
			}

			// Token: 0x0600263A RID: 9786 RVA: 0x0010A3D4 File Offset: 0x001089D4
			internal Stream GetResponseStream()
			{
				Package cacheEntry = this._cacheEntry;
				lock (cacheEntry)
				{
					if (this._parent._responseStream == null)
					{
						if (!(this._parent._partName == null))
						{
							PackagePart part = this._cacheEntry.GetPart(this._parent._partName);
							Stream stream = part.GetSeekableStream(FileMode.Open, FileAccess.Read);
							if (!this._cachedPackageIsThreadSafe)
							{
								stream = new SynchronizingStream(stream, this._cacheEntry);
							}
							this._parent._mimeType = new ContentType(part.ContentType);
							this._parent._lengthAvailable = stream.CanSeek;
							if (stream.CanSeek)
							{
								this._parent._fullStreamLength = stream.Length;
							}
							this._parent._responseStream = stream;
						}
					}
				}
				return this._parent._responseStream;
			}

			// Token: 0x0600263B RID: 9787 RVA: 0x0010A4C4 File Offset: 0x00108AC4
			internal void Close()
			{
				try
				{
					this._parent._disposed = true;
					if (this._parent._responseStream != null)
					{
						this._parent._responseStream.Close();
					}
				}
				finally
				{
					this._cacheEntry = null;
					this._parent._uri = null;
					this._parent._mimeType = null;
					this._parent._innerUri = null;
					this._parent._partName = null;
					this._parent._responseStream = null;
					this._parent = null;
				}
			}

			// Token: 0x1700075D RID: 1885
			// (get) Token: 0x0600263C RID: 9788 RVA: 0x0010A558 File Offset: 0x00108B58
			internal WebHeaderCollection Headers
			{
				get
				{
					return new WebHeaderCollection();
				}
			}

			// Token: 0x1700075E RID: 1886
			// (get) Token: 0x0600263D RID: 9789 RVA: 0x0010A55F File Offset: 0x00108B5F
			public long ContentLength
			{
				get
				{
					if (!this._parent._lengthAvailable)
					{
						this.GetResponseStream();
					}
					return this._parent._fullStreamLength;
				}
			}

			// Token: 0x04001BDD RID: 7133
			private PackWebResponse _parent;

			// Token: 0x04001BDE RID: 7134
			private Package _cacheEntry;

			// Token: 0x04001BDF RID: 7135
			private bool _cachedPackageIsThreadSafe;
		}
	}
}
