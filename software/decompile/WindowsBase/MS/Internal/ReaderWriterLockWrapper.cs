using System;
using System.Runtime.ConstrainedExecution;
using System.Threading;
using MS.Internal.WindowsBase;
using MS.Win32;

namespace MS.Internal
{
	// Token: 0x02000036 RID: 54
	[FriendAccessAllowed]
	internal class ReaderWriterLockWrapper
	{
		// Token: 0x06000318 RID: 792 RVA: 0x0002F310 File Offset: 0x0002D910
		internal ReaderWriterLockWrapper()
		{
			this._rwLock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
			this._defaultSynchronizationContext = new ReaderWriterLockWrapper.NonPumpingSynchronizationContext();
			this.Initialize(!BaseAppContextSwitches.EnableWeakEventMemoryImprovements);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0002F340 File Offset: 0x0002D940
		private void Initialize(bool useLegacyMemoryBehavior)
		{
			if (useLegacyMemoryBehavior)
			{
				this._awr = new ReaderWriterLockWrapper.AutoWriterRelease(this);
				this._arr = new ReaderWriterLockWrapper.AutoReaderRelease(this);
				return;
			}
			this._awrc = new ReaderWriterLockWrapper.AutoWriterReleaseClass(this);
			this._arrc = new ReaderWriterLockWrapper.AutoReaderReleaseClass(this);
			this._enterReadAction = new Action(this._rwLock.EnterReadLock);
			this._exitReadAction = new Action(this._rwLock.ExitReadLock);
			this._enterWriteAction = new Action(this._rwLock.EnterWriteLock);
			this._exitWriteAction = new Action(this._rwLock.ExitWriteLock);
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0002F3DD File Offset: 0x0002D9DD
		internal IDisposable WriteLock
		{
			get
			{
				if (!BaseAppContextSwitches.EnableWeakEventMemoryImprovements)
				{
					this.CallWithNonPumpingWait(delegate
					{
						this._rwLock.EnterWriteLock();
					});
					return this._awr;
				}
				this.CallWithNonPumpingWait(this._enterWriteAction);
				return this._awrc;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0002F416 File Offset: 0x0002DA16
		internal IDisposable ReadLock
		{
			get
			{
				if (!BaseAppContextSwitches.EnableWeakEventMemoryImprovements)
				{
					this.CallWithNonPumpingWait(delegate
					{
						this._rwLock.EnterReadLock();
					});
					return this._arr;
				}
				this.CallWithNonPumpingWait(this._enterReadAction);
				return this._arrc;
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0002F44F File Offset: 0x0002DA4F
		private void ReleaseWriterLock()
		{
			this.CallWithNonPumpingWait(delegate
			{
				this._rwLock.ExitWriteLock();
			});
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0002F463 File Offset: 0x0002DA63
		private void ReleaseReaderLock()
		{
			this.CallWithNonPumpingWait(delegate
			{
				this._rwLock.ExitReadLock();
			});
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0002F477 File Offset: 0x0002DA77
		private void ReleaseWriterLock2()
		{
			this.CallWithNonPumpingWait(this._exitWriteAction);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0002F485 File Offset: 0x0002DA85
		private void ReleaseReaderLock2()
		{
			this.CallWithNonPumpingWait(this._exitReadAction);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0002F494 File Offset: 0x0002DA94
		private void CallWithNonPumpingWait(Action callback)
		{
			SynchronizationContext synchronizationContext = SynchronizationContext.Current;
			ReaderWriterLockWrapper.NonPumpingSynchronizationContext nonPumpingSynchronizationContext = Interlocked.Exchange<ReaderWriterLockWrapper.NonPumpingSynchronizationContext>(ref this._defaultSynchronizationContext, null);
			bool flag = nonPumpingSynchronizationContext != null;
			if (!flag)
			{
				nonPumpingSynchronizationContext = new ReaderWriterLockWrapper.NonPumpingSynchronizationContext();
			}
			try
			{
				nonPumpingSynchronizationContext.Parent = synchronizationContext;
				SynchronizationContext.SetSynchronizationContext(nonPumpingSynchronizationContext);
				callback();
			}
			finally
			{
				SynchronizationContext.SetSynchronizationContext(synchronizationContext);
				if (flag)
				{
					Interlocked.Exchange<ReaderWriterLockWrapper.NonPumpingSynchronizationContext>(ref this._defaultSynchronizationContext, nonPumpingSynchronizationContext);
				}
			}
		}

		// Token: 0x04000844 RID: 2116
		private ReaderWriterLockSlim _rwLock;

		// Token: 0x04000845 RID: 2117
		private ReaderWriterLockWrapper.AutoReaderRelease _arr;

		// Token: 0x04000846 RID: 2118
		private ReaderWriterLockWrapper.AutoWriterRelease _awr;

		// Token: 0x04000847 RID: 2119
		private ReaderWriterLockWrapper.AutoReaderReleaseClass _arrc;

		// Token: 0x04000848 RID: 2120
		private ReaderWriterLockWrapper.AutoWriterReleaseClass _awrc;

		// Token: 0x04000849 RID: 2121
		private Action _enterReadAction;

		// Token: 0x0400084A RID: 2122
		private Action _exitReadAction;

		// Token: 0x0400084B RID: 2123
		private Action _enterWriteAction;

		// Token: 0x0400084C RID: 2124
		private Action _exitWriteAction;

		// Token: 0x0400084D RID: 2125
		private ReaderWriterLockWrapper.NonPumpingSynchronizationContext _defaultSynchronizationContext;

		// Token: 0x020002C8 RID: 712
		private struct AutoWriterRelease : IDisposable
		{
			// Token: 0x0600151C RID: 5404 RVA: 0x0005FBDF File Offset: 0x0005E1DF
			public AutoWriterRelease(ReaderWriterLockWrapper wrapper)
			{
				this._wrapper = wrapper;
			}

			// Token: 0x0600151D RID: 5405 RVA: 0x0005FBE8 File Offset: 0x0005E1E8
			public void Dispose()
			{
				this._wrapper.ReleaseWriterLock();
			}

			// Token: 0x04001951 RID: 6481
			private ReaderWriterLockWrapper _wrapper;
		}

		// Token: 0x020002C9 RID: 713
		private struct AutoReaderRelease : IDisposable
		{
			// Token: 0x0600151E RID: 5406 RVA: 0x0005FBF5 File Offset: 0x0005E1F5
			public AutoReaderRelease(ReaderWriterLockWrapper wrapper)
			{
				this._wrapper = wrapper;
			}

			// Token: 0x0600151F RID: 5407 RVA: 0x0005FBFE File Offset: 0x0005E1FE
			public void Dispose()
			{
				this._wrapper.ReleaseReaderLock();
			}

			// Token: 0x04001952 RID: 6482
			private ReaderWriterLockWrapper _wrapper;
		}

		// Token: 0x020002CA RID: 714
		private class AutoWriterReleaseClass : IDisposable
		{
			// Token: 0x06001520 RID: 5408 RVA: 0x0005FC0B File Offset: 0x0005E20B
			public AutoWriterReleaseClass(ReaderWriterLockWrapper wrapper)
			{
				this._wrapper = wrapper;
			}

			// Token: 0x06001521 RID: 5409 RVA: 0x0005FC1A File Offset: 0x0005E21A
			public void Dispose()
			{
				this._wrapper.ReleaseWriterLock2();
			}

			// Token: 0x04001953 RID: 6483
			private ReaderWriterLockWrapper _wrapper;
		}

		// Token: 0x020002CB RID: 715
		private class AutoReaderReleaseClass : IDisposable
		{
			// Token: 0x06001522 RID: 5410 RVA: 0x0005FC27 File Offset: 0x0005E227
			public AutoReaderReleaseClass(ReaderWriterLockWrapper wrapper)
			{
				this._wrapper = wrapper;
			}

			// Token: 0x06001523 RID: 5411 RVA: 0x0005FC36 File Offset: 0x0005E236
			public void Dispose()
			{
				this._wrapper.ReleaseReaderLock2();
			}

			// Token: 0x04001954 RID: 6484
			private ReaderWriterLockWrapper _wrapper;
		}

		// Token: 0x020002CC RID: 716
		private class NonPumpingSynchronizationContext : SynchronizationContext
		{
			// Token: 0x06001524 RID: 5412 RVA: 0x0005FC43 File Offset: 0x0005E243
			public NonPumpingSynchronizationContext()
			{
				base.SetWaitNotificationRequired();
			}

			// Token: 0x17000375 RID: 885
			// (get) Token: 0x06001525 RID: 5413 RVA: 0x0005FC51 File Offset: 0x0005E251
			// (set) Token: 0x06001526 RID: 5414 RVA: 0x0005FC59 File Offset: 0x0005E259
			public SynchronizationContext Parent { get; set; }

			// Token: 0x06001527 RID: 5415 RVA: 0x0005FC62 File Offset: 0x0005E262
			[PrePrepareMethod]
			public override int Wait(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout)
			{
				return UnsafeNativeMethods.WaitForMultipleObjectsEx(waitHandles.Length, waitHandles, waitAll, millisecondsTimeout, false);
			}

			// Token: 0x06001528 RID: 5416 RVA: 0x0005FC70 File Offset: 0x0005E270
			public override void Send(SendOrPostCallback d, object state)
			{
				this.Parent.Send(d, state);
			}

			// Token: 0x06001529 RID: 5417 RVA: 0x0005FC7F File Offset: 0x0005E27F
			public override void Post(SendOrPostCallback d, object state)
			{
				this.Parent.Post(d, state);
			}

			// Token: 0x0600152A RID: 5418 RVA: 0x0004A70E File Offset: 0x00048D0E
			public override SynchronizationContext CreateCopy()
			{
				return this;
			}
		}
	}
}
