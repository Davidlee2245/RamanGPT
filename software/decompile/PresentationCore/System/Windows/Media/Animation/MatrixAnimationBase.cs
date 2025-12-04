using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000781 RID: 1921
	public abstract class MatrixAnimationBase : AnimationTimeline
	{
		// Token: 0x060049F6 RID: 18934 RVA: 0x0017D404 File Offset: 0x0017BA04
		public new MatrixAnimationBase Clone()
		{
			return (MatrixAnimationBase)base.Clone();
		}

		// Token: 0x060049F7 RID: 18935 RVA: 0x0017D411 File Offset: 0x0017BA11
		public sealed override object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock)
		{
			if (defaultOriginValue == null)
			{
				throw new ArgumentNullException("defaultOriginValue");
			}
			if (defaultDestinationValue == null)
			{
				throw new ArgumentNullException("defaultDestinationValue");
			}
			return this.GetCurrentValue((Matrix)defaultOriginValue, (Matrix)defaultDestinationValue, animationClock);
		}

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x060049F8 RID: 18936 RVA: 0x0017D447 File Offset: 0x0017BA47
		public sealed override Type TargetPropertyType
		{
			get
			{
				base.ReadPreamble();
				return typeof(Matrix);
			}
		}

		// Token: 0x060049F9 RID: 18937 RVA: 0x0017D459 File Offset: 0x0017BA59
		public Matrix GetCurrentValue(Matrix defaultOriginValue, Matrix defaultDestinationValue, AnimationClock animationClock)
		{
			base.ReadPreamble();
			if (animationClock == null)
			{
				throw new ArgumentNullException("animationClock");
			}
			if (animationClock.CurrentState == ClockState.Stopped)
			{
				return defaultDestinationValue;
			}
			return this.GetCurrentValueCore(defaultOriginValue, defaultDestinationValue, animationClock);
		}

		// Token: 0x060049FA RID: 18938
		protected abstract Matrix GetCurrentValueCore(Matrix defaultOriginValue, Matrix defaultDestinationValue, AnimationClock animationClock);
	}
}
