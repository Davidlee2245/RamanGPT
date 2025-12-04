using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x0200006E RID: 110
	internal sealed class CallbackHandler : IDisposable
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x000340B8 File Offset: 0x000326B8
		internal CallbackHandler()
		{
			this._resetEvent = new AutoResetEvent(false);
			this._callbackDelegate = new CallbackDelegate(this.OnStatus);
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x000340DE File Offset: 0x000326DE
		internal CallbackDelegate CallbackDelegate
		{
			get
			{
				return this._callbackDelegate;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x000340E6 File Offset: 0x000326E6
		internal string CallbackData
		{
			get
			{
				return this._callbackData;
			}
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x000340EE File Offset: 0x000326EE
		internal void WaitForCompletion()
		{
			this._resetEvent.WaitOne();
			if (this._exception != null)
			{
				throw this._exception;
			}
			Errors.ThrowOnErrorCode(this._hr);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00034116 File Offset: 0x00032716
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00034128 File Offset: 0x00032728
		private int OnStatus(StatusMessage status, int hr, IntPtr pvParam, IntPtr pvContext)
		{
			if ((long)hr == 315140L || hr < 0)
			{
				this._exception = null;
				try
				{
					this._hr = hr;
					if (pvParam != IntPtr.Zero)
					{
						this._callbackData = Marshal.PtrToStringUni(pvParam);
					}
				}
				catch (Exception exception)
				{
					this._exception = exception;
				}
				finally
				{
					this._resetEvent.Set();
				}
			}
			return 0;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x000341A0 File Offset: 0x000327A0
		private void Dispose(bool disposing)
		{
			if (disposing && this._resetEvent != null)
			{
				this._resetEvent.Set();
				((IDisposable)this._resetEvent).Dispose();
			}
		}

		// Token: 0x040008D4 RID: 2260
		private CallbackDelegate _callbackDelegate;

		// Token: 0x040008D5 RID: 2261
		private AutoResetEvent _resetEvent;

		// Token: 0x040008D6 RID: 2262
		private string _callbackData;

		// Token: 0x040008D7 RID: 2263
		private int _hr;

		// Token: 0x040008D8 RID: 2264
		private Exception _exception;

		// Token: 0x040008D9 RID: 2265
		private const uint S_DRM_COMPLETED = 315140U;
	}
}
