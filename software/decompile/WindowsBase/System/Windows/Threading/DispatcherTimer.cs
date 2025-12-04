using System;
using MS.Internal.WindowsBase;

namespace System.Windows.Threading
{
	// Token: 0x02000193 RID: 403
	public class DispatcherTimer
	{
		// Token: 0x06000FB6 RID: 4022 RVA: 0x00057C85 File Offset: 0x00056285
		public DispatcherTimer() : this(DispatcherPriority.Background)
		{
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x00057C8E File Offset: 0x0005628E
		public DispatcherTimer(DispatcherPriority priority)
		{
			this._instanceLock = new object();
			base..ctor();
			this.Initialize(Dispatcher.CurrentDispatcher, priority, TimeSpan.FromMilliseconds(0.0));
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x00057CBB File Offset: 0x000562BB
		public DispatcherTimer(DispatcherPriority priority, Dispatcher dispatcher)
		{
			this._instanceLock = new object();
			base..ctor();
			if (dispatcher == null)
			{
				throw new ArgumentNullException("dispatcher");
			}
			this.Initialize(dispatcher, priority, TimeSpan.FromMilliseconds(0.0));
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x00057CF4 File Offset: 0x000562F4
		public DispatcherTimer(TimeSpan interval, DispatcherPriority priority, EventHandler callback, Dispatcher dispatcher)
		{
			this._instanceLock = new object();
			base..ctor();
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (dispatcher == null)
			{
				throw new ArgumentNullException("dispatcher");
			}
			if (interval.TotalMilliseconds < 0.0)
			{
				throw new ArgumentOutOfRangeException("interval", SR.Get("TimeSpanPeriodOutOfRange_TooSmall"));
			}
			if (interval.TotalMilliseconds > 2147483647.0)
			{
				throw new ArgumentOutOfRangeException("interval", SR.Get("TimeSpanPeriodOutOfRange_TooLarge"));
			}
			this.Initialize(dispatcher, priority, interval);
			this.Tick += callback;
			this.Start();
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x00057D94 File Offset: 0x00056394
		public Dispatcher Dispatcher
		{
			get
			{
				return this._dispatcher;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x00057D9C File Offset: 0x0005639C
		// (set) Token: 0x06000FBC RID: 4028 RVA: 0x00057DA4 File Offset: 0x000563A4
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					if (!value && this._isEnabled)
					{
						this.Stop();
					}
					else if (value && !this._isEnabled)
					{
						this.Start();
					}
				}
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00057E04 File Offset: 0x00056404
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x00057E0C File Offset: 0x0005640C
		public TimeSpan Interval
		{
			get
			{
				return this._interval;
			}
			set
			{
				bool flag = false;
				if (value.TotalMilliseconds < 0.0)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("TimeSpanPeriodOutOfRange_TooSmall"));
				}
				if (value.TotalMilliseconds > 2147483647.0)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("TimeSpanPeriodOutOfRange_TooLarge"));
				}
				object instanceLock = this._instanceLock;
				lock (instanceLock)
				{
					this._interval = value;
					if (this._isEnabled)
					{
						this._dueTimeInTicks = Environment.TickCount + (int)this._interval.TotalMilliseconds;
						flag = true;
					}
				}
				if (flag)
				{
					this._dispatcher.UpdateWin32Timer();
				}
			}
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00057ED0 File Offset: 0x000564D0
		public void Start()
		{
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				if (!this._isEnabled)
				{
					this._isEnabled = true;
					this.Restart();
				}
			}
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x00057F20 File Offset: 0x00056520
		public void Stop()
		{
			bool flag = false;
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				if (this._isEnabled)
				{
					this._isEnabled = false;
					flag = true;
					if (this._operation != null)
					{
						this._operation.Abort();
						this._operation = null;
					}
				}
			}
			if (flag)
			{
				this._dispatcher.RemoveTimer(this);
			}
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06000FC1 RID: 4033 RVA: 0x00057F98 File Offset: 0x00056598
		// (remove) Token: 0x06000FC2 RID: 4034 RVA: 0x00057FD0 File Offset: 0x000565D0
		public event EventHandler Tick;

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x00058005 File Offset: 0x00056605
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0005800D File Offset: 0x0005660D
		public object Tag
		{
			get
			{
				return this._tag;
			}
			set
			{
				this._tag = value;
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x00058016 File Offset: 0x00056616
		private void Initialize(Dispatcher dispatcher, DispatcherPriority priority, TimeSpan interval)
		{
			Dispatcher.ValidatePriority(priority, "priority");
			if (priority == DispatcherPriority.Inactive)
			{
				throw new ArgumentException(SR.Get("InvalidPriority"), "priority");
			}
			this._dispatcher = dispatcher;
			this._priority = priority;
			this._interval = interval;
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x00058050 File Offset: 0x00056650
		private void Restart()
		{
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				if (this._operation == null)
				{
					this._operation = this._dispatcher.BeginInvoke(DispatcherPriority.Inactive, new DispatcherOperationCallback(this.FireTick), null);
					this._dueTimeInTicks = Environment.TickCount + (int)this._interval.TotalMilliseconds;
					if (this._interval.TotalMilliseconds == 0.0 && this._dispatcher.CheckAccess())
					{
						this.Promote();
					}
					else
					{
						this._dispatcher.AddTimer(this);
					}
				}
			}
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x00058104 File Offset: 0x00056704
		internal void Promote()
		{
			object instanceLock = this._instanceLock;
			lock (instanceLock)
			{
				if (this._operation != null)
				{
					this._operation.Priority = this._priority;
				}
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x00058158 File Offset: 0x00056758
		private object FireTick(object unused)
		{
			this._operation = null;
			if (this.Tick != null)
			{
				this.Tick(this, EventArgs.Empty);
			}
			if (this._isEnabled)
			{
				this.Restart();
			}
			return null;
		}

		// Token: 0x040012B0 RID: 4784
		private object _instanceLock;

		// Token: 0x040012B1 RID: 4785
		private Dispatcher _dispatcher;

		// Token: 0x040012B2 RID: 4786
		private DispatcherPriority _priority;

		// Token: 0x040012B3 RID: 4787
		private TimeSpan _interval;

		// Token: 0x040012B4 RID: 4788
		private object _tag;

		// Token: 0x040012B5 RID: 4789
		private DispatcherOperation _operation;

		// Token: 0x040012B6 RID: 4790
		private bool _isEnabled;

		// Token: 0x040012B7 RID: 4791
		internal int _dueTimeInTicks;
	}
}
