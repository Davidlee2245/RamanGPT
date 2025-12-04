using System;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200039C RID: 924
	public interface IAnimatable
	{
		// Token: 0x06002640 RID: 9792
		void ApplyAnimationClock(DependencyProperty dp, AnimationClock clock);

		// Token: 0x06002641 RID: 9793
		void ApplyAnimationClock(DependencyProperty dp, AnimationClock clock, HandoffBehavior handoffBehavior);

		// Token: 0x06002642 RID: 9794
		void BeginAnimation(DependencyProperty dp, AnimationTimeline animation);

		// Token: 0x06002643 RID: 9795
		void BeginAnimation(DependencyProperty dp, AnimationTimeline animation, HandoffBehavior handoffBehavior);

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002644 RID: 9796
		bool HasAnimatedProperties { get; }

		// Token: 0x06002645 RID: 9797
		object GetAnimationBaseValue(DependencyProperty dp);
	}
}
