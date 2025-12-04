using System;
using System.Threading;

namespace dnlib.Threading
{
	// Token: 0x0200001C RID: 28
	internal class Lock
	{
		// Token: 0x0600008F RID: 143 RVA: 0x00003507 File Offset: 0x00001707
		public static Lock Create()
		{
			return new Lock();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000350E File Offset: 0x0000170E
		private Lock()
		{
			this.lockObj = new object();
			this.recurseCount = 0;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00003528 File Offset: 0x00001728
		public void EnterReadLock()
		{
			Monitor.Enter(this.lockObj);
			if (this.recurseCount != 0)
			{
				Monitor.Exit(this.lockObj);
				throw new LockException("Recursive locks aren't supported");
			}
			this.recurseCount++;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00003561 File Offset: 0x00001761
		public void ExitReadLock()
		{
			if (this.recurseCount <= 0)
			{
				throw new LockException("Too many exit lock method calls");
			}
			this.recurseCount--;
			Monitor.Exit(this.lockObj);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00003590 File Offset: 0x00001790
		public void EnterWriteLock()
		{
			Monitor.Enter(this.lockObj);
			if (this.recurseCount != 0)
			{
				Monitor.Exit(this.lockObj);
				throw new LockException("Recursive locks aren't supported");
			}
			this.recurseCount--;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000035C9 File Offset: 0x000017C9
		public void ExitWriteLock()
		{
			if (this.recurseCount >= 0)
			{
				throw new LockException("Too many exit lock method calls");
			}
			this.recurseCount++;
			Monitor.Exit(this.lockObj);
		}

		// Token: 0x04000032 RID: 50
		private readonly object lockObj;

		// Token: 0x04000033 RID: 51
		private int recurseCount;
	}
}
