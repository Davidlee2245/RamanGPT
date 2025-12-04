using System;
using System.Diagnostics;
using dnlib.Threading;

namespace dnlib.Utils
{
	// Token: 0x02000019 RID: 25
	[DebuggerDisplay("{value}")]
	internal struct UserValue<TValue>
	{
		// Token: 0x1700001B RID: 27
		// (set) Token: 0x06000085 RID: 133 RVA: 0x0000336C File Offset: 0x0000156C
		public Lock Lock
		{
			set
			{
				this.theLock = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00003375 File Offset: 0x00001575
		public Func<TValue> ReadOriginalValue
		{
			set
			{
				this.readOriginalValue = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00003380 File Offset: 0x00001580
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000033F4 File Offset: 0x000015F4
		public TValue Value
		{
			get
			{
				Lock @lock = this.theLock;
				if (@lock != null)
				{
					@lock.EnterWriteLock();
				}
				TValue result;
				try
				{
					if (!this.isValueInitialized)
					{
						this.value = this.readOriginalValue();
						this.readOriginalValue = null;
						this.isValueInitialized = true;
					}
					result = this.value;
				}
				finally
				{
					Lock lock2 = this.theLock;
					if (lock2 != null)
					{
						lock2.ExitWriteLock();
					}
				}
				return result;
			}
			set
			{
				Lock @lock = this.theLock;
				if (@lock != null)
				{
					@lock.EnterWriteLock();
				}
				try
				{
					this.value = value;
					this.readOriginalValue = null;
					this.isUserValue = true;
					this.isValueInitialized = true;
				}
				finally
				{
					Lock lock2 = this.theLock;
					if (lock2 != null)
					{
						lock2.ExitWriteLock();
					}
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00003454 File Offset: 0x00001654
		public bool IsValueInitialized
		{
			get
			{
				Lock @lock = this.theLock;
				if (@lock != null)
				{
					@lock.EnterReadLock();
				}
				bool result;
				try
				{
					result = this.isValueInitialized;
				}
				finally
				{
					Lock lock2 = this.theLock;
					if (lock2 != null)
					{
						lock2.ExitReadLock();
					}
				}
				return result;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000034A0 File Offset: 0x000016A0
		public bool IsUserValue
		{
			get
			{
				Lock @lock = this.theLock;
				if (@lock != null)
				{
					@lock.EnterReadLock();
				}
				bool result;
				try
				{
					result = this.isUserValue;
				}
				finally
				{
					Lock lock2 = this.theLock;
					if (lock2 != null)
					{
						lock2.ExitReadLock();
					}
				}
				return result;
			}
		}

		// Token: 0x0400002D RID: 45
		private Lock theLock;

		// Token: 0x0400002E RID: 46
		private Func<TValue> readOriginalValue;

		// Token: 0x0400002F RID: 47
		private TValue value;

		// Token: 0x04000030 RID: 48
		private bool isUserValue;

		// Token: 0x04000031 RID: 49
		private bool isValueInitialized;
	}
}
