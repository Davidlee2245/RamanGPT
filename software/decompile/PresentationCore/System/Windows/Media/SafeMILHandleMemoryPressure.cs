using System;
using System.Threading;

namespace System.Windows.Media
{
	// Token: 0x020006C3 RID: 1731
	internal class SafeMILHandleMemoryPressure
	{
		// Token: 0x060043AF RID: 17327 RVA: 0x0016BD51 File Offset: 0x0016A351
		internal SafeMILHandleMemoryPressure(long gcPressure)
		{
			this._gcPressure = gcPressure;
			this._refCount = 0;
			GC.AddMemoryPressure(this._gcPressure);
		}

		// Token: 0x060043B0 RID: 17328 RVA: 0x0016BD72 File Offset: 0x0016A372
		internal void AddRef()
		{
			Interlocked.Increment(ref this._refCount);
		}

		// Token: 0x060043B1 RID: 17329 RVA: 0x0016BD80 File Offset: 0x0016A380
		internal void Release()
		{
			if (Interlocked.Decrement(ref this._refCount) == 0)
			{
				GC.RemoveMemoryPressure(this._gcPressure);
				this._gcPressure = 0L;
			}
		}

		// Token: 0x04002B0F RID: 11023
		private long _gcPressure;

		// Token: 0x04002B10 RID: 11024
		private int _refCount;
	}
}
