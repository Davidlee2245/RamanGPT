using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007DF RID: 2015
	public class EasingInt16KeyFrame : Int16KeyFrame
	{
		// Token: 0x06004DD7 RID: 19927 RVA: 0x00184907 File Offset: 0x00182F07
		public EasingInt16KeyFrame()
		{
		}

		// Token: 0x06004DD8 RID: 19928 RVA: 0x0018737B File Offset: 0x0018597B
		public EasingInt16KeyFrame(short value) : this()
		{
			base.Value = value;
		}

		// Token: 0x06004DD9 RID: 19929 RVA: 0x0018738A File Offset: 0x0018598A
		public EasingInt16KeyFrame(short value, KeyTime keyTime) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
		}

		// Token: 0x06004DDA RID: 19930 RVA: 0x001873A0 File Offset: 0x001859A0
		public EasingInt16KeyFrame(short value, KeyTime keyTime, IEasingFunction easingFunction) : this()
		{
			base.Value = value;
			base.KeyTime = keyTime;
			this.EasingFunction = easingFunction;
		}

		// Token: 0x06004DDB RID: 19931 RVA: 0x001873BD File Offset: 0x001859BD
		protected override Freezable CreateInstanceCore()
		{
			return new EasingInt16KeyFrame();
		}

		// Token: 0x06004DDC RID: 19932 RVA: 0x001873C4 File Offset: 0x001859C4
		protected override short InterpolateValueCore(short baseValue, double keyFrameProgress)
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
			return AnimatedTypeHelpers.InterpolateInt16(baseValue, base.Value, keyFrameProgress);
		}

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x06004DDD RID: 19933 RVA: 0x00187412 File Offset: 0x00185A12
		// (set) Token: 0x06004DDE RID: 19934 RVA: 0x00187424 File Offset: 0x00185A24
		public IEasingFunction EasingFunction
		{
			get
			{
				return (IEasingFunction)base.GetValue(EasingInt16KeyFrame.EasingFunctionProperty);
			}
			set
			{
				base.SetValueInternal(EasingInt16KeyFrame.EasingFunctionProperty, value);
			}
		}

		// Token: 0x04002E44 RID: 11844
		public static readonly DependencyProperty EasingFunctionProperty = DependencyProperty.Register("EasingFunction", typeof(IEasingFunction), typeof(EasingInt16KeyFrame));
	}
}
