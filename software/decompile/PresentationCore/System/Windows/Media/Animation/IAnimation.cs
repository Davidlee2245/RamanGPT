using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200077C RID: 1916
	public interface IAnimation
	{
		// Token: 0x060049D5 RID: 18901
		object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock);
	}
}
