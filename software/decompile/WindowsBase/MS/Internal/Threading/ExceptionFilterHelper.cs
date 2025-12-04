using System;

namespace MS.Internal.Threading
{
	// Token: 0x02000065 RID: 101
	internal sealed class ExceptionFilterHelper
	{
		// Token: 0x06000461 RID: 1121 RVA: 0x0003273E File Offset: 0x00030D3E
		internal ExceptionFilterHelper(InternalRealCallDelegate internalRealCall, FilterExceptionDelegate filterException, CatchExceptionDelegate catchException)
		{
			this._internalRealCall = internalRealCall;
			this._filterException = filterException;
			this._catchException = catchException;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0003275C File Offset: 0x00030D5C
		internal object TryCatchWhen(object source, Delegate method, object args, int numArgs, Delegate catchHandler)
		{
			object result = null;
			try
			{
				result = this._internalRealCall(method, args, numArgs);
			}
			catch (Exception e) when (this._filterException(source, e))
			{
				if (!this._catchException(source, e, catchHandler))
				{
					throw;
				}
			}
			return result;
		}

		// Token: 0x040008BF RID: 2239
		private InternalRealCallDelegate _internalRealCall;

		// Token: 0x040008C0 RID: 2240
		private FilterExceptionDelegate _filterException;

		// Token: 0x040008C1 RID: 2241
		private CatchExceptionDelegate _catchException;
	}
}
