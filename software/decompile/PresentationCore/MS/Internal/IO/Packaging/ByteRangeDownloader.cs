using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x0200031C RID: 796
	[FriendAccessAllowed]
	internal class ByteRangeDownloader : IDisposable
	{
		// Token: 0x06002129 RID: 8489 RVA: 0x000EB2C4 File Offset: 0x000E98C4
		internal ByteRangeDownloader(Uri requestedUri, string tempFileName, SafeWaitHandle eventHandle) : this(requestedUri, eventHandle)
		{
			if (tempFileName == null)
			{
				throw new ArgumentNullException("tempFileName");
			}
			if (tempFileName.Length <= 0)
			{
				throw new ArgumentException(SR.Get("InvalidTempFileName"), "tempFileName");
			}
			this._tempFileStream = File.Open(tempFileName, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x000EB314 File Offset: 0x000E9914
		internal ByteRangeDownloader(Uri requestedUri, Stream tempStream, SafeWaitHandle eventHandle, Mutex fileMutex) : this(requestedUri, eventHandle)
		{
			this._tempFileStream = tempStream;
			this._fileMutex = fileMutex;
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x000EB32D File Offset: 0x000E992D
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x000EB33C File Offset: 0x000E993C
		protected virtual void Dispose(bool disposing)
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
							if (this.FileMutex == null && this._tempFileStream != null)
							{
								this._tempFileStream.Close();
							}
						}
						finally
						{
							this._requestedUri = null;
							this._byteRangesInProgress = null;
							this._requestsOnWait = null;
							this._byteRangesAvailable = null;
							this._tempFileStream = null;
							this._eventHandle = null;
							this._proxy = null;
							this._credentials = null;
							this._cachePolicy = null;
							this._disposed = true;
						}
					}
				}
			}
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x000EB3F4 File Offset: 0x000E99F4
		internal int[,] GetDownloadedByteRanges()
		{
			int[,] array = null;
			this.CheckDisposed();
			object syncObject = this._syncObject;
			lock (syncObject)
			{
				this.CheckErroredOutCondition();
				int num = this._byteRangesAvailable.Count / 2;
				array = new int[num, 2];
				for (int i = 0; i < num; i++)
				{
					array[i, 0] = (int)this._byteRangesAvailable[i * 2];
					array[i, 1] = (int)this._byteRangesAvailable[i * 2 + 1];
				}
				this._byteRangesAvailable.Clear();
			}
			return array;
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x000EB4AC File Offset: 0x000E9AAC
		internal void RequestByteRanges(int[,] byteRanges)
		{
			this.CheckDisposed();
			if (byteRanges == null)
			{
				throw new ArgumentNullException("byteRanges");
			}
			ByteRangeDownloader.CheckTwoDimensionalByteRanges(byteRanges);
			this._firstRequestMade = true;
			object syncObject = this._syncObject;
			lock (syncObject)
			{
				this.CheckErroredOutCondition();
				if (this._byteRangesInProgress == null)
				{
					this._webRequest = this.CreateHttpWebRequest(byteRanges);
					this._byteRangesInProgress = byteRanges;
					this._webRequest.BeginGetResponse(new AsyncCallback(this.ResponseCallback), this);
				}
				else
				{
					if (this._requestsOnWait == null)
					{
						this._requestsOnWait = new ArrayList(2);
					}
					for (int i = 0; i < byteRanges.GetLength(0); i++)
					{
						this._requestsOnWait.Add(byteRanges[i, 0]);
						this._requestsOnWait.Add(byteRanges[i, 1]);
					}
				}
			}
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x000EB59C File Offset: 0x000E9B9C
		internal static int[,] ConvertByteRanges(int[] inByteRanges)
		{
			ByteRangeDownloader.CheckOneDimensionalByteRanges(inByteRanges);
			int[,] array = new int[inByteRanges.Length / 2, 2];
			int i = 0;
			int num = 0;
			while (i < inByteRanges.Length)
			{
				array[num, 0] = inByteRanges[i];
				array[num, 1] = inByteRanges[i + 1];
				i++;
				i++;
				num++;
			}
			return array;
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x000EB5EC File Offset: 0x000E9BEC
		internal static int[] ConvertByteRanges(int[,] inByteRanges)
		{
			int[] array = new int[inByteRanges.Length];
			int i = 0;
			int num = 0;
			while (i < inByteRanges.GetLength(0))
			{
				array[num] = inByteRanges[i, 0];
				array[++num] = inByteRanges[i, 1];
				i++;
				num++;
			}
			return array;
		}

		// Token: 0x17000681 RID: 1665
		// (set) Token: 0x06002131 RID: 8497 RVA: 0x000EB638 File Offset: 0x000E9C38
		internal IWebProxy Proxy
		{
			set
			{
				this.CheckDisposed();
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!this._firstRequestMade)
				{
					this._proxy = value;
					return;
				}
				throw new InvalidOperationException(SR.Get("RequestAlreadyStarted"));
			}
		}

		// Token: 0x17000682 RID: 1666
		// (set) Token: 0x06002132 RID: 8498 RVA: 0x000EB66D File Offset: 0x000E9C6D
		internal ICredentials Credentials
		{
			set
			{
				this.CheckDisposed();
				this._credentials = value;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (set) Token: 0x06002133 RID: 8499 RVA: 0x000EB67C File Offset: 0x000E9C7C
		internal RequestCachePolicy CachePolicy
		{
			set
			{
				this.CheckDisposed();
				if (!this._firstRequestMade)
				{
					this._cachePolicy = value;
					return;
				}
				throw new InvalidOperationException(SR.Get("RequestAlreadyStarted"));
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x000EB6A3 File Offset: 0x000E9CA3
		internal Mutex FileMutex
		{
			get
			{
				this.CheckDisposed();
				return this._fileMutex;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06002135 RID: 8501 RVA: 0x000EB6B4 File Offset: 0x000E9CB4
		internal bool ErroredOut
		{
			get
			{
				this.CheckDisposed();
				object syncObject = this._syncObject;
				bool erroredOut;
				lock (syncObject)
				{
					erroredOut = this._erroredOut;
				}
				return erroredOut;
			}
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x000EB6FC File Offset: 0x000E9CFC
		private void CheckDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException(null, SR.Get("ByteRangeDownloaderDisposed"));
			}
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x000EB718 File Offset: 0x000E9D18
		private ByteRangeDownloader(Uri requestedUri, SafeWaitHandle eventHandle)
		{
			if (requestedUri == null)
			{
				throw new ArgumentNullException("requestedUri");
			}
			if (string.Compare(requestedUri.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal) != 0 && string.Compare(requestedUri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) != 0)
			{
				throw new ArgumentException(SR.Get("InvalidScheme"), "requestedUri");
			}
			if (eventHandle == null)
			{
				throw new ArgumentNullException("eventHandle");
			}
			if (eventHandle.IsInvalid || eventHandle.IsClosed)
			{
				throw new ArgumentException(SR.Get("InvalidEventHandle"), "eventHandle");
			}
			this._requestedUri = requestedUri;
			this._eventHandle = eventHandle;
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x000EB7DE File Offset: 0x000E9DDE
		private void CheckErroredOutCondition()
		{
			if (this._erroredOut)
			{
				throw new InvalidOperationException(SR.Get("ByteRangeDownloaderErroredOut"), this._erroredOutException);
			}
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x000EB800 File Offset: 0x000E9E00
		private HttpWebRequest CreateHttpWebRequest(int[,] byteRanges)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WpfWebRequestHelper.CreateRequest(this._requestedUri);
			httpWebRequest.ProtocolVersion = HttpVersion.Version11;
			httpWebRequest.Method = "GET";
			httpWebRequest.Proxy = this._proxy;
			httpWebRequest.Credentials = this._credentials;
			httpWebRequest.CachePolicy = this._cachePolicy;
			for (int i = 0; i < byteRanges.GetLength(0); i++)
			{
				httpWebRequest.AddRange(byteRanges[i, 0], byteRanges[i, 0] + byteRanges[i, 1] - 1);
			}
			return httpWebRequest;
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x000EB88C File Offset: 0x000E9E8C
		private void RaiseEvent(bool throwExceptionOnError)
		{
			if (this._eventHandle != null && !this._eventHandle.IsInvalid && !this._eventHandle.IsClosed && UnsafeNativeMethods.SetEvent(this._eventHandle) == 0 && throwExceptionOnError)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x000EB8CC File Offset: 0x000E9ECC
		private void ResponseCallback(IAsyncResult ar)
		{
			HttpWebResponse httpWebResponse = null;
			object syncObject = this._syncObject;
			lock (syncObject)
			{
				try
				{
					if (this._disposed)
					{
						return;
					}
					httpWebResponse = (HttpWebResponse)WpfWebRequestHelper.EndGetResponse(this._webRequest, ar);
					if (httpWebResponse.StatusCode == HttpStatusCode.PartialContent)
					{
						int num = this._byteRangesInProgress[0, 0];
						int num2 = num + this._byteRangesInProgress[0, 1] - 1;
						if (ByteRangeDownloader.CheckContentRange(httpWebResponse.Headers, num, ref num2))
						{
							if (this.WriteByteRange(httpWebResponse, num, num2 - num + 1))
							{
								this._byteRangesAvailable.Add(num);
								this._byteRangesAvailable.Add(num2 - num + 1);
							}
							else
							{
								this._erroredOut = true;
							}
						}
						else
						{
							this._erroredOut = true;
							this._erroredOutException = new NotSupportedException(SR.Get("ByteRangeRequestIsNotSupported"));
						}
					}
					else
					{
						this._erroredOut = true;
					}
				}
				catch (Exception erroredOutException)
				{
					this._erroredOut = true;
					this._erroredOutException = erroredOutException;
					throw;
				}
				catch
				{
					this._erroredOut = true;
					this._erroredOutException = null;
					throw;
				}
				finally
				{
					if (httpWebResponse != null)
					{
						httpWebResponse.Close();
					}
					this.RaiseEvent(!this._erroredOut);
				}
				if (!this._erroredOut)
				{
					this.ProcessWaitQueue();
				}
			}
		}

		// Token: 0x0600213C RID: 8508 RVA: 0x000EBA74 File Offset: 0x000EA074
		private bool Write(Stream s, int offset, int length)
		{
			this._tempFileStream.Seek((long)offset, SeekOrigin.Begin);
			while (length > 0)
			{
				int num = s.Read(this._buffer, 0, 4096);
				if (num == 0)
				{
					break;
				}
				this._tempFileStream.Write(this._buffer, 0, num);
				length -= num;
			}
			if (length != 0)
			{
				return false;
			}
			this._tempFileStream.Flush();
			return true;
		}

		// Token: 0x0600213D RID: 8509 RVA: 0x000EBAD8 File Offset: 0x000EA0D8
		private bool WriteByteRange(HttpWebResponse response, int offset, int length)
		{
			bool result = false;
			using (Stream responseStream = response.GetResponseStream())
			{
				if (this._buffer == null)
				{
					this._buffer = new byte[4096];
				}
				if (this._fileMutex != null)
				{
					try
					{
						this._fileMutex.WaitOne();
						object isolatedStorageFileLock = PackagingUtilities.IsolatedStorageFileLock;
						lock (isolatedStorageFileLock)
						{
							return this.Write(responseStream, offset, length);
						}
					}
					finally
					{
						this._fileMutex.ReleaseMutex();
					}
				}
				result = this.Write(responseStream, offset, length);
			}
			return result;
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x000EBB8C File Offset: 0x000EA18C
		private void ProcessWaitQueue()
		{
			if (this._requestsOnWait != null && this._requestsOnWait.Count > 0)
			{
				this._byteRangesInProgress[0, 0] = (int)this._requestsOnWait[0];
				this._byteRangesInProgress[0, 1] = (int)this._requestsOnWait[1];
				this._requestsOnWait.RemoveRange(0, 2);
				this._webRequest = this.CreateHttpWebRequest(this._byteRangesInProgress);
				this._webRequest.BeginGetResponse(new AsyncCallback(this.ResponseCallback), this);
				return;
			}
			this._byteRangesInProgress = null;
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x000EBC30 File Offset: 0x000EA230
		private static void CheckOneDimensionalByteRanges(int[] byteRanges)
		{
			if (byteRanges.Length < 2 || byteRanges.Length % 2 != 0)
			{
				throw new ArgumentException(SR.Get("InvalidByteRanges", new object[]
				{
					"byteRanges"
				}));
			}
			for (int i = 0; i < byteRanges.Length; i++)
			{
				if (byteRanges[i] < 0 || byteRanges[i + 1] <= 0)
				{
					throw new ArgumentException(SR.Get("InvalidByteRanges", new object[]
					{
						"byteRanges"
					}));
				}
				i++;
			}
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x000EBCA8 File Offset: 0x000EA2A8
		private static void CheckTwoDimensionalByteRanges(int[,] byteRanges)
		{
			if (byteRanges.GetLength(0) <= 0 || byteRanges.GetLength(1) != 2)
			{
				throw new ArgumentException(SR.Get("InvalidByteRanges", new object[]
				{
					"byteRanges"
				}));
			}
			for (int i = 0; i < byteRanges.GetLength(0); i++)
			{
				if (byteRanges[i, 0] < 0 || byteRanges[i, 1] <= 0)
				{
					throw new ArgumentException(SR.Get("InvalidByteRanges", new object[]
					{
						"byteRanges"
					}));
				}
			}
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x000EBD30 File Offset: 0x000EA330
		private static bool CheckContentRange(WebHeaderCollection responseHeaders, int beginOffset, ref int endOffset)
		{
			string text = responseHeaders["Content-Range"];
			if (text == null)
			{
				return false;
			}
			text = text.ToUpperInvariant();
			if (text.Length == 0 || !text.StartsWith("BYTES ", StringComparison.Ordinal))
			{
				return false;
			}
			int num = text.IndexOf('-');
			if (num == -1)
			{
				return false;
			}
			int num2 = int.Parse(text.Substring("BYTES ".Length, num - "BYTES ".Length), NumberStyles.None, NumberFormatInfo.InvariantInfo);
			text = text.Substring(num + 1);
			num = text.IndexOf('/');
			if (num == -1)
			{
				return false;
			}
			int num3 = int.Parse(text.Substring(0, num), NumberStyles.None, NumberFormatInfo.InvariantInfo);
			text = text.Substring(num + 1);
			if (string.CompareOrdinal(text, "*") != 0)
			{
				int.Parse(text, NumberStyles.None, NumberFormatInfo.InvariantInfo);
			}
			bool flag = num2 <= num3 && beginOffset == num2;
			if (flag && num3 < endOffset)
			{
				endOffset = num3;
			}
			return flag;
		}

		// Token: 0x040015A2 RID: 5538
		private bool _firstRequestMade;

		// Token: 0x040015A3 RID: 5539
		private bool _disposed;

		// Token: 0x040015A4 RID: 5540
		private object _syncObject = new object();

		// Token: 0x040015A5 RID: 5541
		private bool _erroredOut;

		// Token: 0x040015A6 RID: 5542
		private Exception _erroredOutException;

		// Token: 0x040015A7 RID: 5543
		private Uri _requestedUri;

		// Token: 0x040015A8 RID: 5544
		private RequestCachePolicy _cachePolicy;

		// Token: 0x040015A9 RID: 5545
		private IWebProxy _proxy;

		// Token: 0x040015AA RID: 5546
		private ICredentials _credentials;

		// Token: 0x040015AB RID: 5547
		private CookieContainer _cookieContainer = new CookieContainer(1);

		// Token: 0x040015AC RID: 5548
		private SafeWaitHandle _eventHandle;

		// Token: 0x040015AD RID: 5549
		private Mutex _fileMutex;

		// Token: 0x040015AE RID: 5550
		private Stream _tempFileStream;

		// Token: 0x040015AF RID: 5551
		private ArrayList _byteRangesAvailable = new ArrayList(2);

		// Token: 0x040015B0 RID: 5552
		private ArrayList _requestsOnWait;

		// Token: 0x040015B1 RID: 5553
		private int[,] _byteRangesInProgress;

		// Token: 0x040015B2 RID: 5554
		private HttpWebRequest _webRequest;

		// Token: 0x040015B3 RID: 5555
		private byte[] _buffer;

		// Token: 0x040015B4 RID: 5556
		private const int WriteBufferSize = 4096;

		// Token: 0x040015B5 RID: 5557
		private const int TimeOut = 5000;

		// Token: 0x040015B6 RID: 5558
		private const int Offset_Index = 0;

		// Token: 0x040015B7 RID: 5559
		private const int Length_Index = 1;

		// Token: 0x040015B8 RID: 5560
		private const string ByteRangeUnit = "BYTES ";

		// Token: 0x040015B9 RID: 5561
		private const string ContentRangeHeader = "Content-Range";
	}
}
