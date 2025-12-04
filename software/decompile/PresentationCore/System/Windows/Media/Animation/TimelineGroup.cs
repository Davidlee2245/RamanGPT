using System;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200076E RID: 1902
	[ContentProperty("Children")]
	public abstract class TimelineGroup : Timeline, IAddChild
	{
		// Token: 0x06004937 RID: 18743 RVA: 0x0010BFA6 File Offset: 0x0010A5A6
		protected TimelineGroup()
		{
		}

		// Token: 0x06004938 RID: 18744 RVA: 0x0017BA35 File Offset: 0x0017A035
		protected TimelineGroup(TimeSpan? beginTime) : base(beginTime)
		{
		}

		// Token: 0x06004939 RID: 18745 RVA: 0x0017BA3E File Offset: 0x0017A03E
		protected TimelineGroup(TimeSpan? beginTime, Duration duration) : base(beginTime, duration)
		{
		}

		// Token: 0x0600493A RID: 18746 RVA: 0x0017BA48 File Offset: 0x0017A048
		protected TimelineGroup(TimeSpan? beginTime, Duration duration, RepeatBehavior repeatBehavior) : base(beginTime, duration, repeatBehavior)
		{
		}

		// Token: 0x0600493B RID: 18747 RVA: 0x0017BA53 File Offset: 0x0017A053
		protected internal override Clock AllocateClock()
		{
			return new ClockGroup(this);
		}

		// Token: 0x0600493C RID: 18748 RVA: 0x0017BA5B File Offset: 0x0017A05B
		public new ClockGroup CreateClock()
		{
			return (ClockGroup)base.CreateClock();
		}

		// Token: 0x0600493D RID: 18749 RVA: 0x0017BA68 File Offset: 0x0017A068
		void IAddChild.AddChild(object child)
		{
			base.WritePreamble();
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			this.AddChild(child);
			base.WritePostscript();
		}

		// Token: 0x0600493E RID: 18750 RVA: 0x0017BA8C File Offset: 0x0017A08C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddChild(object child)
		{
			Timeline timeline = child as Timeline;
			if (timeline == null)
			{
				throw new ArgumentException(SR.Get("Timing_ChildMustBeTimeline"), "child");
			}
			this.Children.Add(timeline);
		}

		// Token: 0x0600493F RID: 18751 RVA: 0x0017BAC4 File Offset: 0x0017A0C4
		void IAddChild.AddText(string childText)
		{
			base.WritePreamble();
			if (childText == null)
			{
				throw new ArgumentNullException("childText");
			}
			this.AddText(childText);
			base.WritePostscript();
		}

		// Token: 0x06004940 RID: 18752 RVA: 0x0017BAE7 File Offset: 0x0017A0E7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddText(string childText)
		{
			throw new InvalidOperationException(SR.Get("Timing_NoTextChildren"));
		}

		// Token: 0x06004941 RID: 18753 RVA: 0x0017BAF8 File Offset: 0x0017A0F8
		public new TimelineGroup Clone()
		{
			return (TimelineGroup)base.Clone();
		}

		// Token: 0x06004942 RID: 18754 RVA: 0x0017BB05 File Offset: 0x0017A105
		public new TimelineGroup CloneCurrentValue()
		{
			return (TimelineGroup)base.CloneCurrentValue();
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06004943 RID: 18755 RVA: 0x0017BB12 File Offset: 0x0017A112
		// (set) Token: 0x06004944 RID: 18756 RVA: 0x0017BB24 File Offset: 0x0017A124
		public TimelineCollection Children
		{
			get
			{
				return (TimelineCollection)base.GetValue(TimelineGroup.ChildrenProperty);
			}
			set
			{
				base.SetValueInternal(TimelineGroup.ChildrenProperty, value);
			}
		}

		// Token: 0x06004945 RID: 18757 RVA: 0x0017BB34 File Offset: 0x0017A134
		static TimelineGroup()
		{
			Type typeFromHandle = typeof(TimelineGroup);
			TimelineGroup.ChildrenProperty = Animatable.RegisterProperty("Children", typeof(TimelineCollection), typeFromHandle, new FreezableDefaultValueFactory(TimelineCollection.Empty), null, null, false, null);
		}

		// Token: 0x04002D88 RID: 11656
		public static readonly DependencyProperty ChildrenProperty;

		// Token: 0x04002D89 RID: 11657
		internal static TimelineCollection s_Children = TimelineCollection.Empty;
	}
}
