using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x020003A4 RID: 932
	public abstract class AnimationTimeline : Timeline
	{
		// Token: 0x060026AD RID: 9901 RVA: 0x0010BFAE File Offset: 0x0010A5AE
		private static void AnimationTimeline_PropertyChangedFunction(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((AnimationTimeline)d).PropertyChanged(e.Property);
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x0010BFC2 File Offset: 0x0010A5C2
		public new AnimationTimeline Clone()
		{
			return (AnimationTimeline)base.Clone();
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x0010BFCF File Offset: 0x0010A5CF
		protected internal override Clock AllocateClock()
		{
			return new AnimationClock(this);
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x0010BFD7 File Offset: 0x0010A5D7
		public new AnimationClock CreateClock()
		{
			return (AnimationClock)base.CreateClock();
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x0010BFE4 File Offset: 0x0010A5E4
		public virtual object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock)
		{
			base.ReadPreamble();
			return defaultDestinationValue;
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x0010BFED File Offset: 0x0010A5ED
		protected override Duration GetNaturalDurationCore(Clock clock)
		{
			return new TimeSpan(0, 0, 1);
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060026B3 RID: 9907
		public abstract Type TargetPropertyType { get; }

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060026B4 RID: 9908 RVA: 0x0010BFFC File Offset: 0x0010A5FC
		public virtual bool IsDestinationDefault
		{
			get
			{
				base.ReadPreamble();
				return false;
			}
		}

		// Token: 0x04001C16 RID: 7190
		public static readonly DependencyProperty IsAdditiveProperty = DependencyProperty.Register("IsAdditive", typeof(bool), typeof(AnimationTimeline), new PropertyMetadata(false, new PropertyChangedCallback(AnimationTimeline.AnimationTimeline_PropertyChangedFunction)));

		// Token: 0x04001C17 RID: 7191
		public static readonly DependencyProperty IsCumulativeProperty = DependencyProperty.Register("IsCumulative", typeof(bool), typeof(AnimationTimeline), new PropertyMetadata(false, new PropertyChangedCallback(AnimationTimeline.AnimationTimeline_PropertyChangedFunction)));
	}
}
