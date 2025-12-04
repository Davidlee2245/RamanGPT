using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Text;
using System.Threading;
using System.Windows.Threading;
using Microsoft.Win32.SafeHandles;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200087B RID: 2171
	internal static class BitmapDownload
	{
		// Token: 0x06005553 RID: 21843 RVA: 0x0019EF7C File Offset: 0x0019D57C
		static BitmapDownload()
		{
			BitmapDownload._waitEvent = new AutoResetEvent(false);
			BitmapDownload._workQueue = Queue.Synchronized(new Queue());
			BitmapDownload._uriTable = Hashtable.Synchronized(new Hashtable());
			BitmapDownload._readCallback = new AsyncCallback(BitmapDownload.ReadCallback);
			BitmapDownload._responseCallback = new AsyncCallback(BitmapDownload.ResponseCallback);
			BitmapDownload._thread = new Thread(new ThreadStart(BitmapDownload.DownloadThreadProc));
			BitmapDownload._syncLock = new object();
		}

		// Token: 0x06005554 RID: 21844 RVA: 0x0019F000 File Offset: 0x0019D600
		internal static void BeginDownload(BitmapDecoder decoder, Uri uri, RequestCachePolicy uriCachePolicy, Stream stream)
		{
			object syncLock = BitmapDownload._syncLock;
			lock (syncLock)
			{
				if (!BitmapDownload._thread.IsAlive)
				{
					BitmapDownload._thread.IsBackground = true;
					BitmapDownload._thread.Start();
				}
			}
			QueueEntry queueEntry;
			if (uri != null)
			{
				syncLock = BitmapDownload._syncLock;
				lock (syncLock)
				{
					if (BitmapDownload._uriTable[uri] != null)
					{
						queueEntry = (QueueEntry)BitmapDownload._uriTable[uri];
						queueEntry.decoders.Add(new WeakReference(decoder));
						return;
					}
				}
			}
			queueEntry = new QueueEntry();
			queueEntry.decoders = new List<WeakReference>();
			syncLock = BitmapDownload._syncLock;
			lock (syncLock)
			{
				queueEntry.decoders.Add(new WeakReference(decoder));
			}
			queueEntry.inputUri = uri;
			queueEntry.inputStream = stream;
			string localPath = WinInet.InternetCacheFolder.LocalPath;
			bool flag2 = false;
			StringBuilder stringBuilder = new StringBuilder(260);
			UnsafeNativeMethods.GetTempFileName(localPath, "WPF", 0U, stringBuilder);
			try
			{
				string text = stringBuilder.ToString();
				SafeFileHandle safeFileHandle = UnsafeNativeMethods.CreateFile(text, 3221225472U, 0U, null, 2, 67109120, IntPtr.Zero);
				if (safeFileHandle.IsInvalid)
				{
					throw new Win32Exception();
				}
				queueEntry.outputStream = new FileStream(safeFileHandle, FileAccess.ReadWrite);
				queueEntry.streamPath = text;
				flag2 = true;
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
			}
			if (!flag2)
			{
				throw new IOException(SR.Get("Image_CannotCreateTempFile"));
			}
			queueEntry.readBuffer = new byte[1024];
			queueEntry.contentLength = -1L;
			queueEntry.contentType = string.Empty;
			queueEntry.lastPercent = 0;
			if (uri != null)
			{
				syncLock = BitmapDownload._syncLock;
				lock (syncLock)
				{
					BitmapDownload._uriTable[uri] = queueEntry;
				}
			}
			if (stream == null)
			{
				queueEntry.webRequest = WpfWebRequestHelper.CreateRequest(uri);
				if (uriCachePolicy != null)
				{
					queueEntry.webRequest.CachePolicy = uriCachePolicy;
				}
				queueEntry.webRequest.BeginGetResponse(BitmapDownload._responseCallback, queueEntry);
				return;
			}
			BitmapDownload._workQueue.Enqueue(queueEntry);
			BitmapDownload._waitEvent.Set();
		}

		// Token: 0x06005555 RID: 21845 RVA: 0x0019F268 File Offset: 0x0019D868
		internal static void DownloadThreadProc()
		{
			Queue workQueue = BitmapDownload._workQueue;
			for (;;)
			{
				BitmapDownload._waitEvent.WaitOne();
				while (workQueue.Count != 0)
				{
					QueueEntry queueEntry = (QueueEntry)workQueue.Dequeue();
					try
					{
						queueEntry.inputStream.BeginRead(queueEntry.readBuffer, 0, 1024, BitmapDownload._readCallback, queueEntry);
					}
					catch (Exception e)
					{
						BitmapDownload.MarshalException(queueEntry, e);
					}
					finally
					{
						queueEntry = null;
					}
				}
			}
		}

		// Token: 0x06005556 RID: 21846 RVA: 0x0019F2E8 File Offset: 0x0019D8E8
		private static void ResponseCallback(IAsyncResult result)
		{
			QueueEntry queueEntry = (QueueEntry)result.AsyncState;
			try
			{
				WebResponse webResponse = WpfWebRequestHelper.EndGetResponse(queueEntry.webRequest, result);
				queueEntry.inputStream = webResponse.GetResponseStream();
				queueEntry.contentLength = webResponse.ContentLength;
				queueEntry.contentType = webResponse.ContentType;
				queueEntry.webRequest = null;
				BitmapDownload._workQueue.Enqueue(queueEntry);
				BitmapDownload._waitEvent.Set();
			}
			catch (Exception e)
			{
				BitmapDownload.MarshalException(queueEntry, e);
			}
		}

		// Token: 0x06005557 RID: 21847 RVA: 0x0019F36C File Offset: 0x0019D96C
		private static void ReadCallback(IAsyncResult result)
		{
			QueueEntry queueEntry = (QueueEntry)result.AsyncState;
			int num = 0;
			try
			{
				num = queueEntry.inputStream.EndRead(result);
			}
			catch (Exception e)
			{
				BitmapDownload.MarshalException(queueEntry, e);
			}
			if (num == 0)
			{
				queueEntry.inputStream.Close();
				queueEntry.inputStream = null;
				queueEntry.outputStream.Flush();
				queueEntry.outputStream.Seek(0L, SeekOrigin.Begin);
				object syncLock = BitmapDownload._syncLock;
				lock (syncLock)
				{
					foreach (WeakReference weakReference in queueEntry.decoders)
					{
						LateBoundBitmapDecoder lateBoundBitmapDecoder = weakReference.Target as LateBoundBitmapDecoder;
						if (lateBoundBitmapDecoder != null)
						{
							BitmapDownload.MarshalEvents(lateBoundBitmapDecoder, new DispatcherOperationCallback(lateBoundBitmapDecoder.ProgressCallback), 100);
							BitmapDownload.MarshalEvents(lateBoundBitmapDecoder, new DispatcherOperationCallback(lateBoundBitmapDecoder.DownloadCallback), queueEntry.outputStream);
						}
					}
				}
				if (!(queueEntry.inputUri != null))
				{
					return;
				}
				syncLock = BitmapDownload._syncLock;
				lock (syncLock)
				{
					BitmapDownload._uriTable[queueEntry.inputUri] = null;
					return;
				}
			}
			queueEntry.outputStream.Write(queueEntry.readBuffer, 0, num);
			if (queueEntry.contentLength > 0L)
			{
				int num2 = (int)Math.Floor(100.0 * (double)queueEntry.outputStream.Length / (double)queueEntry.contentLength);
				if (num2 != queueEntry.lastPercent)
				{
					queueEntry.lastPercent = num2;
					object syncLock = BitmapDownload._syncLock;
					lock (syncLock)
					{
						foreach (WeakReference weakReference2 in queueEntry.decoders)
						{
							LateBoundBitmapDecoder lateBoundBitmapDecoder2 = weakReference2.Target as LateBoundBitmapDecoder;
							if (lateBoundBitmapDecoder2 != null)
							{
								BitmapDownload.MarshalEvents(lateBoundBitmapDecoder2, new DispatcherOperationCallback(lateBoundBitmapDecoder2.ProgressCallback), num2);
							}
						}
					}
				}
			}
			BitmapDownload._workQueue.Enqueue(queueEntry);
			BitmapDownload._waitEvent.Set();
		}

		// Token: 0x06005558 RID: 21848 RVA: 0x0019F5D8 File Offset: 0x0019DBD8
		private static void MarshalEvents(LateBoundBitmapDecoder decoder, DispatcherOperationCallback doc, object arg)
		{
			Dispatcher dispatcher = decoder.Dispatcher;
			if (dispatcher != null)
			{
				dispatcher.BeginInvoke(DispatcherPriority.Normal, doc, arg);
			}
		}

		// Token: 0x06005559 RID: 21849 RVA: 0x0019F5FC File Offset: 0x0019DBFC
		private static void MarshalException(QueueEntry entry, Exception e)
		{
			object syncLock = BitmapDownload._syncLock;
			lock (syncLock)
			{
				foreach (WeakReference weakReference in entry.decoders)
				{
					LateBoundBitmapDecoder lateBoundBitmapDecoder = weakReference.Target as LateBoundBitmapDecoder;
					if (lateBoundBitmapDecoder != null)
					{
						BitmapDownload.MarshalEvents(lateBoundBitmapDecoder, new DispatcherOperationCallback(lateBoundBitmapDecoder.ExceptionCallback), e);
					}
				}
				if (entry.inputUri != null)
				{
					object syncLock2 = BitmapDownload._syncLock;
					lock (syncLock2)
					{
						BitmapDownload._uriTable[entry.inputUri] = null;
					}
				}
			}
		}

		// Token: 0x04002F8E RID: 12174
		internal static AutoResetEvent _waitEvent = new AutoResetEvent(false);

		// Token: 0x04002F8F RID: 12175
		internal static Queue _workQueue;

		// Token: 0x04002F90 RID: 12176
		internal static Hashtable _uriTable;

		// Token: 0x04002F91 RID: 12177
		internal static AsyncCallback _readCallback;

		// Token: 0x04002F92 RID: 12178
		internal static AsyncCallback _responseCallback;

		// Token: 0x04002F93 RID: 12179
		private static Thread _thread;

		// Token: 0x04002F94 RID: 12180
		private static object _syncLock;

		// Token: 0x04002F95 RID: 12181
		private const int READ_SIZE = 1024;
	}
}
