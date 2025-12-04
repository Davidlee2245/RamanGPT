using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007E2 RID: 2018
	public class EasingPointKeyFrame : PointKeyFrame
	{
		// Token: 0x06004DF2 RID: 19954 RVA: 0x00184FAB File Offset: 0x001835AB
		public EasingPointKeyFrame()
		{
		}

		// Token: 0x06004DF3 RID: 19955 RVA: 0x0018760F File Offset: 0x00185C0F
		public EasingPointKeyFrame(Point value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004DF4 RID: 19956 RVA: 0x0018761E File Offset: 0x00185C1E
		public EasingPointKeyFrame(Point value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004DF5 RID: 19957 RVA: 0x00187634 File Offset: 0x00185C34
		public EasingPointKeyFrame(Point value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004DF6 RID: 19958 RVA: 0x00187651 File Offset: 0x00185C51
		protected override Freezable CreateInstanceCore()
		{
			return new EasingPointKeyFrame();
		}

		// Token: 0x06004DF7 RID: 19959 RVA: 0x00187658 File Offset: 0x00185C58
		protected override Point InterpolateValueCore(Point baseValue, double keyFrameProgress)
		{
			IEasingFunction easingFunction = this.EasingFunction;
			if (easingFunction != null)
			{
				keyFrameProgress = easingFunction.Ease(keyFrameProgress);
			}
			if (keyFrameProgress == 0.0)
			{
				return baseValue;
			}
			if (keyFrameProgress == 1.0)
			{
				return base.Value;
			}
			return AnimatedTypeHelpers.InterpolatePoint(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x06004DF8 RID: 19960 RVA: 0x001876A6 File Offset: 0x00185CA6
		// (set) Token: 0x06004DF9 RID: 19961 RVA: 0x001876B8 File Offset: 0x00185CB8
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingPointKeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingPointKeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E47 RID: 11847
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingPointKeyFrame));
	}
}
