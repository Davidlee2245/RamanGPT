using System;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000679 RID: 1657
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	[RuntimeNameProperty("Name")]
	public abstract class Timeline : Animatable
	{
		// Token: 0x060041FD RID: 16893 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		protected Timeline()
		{
		}

		// Token: 0x060041FE RID: 16894 RVA: 0x001677DB File Offset: 0x00165DDB
		protected Timeline(TimeSpan? beginTime) : this()
		{
			this.BeginTime = beginTime;
		}

		// Token: 0x060041FF RID: 16895 RVA: 0x001677EA File Offset: 0x00165DEA
		protected Timeline(TimeSpan? beginTime, Duration duration) : this()
		{
			this.BeginTime = beginTime;
			this.Duration = duration;
		}

		// Token: 0x06004200 RID: 16896 RVA: 0x00167800 File Offset: 0x00165E00
		protected Timeline(TimeSpan? beginTime, Duration duration, RepeatBehavior repeatBehavior) : this()
		{
			this.BeginTime = beginTime;
			this.Duration = duration;
			this.RepeatBehavior = repeatBehavior;
		}

		// Token: 0x06004201 RID: 16897 RVA: 0x0016781D File Offset: 0x00165E1D
		protected override bool FreezeCore(bool isChecking)
		{
			this.ValidateTimeline();
			return base.FreezeCore(isChecking);
		}

		// Token: 0x06004202 RID: 16898 RVA: 0x0016782C File Offset: 0x00165E2C
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			Timeline sourceTimeline = (Timeline)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceTimeline);
		}

		// Token: 0x06004203 RID: 16899 RVA: 0x00167850 File Offset: 0x00165E50
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			Timeline sourceTimeline = (Timeline)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CopyCommon(sourceTimeline);
		}

		// Token: 0x06004204 RID: 16900 RVA: 0x00167872 File Offset: 0x00165E72
		private static void Timeline_PropertyChangedFunction(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((Timeline)d).PropertyChanged(e.Property);
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06004205 RID: 16901 RVA: 0x00167886 File Offset: 0x00165E86
		// (set) Token: 0x06004206 RID: 16902 RVA: 0x00167898 File Offset: 0x00165E98
		public double AccelerationRatio
		{
			get
			{
				return (double)base.GetValue(Timeline.AccelerationRatioProperty);
			}
			set
			{
				base.SetValue(Timeline.AccelerationRatioProperty, value);
			}
		}

		// Token: 0x06004207 RID: 16903 RVA: 0x001678AC File Offset: 0x00165EAC
		private static bool ValidateAccelerationDecelerationRatio(object value)
		{
			double num = (double)value;
			if (num < 0.0 || num > 1.0 || double.IsNaN(num))
			{
				throw new ArgumentException(SR.Get("Timing_InvalidArgAccelAndDecel"), "value");
			}
			return true;
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06004208 RID: 16904 RVA: 0x001678F6 File Offset: 0x00165EF6
		// (set) Token: 0x06004209 RID: 16905 RVA: 0x00167908 File Offset: 0x00165F08
		[DefaultValue(false)]
		public bool AutoReverse
		{
			get
			{
				return (bool)base.GetValue(Timeline.AutoReverseProperty);
			}
			set
			{
				base.SetValue(Timeline.AutoReverseProperty, value);
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x0600420A RID: 16906 RVA: 0x00167916 File Offset: 0x00165F16
		// (set) Token: 0x0600420B RID: 16907 RVA: 0x00167928 File Offset: 0x00165F28
		public TimeSpan? BeginTime
		{
			get
			{
				return (TimeSpan?)base.GetValue(Timeline.BeginTimeProperty);
			}
			set
			{
				base.SetValue(Timeline.BeginTimeProperty, value);
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x0600420C RID: 16908 RVA: 0x0016793B File Offset: 0x00165F3B
		// (set) Token: 0x0600420D RID: 16909 RVA: 0x0016794D File Offset: 0x00165F4D
		public double DecelerationRatio
		{
			get
			{
				return (double)base.GetValue(Timeline.DecelerationRatioProperty);
			}
			set
			{
				base.SetValue(Timeline.DecelerationRatioProperty, value);
			}
		}

		// Token: 0x0600420E RID: 16910 RVA: 0x00167960 File Offset: 0x00165F60
		private static bool ValidateDesiredFrameRate(object value)
		{
			int? num = (int?)value;
			return num == null || num.Value > 0;
		}

		// Token: 0x0600420F RID: 16911 RVA: 0x00167989 File Offset: 0x00165F89
		public static int? GetDesiredFrameRate(Timeline timeline)
		{
			if (timeline == null)
			{
				throw new ArgumentNullException("timeline");
			}
			return (int?)timeline.GetValue(Timeline.DesiredFrameRateProperty);
		}

		// Token: 0x06004210 RID: 16912 RVA: 0x001679A9 File Offset: 0x00165FA9
		public static void SetDesiredFrameRate(Timeline timeline, int? desiredFrameRate)
		{
			if (timeline == null)
			{
				throw new ArgumentNullException("timeline");
			}
			timeline.SetValue(Timeline.DesiredFrameRateProperty, desiredFrameRate);
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06004211 RID: 16913 RVA: 0x001679CA File Offset: 0x00165FCA
		// (set) Token: 0x06004212 RID: 16914 RVA: 0x001679DC File Offset: 0x00165FDC
		public Duration Duration
		{
			get
			{
				return (Duration)base.GetValue(Timeline.DurationProperty);
			}
			set
			{
				base.SetValue(Timeline.DurationProperty, value);
			}
		}

		// Token: 0x06004213 RID: 16915 RVA: 0x001679EF File Offset: 0x00165FEF
		private static bool ValidateFillBehavior(object value)
		{
			return TimeEnumHelper.IsValidFillBehavior((FillBehavior)value);
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06004214 RID: 16916 RVA: 0x001679FC File Offset: 0x00165FFC
		// (set) Token: 0x06004215 RID: 16917 RVA: 0x00167A0E File Offset: 0x0016600E
		public FillBehavior FillBehavior
		{
			get
			{
				return (FillBehavior)base.GetValue(Timeline.FillBehaviorProperty);
			}
			set
			{
				base.SetValue(Timeline.FillBehaviorProperty, value);
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06004216 RID: 16918 RVA: 0x00167A21 File Offset: 0x00166021
		// (set) Token: 0x06004217 RID: 16919 RVA: 0x00167A33 File Offset: 0x00166033
		[DefaultValue(null)]
		[MergableProperty(false)]
		public string Name
		{
			get
			{
				return (string)base.GetValue(Timeline.NameProperty);
			}
			set
			{
				base.SetValue(Timeline.NameProperty, value);
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06004218 RID: 16920 RVA: 0x00167A41 File Offset: 0x00166041
		// (set) Token: 0x06004219 RID: 16921 RVA: 0x00167A53 File Offset: 0x00166053
		public RepeatBehavior RepeatBehavior
		{
			get
			{
				return (RepeatBehavior)base.GetValue(Timeline.RepeatBehaviorProperty);
			}
			set
			{
				base.SetValue(Timeline.RepeatBehaviorProperty, value);
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x0600421A RID: 16922 RVA: 0x00167A66 File Offset: 0x00166066
		// (set) Token: 0x0600421B RID: 16923 RVA: 0x00167A78 File Offset: 0x00166078
		[DefaultValue(1.0)]
		public double SpeedRatio
		{
			get
			{
				return (double)base.GetValue(Timeline.SpeedRatioProperty);
			}
			set
			{
				base.SetValue(Timeline.SpeedRatioProperty, value);
			}
		}

		// Token: 0x0600421C RID: 16924 RVA: 0x00167A8C File Offset: 0x0016608C
		private static bool ValidateSpeedRatio(object value)
		{
			double num = (double)value;
			if (num <= 0.0 || num > 1.7976931348623157E+308 || double.IsNaN(num))
			{
				throw new ArgumentException(SR.Get("Timing_InvalidArgFinitePositive"), "value");
			}
			return true;
		}

		// Token: 0x0600421D RID: 16925 RVA: 0x00167AD6 File Offset: 0x001660D6
		protected internal virtual Clock AllocateClock()
		{
			return new Clock(this);
		}

		// Token: 0x0600421E RID: 16926 RVA: 0x00167ADE File Offset: 0x001660DE
		public Clock CreateClock()
		{
			return this.CreateClock(true);
		}

		// Token: 0x0600421F RID: 16927 RVA: 0x00167AE7 File Offset: 0x001660E7
		public Clock CreateClock(bool hasControllableRoot)
		{
			return Clock.BuildClockTreeFromTimeline(this, hasControllableRoot);
		}

		// Token: 0x06004220 RID: 16928 RVA: 0x00167AF0 File Offset: 0x001660F0
		protected internal Duration GetNaturalDuration(Clock clock)
		{
			return this.GetNaturalDurationCore(clock);
		}

		// Token: 0x06004221 RID: 16929 RVA: 0x0016491F File Offset: 0x00162F1F
		protected virtual Duration GetNaturalDurationCore(Clock clock)
		{
			return Duration.Automatic;
		}

		// Token: 0x06004222 RID: 16930 RVA: 0x00167AF9 File Offset: 0x001660F9
		private void ValidateTimeline()
		{
			if (this.AccelerationRatio + this.DecelerationRatio > 1.0)
			{
				throw new InvalidOperationException(SR.Get("Timing_AccelAndDecelGreaterThanOne"));
			}
		}

		// Token: 0x140001AD RID: 429
		// (add) Token: 0x06004223 RID: 16931 RVA: 0x00167B23 File Offset: 0x00166123
		// (remove) Token: 0x06004224 RID: 16932 RVA: 0x00167B31 File Offset: 0x00166131
		public event EventHandler CurrentStateInvalidated
		{
			add
			{
				this.AddEventHandler(Timeline.CurrentStateInvalidatedKey, value);
			}
			remove
			{
				this.RemoveEventHandler(Timeline.CurrentStateInvalidatedKey, value);
			}
		}

		// Token: 0x140001AE RID: 430
		// (add) Token: 0x06004225 RID: 16933 RVA: 0x00167B3F File Offset: 0x0016613F
		// (remove) Token: 0x06004226 RID: 16934 RVA: 0x00167B4D File Offset: 0x0016614D
		public event EventHandler CurrentTimeInvalidated
		{
			add
			{
				this.AddEventHandler(Timeline.CurrentTimeInvalidatedKey, value);
			}
			remove
			{
				this.RemoveEventHandler(Timeline.CurrentTimeInvalidatedKey, value);
			}
		}

		// Token: 0x140001AF RID: 431
		// (add) Token: 0x06004227 RID: 16935 RVA: 0x00167B5B File Offset: 0x0016615B
		// (remove) Token: 0x06004228 RID: 16936 RVA: 0x00167B69 File Offset: 0x00166169
		public event EventHandler CurrentGlobalSpeedInvalidated
		{
			add
			{
				this.AddEventHandler(Timeline.CurrentGlobalSpeedInvalidatedKey, value);
			}
			remove
			{
				this.RemoveEventHandler(Timeline.CurrentGlobalSpeedInvalidatedKey, value);
			}
		}

		// Token: 0x140001B0 RID: 432
		// (add) Token: 0x06004229 RID: 16937 RVA: 0x00167B77 File Offset: 0x00166177
		// (remove) Token: 0x0600422A RID: 16938 RVA: 0x00167B85 File Offset: 0x00166185
		public event EventHandler Completed
		{
			add
			{
				this.AddEventHandler(Timeline.CompletedKey, value);
			}
			remove
			{
				this.RemoveEventHandler(Timeline.CompletedKey, value);
			}
		}

		// Token: 0x140001B1 RID: 433
		// (add) Token: 0x0600422B RID: 16939 RVA: 0x00167B93 File Offset: 0x00166193
		// (remove) Token: 0x0600422C RID: 16940 RVA: 0x00167BA1 File Offset: 0x001661A1
		public event EventHandler RemoveRequested
		{
			add
			{
				this.AddEventHandler(Timeline.RemoveRequestedKey, value);
			}
			remove
			{
				this.RemoveEventHandler(Timeline.RemoveRequestedKey, value);
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x0600422D RID: 16941 RVA: 0x00167BAF File Offset: 0x001661AF
		internal EventHandlersStore InternalEventHandlersStore
		{
			get
			{
				return Timeline.EventHandlersStoreField.GetValue(this);
			}
		}

		// Token: 0x0600422E RID: 16942 RVA: 0x00167BBC File Offset: 0x001661BC
		internal void InternalOnFreezablePropertyChanged(Timeline originalTimeline, Timeline newTimeline)
		{
			base.OnFreezablePropertyChanged(originalTimeline, newTimeline);
		}

		// Token: 0x0600422F RID: 16943 RVA: 0x00167BC6 File Offset: 0x001661C6
		internal bool InternalFreeze(bool isChecking)
		{
			return Freezable.Freeze(this, isChecking);
		}

		// Token: 0x06004230 RID: 16944 RVA: 0x00167BCF File Offset: 0x001661CF
		internal void InternalReadPreamble()
		{
			base.ReadPreamble();
		}

		// Token: 0x06004231 RID: 16945 RVA: 0x00167BD7 File Offset: 0x001661D7
		internal void InternalWritePostscript()
		{
			base.WritePostscript();
		}

		// Token: 0x06004232 RID: 16946 RVA: 0x00167BE0 File Offset: 0x001661E0
		private void AddEventHandler(EventPrivateKey key, Delegate handler)
		{
			base.WritePreamble();
			EventHandlersStore eventHandlersStore = Timeline.EventHandlersStoreField.GetValue(this);
			if (eventHandlersStore == null)
			{
				eventHandlersStore = new EventHandlersStore();
				Timeline.EventHandlersStoreField.SetValue(this, eventHandlersStore);
			}
			eventHandlersStore.Add(key, handler);
			base.WritePostscript();
		}

		// Token: 0x06004233 RID: 16947 RVA: 0x00167C24 File Offset: 0x00166224
		private void CopyCommon(Timeline sourceTimeline)
		{
			EventHandlersStore value = Timeline.EventHandlersStoreField.GetValue(sourceTimeline);
			if (value != null)
			{
				Timeline.EventHandlersStoreField.SetValue(this, new EventHandlersStore(value));
			}
		}

		// Token: 0x06004234 RID: 16948 RVA: 0x00167C54 File Offset: 0x00166254
		private void RemoveEventHandler(EventPrivateKey key, Delegate handler)
		{
			base.WritePreamble();
			EventHandlersStore value = Timeline.EventHandlersStoreField.GetValue(this);
			if (value != null)
			{
				value.Remove(key, handler);
				if (value.Count == 0)
				{
					Timeline.EventHandlersStoreField.ClearValue(this);
				}
				base.WritePostscript();
			}
		}

		// Token: 0x06004235 RID: 16949 RVA: 0x00167C97 File Offset: 0x00166297
		public new Timeline Clone()
		{
			return (Timeline)base.Clone();
		}

		// Token: 0x06004236 RID: 16950 RVA: 0x00167CA4 File Offset: 0x001662A4
		public new Timeline CloneCurrentValue()
		{
			return (Timeline)base.CloneCurrentValue();
		}

		// Token: 0x040029C1 RID: 10689
		public static readonly DependencyProperty AccelerationRatioProperty = DependencyProperty.Register("AccelerationRatio", typeof(double), typeof(Timeline), new PropertyMetadata(0.0, new PropertyChangedCallback(Timeline.Timeline_PropertyChangedFunction)), new ValidateValueCallback(Timeline.ValidateAccelerationDecelerationRatio));

		// Token: 0x040029C2 RID: 10690
		public static readonly DependencyProperty AutoReverseProperty = DependencyProperty.Register("AutoReverse", typeof(bool), typeof(Timeline), new PropertyMetadata(false, new PropertyChangedCallback(Timeline.Timeline_PropertyChangedFunction)));

		// Token: 0x040029C3 RID: 10691
		public static readonly DependencyProperty BeginTimeProperty = DependencyProperty.Register("BeginTime", typeof(TimeSpan?), typeof(Timeline), new PropertyMetadata(TimeSpan.Zero, new PropertyChangedCallback(Timeline.Timeline_PropertyChangedFunction)));

		// Token: 0x040029C4 RID: 10692
		public static readonly DependencyProperty DecelerationRatioProperty = DependencyProperty.Register("DecelerationRatio", typeof(double), typeof(Timeline), new PropertyMetadata(0.0, new PropertyChangedCallback(Timeline.Timeline_PropertyChangedFunction)), new ValidateValueCallback(Timeline.ValidateAccelerationDecelerationRatio));

		// Token: 0x040029C5 RID: 10693
		public static readonly DependencyProperty DesiredFrameRateProperty = DependencyProperty.RegisterAttached("DesiredFrameRate", typeof(int?), typeof(Timeline), new PropertyMetadata(null, new PropertyChangedCallback(Timeline.Timeline_PropertyChangedFunction)), new ValidateValueCallback(Timeline.ValidateDesiredFrameRate));

		// Token: 0x040029C6 RID: 10694
		public static readonly DependencyProperty DurationProperty = DependencyProperty.Register("Duration", typeof(Duration), typeof(Timeline), new PropertyMetadata(Duration.Automatic, new PropertyChangedCallback(Timeline.Timeline_PropertyChangedFunction)));

		// Token: 0x040029C7 RID: 10695
		public static readonly DependencyProperty FillBehaviorProperty = DependencyProperty.Register("FillBehavior", typeof(FillBehavior), typeof(Timeline), new PropertyMetadata(FillBehavior.HoldEnd, new PropertyChangedCallback(Timeline.Timeline_PropertyChangedFunction)), new ValidateValueCallback(Timeline.ValidateFillBehavior));

		// Token: 0x040029C8 RID: 10696
		public static readonly DependencyProperty NameProperty = DependencyProperty.Register("Name", typeof(string), typeof(Timeline), new PropertyMetadata(null, new PropertyChangedCallback(Timeline.Timeline_PropertyChangedFunction)), new ValidateValueCallback(NameValidationHelper.NameValidationCallback));

		// Token: 0x040029C9 RID: 10697
		public static readonly DependencyProperty RepeatBehaviorProperty = DependencyProperty.Register("RepeatBehavior", typeof(RepeatBehavior), typeof(Timeline), new PropertyMetadata(new RepeatBehavior(1.0), new PropertyChangedCallback(Timeline.Timeline_PropertyChangedFunction)));

		// Token: 0x040029CA RID: 10698
		public static readonly DependencyProperty SpeedRatioProperty = DependencyProperty.Register("SpeedRatio", typeof(double), typeof(Timeline), new PropertyMetadata(1.0, new PropertyChangedCallback(Timeline.Timeline_PropertyChangedFunction)), new ValidateValueCallback(Timeline.ValidateSpeedRatio));

		// Token: 0x040029CB RID: 10699
		internal static readonly UncommonField<EventHandlersStore> EventHandlersStoreField = new UncommonField<EventHandlersStore>();

		// Token: 0x040029CC RID: 10700
		internal static readonly EventPrivateKey CurrentGlobalSpeedInvalidatedKey = new EventPrivateKey();

		// Token: 0x040029CD RID: 10701
		internal static readonly EventPrivateKey CurrentStateInvalidatedKey = new EventPrivateKey();

		// Token: 0x040029CE RID: 10702
		internal static readonly EventPrivateKey CurrentTimeInvalidatedKey = new EventPrivateKey();

		// Token: 0x040029CF RID: 10703
		internal static readonly EventPrivateKey CompletedKey = new EventPrivateKey();

		// Token: 0x040029D0 RID: 10704
		internal static readonly EventPrivateKey RemoveRequestedKey = new EventPrivateKey();
	}
}
