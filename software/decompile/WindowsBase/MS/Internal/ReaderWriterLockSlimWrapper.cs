using System;
using System.Reflection;
using System.Threading;
using System.Windows.Threading;

namespace MS.Internal
{
	// Token: 0x02000035 RID: 53
	internal class ReaderWriterLockSlimWrapper : IDisposable
	{
		// Token: 0x0600030B RID: 779 RVA: 0x0002EDD8 File Offset: 0x0002D3D8
		internal ReaderWriterLockSlimWrapper(LockRecursionPolicy recursionPolicy = LockRecursionPolicy.NoRecursion, bool disableDispatcherProcessingWhenNoRecursion = true)
		{
			this._lockRecursionPolicy = recursionPolicy;
			this._disableDispatcherProcessingWhenNoRecursion = disableDispatcherProcessingWhenNoRecursion;
			this._rwLock = new ReaderWriterLockSlim(this._lockRecursionPolicy);
			this._disposed = false;
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0002EE0C File Offset: 0x0002D40C
		internal bool WithReadLock(Action criticalAction)
		{
			object obj = null;
			return this.ExecuteWithinLockInternal(new Action(this._rwLock.EnterReadLock), new Action(this._rwLock.ExitReadLock), ref obj, criticalAction, null);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0002EE48 File Offset: 0x0002D448
		internal bool WithReadLock<T>(Action<T> criticalAction, T arg)
		{
			object obj = null;
			return this.ExecuteWithinLockInternal(new Action(this._rwLock.EnterReadLock), new Action(this._rwLock.ExitReadLock), ref obj, criticalAction, new object[]
			{
				arg
			});
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0002EE94 File Offset: 0x0002D494
		internal bool WithReadLock<T, TResult>(Func<T, TResult> criticalAction, T arg, out TResult result)
		{
			object obj = null;
			bool flag = false;
			try
			{
				flag = this.ExecuteWithinLockInternal(new Action(this._rwLock.EnterReadLock), new Action(this._rwLock.ExitReadLock), ref obj, criticalAction, new object[]
				{
					arg
				});
			}
			finally
			{
				result = (flag ? ((TResult)((object)obj)) : default(TResult));
			}
			return flag;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0002EF10 File Offset: 0x0002D510
		internal bool WithReadLock<T1, T2, TResult>(Func<T1, T2, TResult> criticalAction, T1 arg1, T2 arg2, out TResult result)
		{
			object obj = null;
			bool flag = false;
			try
			{
				flag = this.ExecuteWithinLockInternal(new Action(this._rwLock.EnterReadLock), new Action(this._rwLock.ExitReadLock), ref obj, criticalAction, new object[]
				{
					arg1,
					arg2
				});
			}
			finally
			{
				result = (flag ? ((TResult)((object)obj)) : default(TResult));
			}
			return flag;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0002EF94 File Offset: 0x0002D594
		internal bool WithWriteLock(Action criticalAction)
		{
			object obj = null;
			return this.ExecuteWithinLockInternal(new Action(this._rwLock.EnterWriteLock), new Action(this._rwLock.ExitWriteLock), ref obj, criticalAction, null);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0002EFD0 File Offset: 0x0002D5D0
		internal bool WithWriteLock<T>(Action<T> criticalAction, T arg)
		{
			object obj = null;
			return this.ExecuteWithinLockInternal(new Action(this._rwLock.EnterWriteLock), new Action(this._rwLock.ExitWriteLock), ref obj, criticalAction, new object[]
			{
				arg
			});
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0002F01C File Offset: 0x0002D61C
		internal bool WithWriteLock<T, TResult>(Func<T, TResult> criticalAction, T arg, out TResult result)
		{
			bool flag = false;
			object obj = null;
			try
			{
				flag = this.ExecuteWithinLockInternal(new Action(this._rwLock.EnterWriteLock), new Action(this._rwLock.ExitWriteLock), ref obj, criticalAction, new object[]
				{
					arg
				});
			}
			finally
			{
				result = (flag ? ((TResult)((object)obj)) : default(TResult));
			}
			return flag;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0002F098 File Offset: 0x0002D698
		internal bool WithWriteLock<T1, T2, TResult>(Func<T1, T2, TResult> criticalAction, T1 arg1, T2 arg2, out TResult result)
		{
			bool flag = false;
			object obj = null;
			try
			{
				flag = this.ExecuteWithinLockInternal(new Action(this._rwLock.EnterWriteLock), new Action(this._rwLock.ExitWriteLock), ref obj, criticalAction, new object[]
				{
					arg1,
					arg2
				});
			}
			finally
			{
				result = (flag ? ((TResult)((object)obj)) : default(TResult));
			}
			return flag;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0002F11C File Offset: 0x0002D71C
		private bool ExecuteWithinLockInternal(Action lockAcquire, Action lockRelease, ref object result, Delegate criticalAction, params object[] args)
		{
			if (criticalAction == null)
			{
				throw new ArgumentNullException("criticalAction");
			}
			bool flag = false;
			DispatcherProcessingDisabled? dispatcherProcessingDisabled = null;
			if (this._lockRecursionPolicy == LockRecursionPolicy.NoRecursion && this._disableDispatcherProcessingWhenNoRecursion)
			{
				Dispatcher dispatcher = Dispatcher.FromThread(Thread.CurrentThread);
				dispatcherProcessingDisabled = ((dispatcher != null) ? new DispatcherProcessingDisabled?(dispatcher.DisableProcessing()) : null);
			}
			try
			{
				lockAcquire();
				flag = true;
			}
			catch (Exception ex) when (ex is ObjectDisposedException || ex is LockRecursionException)
			{
			}
			finally
			{
				try
				{
					if (flag)
					{
						result = criticalAction.DynamicInvoke(args);
					}
				}
				catch (TargetInvocationException ex2) when (ex2.InnerException != null)
				{
					throw ex2.InnerException;
				}
				finally
				{
					try
					{
						if (flag)
						{
							lockRelease();
						}
					}
					finally
					{
						if (dispatcherProcessingDisabled != null)
						{
							dispatcherProcessingDisabled.Value.Dispose();
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0002F250 File Offset: 0x0002D850
		~ReaderWriterLockSlimWrapper()
		{
			this.Dispose(false);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0002F280 File Offset: 0x0002D880
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0002F28C File Offset: 0x0002D88C
		protected virtual void Dispose(bool disposing)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ReaderWriterLockSlimWrapper");
			}
			try
			{
				this._rwLock.Dispose();
				this._disposed = true;
				this._rwLock = null;
			}
			catch (SynchronizationLockException obj) when (disposing)
			{
			}
			finally
			{
				if (!this._disposed && disposing)
				{
					GC.ReRegisterForFinalize(this);
				}
			}
		}

		// Token: 0x04000840 RID: 2112
		private ReaderWriterLockSlim _rwLock;

		// Token: 0x04000841 RID: 2113
		private readonly LockRecursionPolicy _lockRecursionPolicy;

		// Token: 0x04000842 RID: 2114
		private readonly bool _disableDispatcherProcessingWhenNoRecursion;

		// Token: 0x04000843 RID: 2115
		private bool _disposed;
	}
}
