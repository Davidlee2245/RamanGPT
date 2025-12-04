using System;
using System.Collections.Generic;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000754 RID: 1876
	internal class AnimationLayer
	{
		// Token: 0x0600487E RID: 18558 RVA: 0x001787F7 File Offset: 0x00176DF7
		internal AnimationLayer(AnimationStorage ownerStorage)
		{
			this._ownerStorage = ownerStorage;
			this._removeRequestedHandler = new EventHandler(this.OnRemoveRequested);
		}

		// Token: 0x0600487F RID: 18559 RVA: 0x00178824 File Offset: 0x00176E24
		internal void ApplyAnimationClocks(IList<AnimationClock> newAnimationClocks, HandoffBehavior handoffBehavior, object defaultDestinationValue)
		{
			if (handoffBehavior == HandoffBehavior.SnapshotAndReplace)
			{
				EventHandler value = new EventHandler(this.OnCurrentStateInvalidated);
				if (this._hasStickySnapshotValue)
				{
					this._animationClocks[0].CurrentStateInvalidated -= value;
					this.DetachAnimationClocks();
				}
				else if (this._animationClocks != null)
				{
					this._snapshotValue = this.GetCurrentValue(defaultDestinationValue);
					this.DetachAnimationClocks();
				}
				else
				{
					this._snapshotValue = defaultDestinationValue;
				}
				if (newAnimationClocks != null && newAnimationClocks[0].CurrentState == ClockState.Stopped)
				{
					this._hasStickySnapshotValue = true;
					newAnimationClocks[0].CurrentStateInvalidated += value;
				}
				else
				{
					this._hasStickySnapshotValue = false;
				}
				this.SetAnimationClocks(newAnimationClocks);
				return;
			}
			if (newAnimationClocks == null)
			{
				return;
			}
			if (this._animationClocks == null)
			{
				this.SetAnimationClocks(newAnimationClocks);
				return;
			}
			this.AppendAnimationClocks(newAnimationClocks);
		}

		// Token: 0x06004880 RID: 18560 RVA: 0x001788DC File Offset: 0x00176EDC
		private void DetachAnimationClocks()
		{
			int count = this._animationClocks.Count;
			for (int i = 0; i < count; i++)
			{
				this._ownerStorage.DetachAnimationClock(this._animationClocks[i], this._removeRequestedHandler);
			}
			this._animationClocks = null;
		}

		// Token: 0x06004881 RID: 18561 RVA: 0x00178928 File Offset: 0x00176F28
		private void SetAnimationClocks(IList<AnimationClock> animationClocks)
		{
			this._animationClocks = animationClocks;
			int count = animationClocks.Count;
			for (int i = 0; i < count; i++)
			{
				this._ownerStorage.AttachAnimationClock(animationClocks[i], this._removeRequestedHandler);
			}
		}

		// Token: 0x06004882 RID: 18562 RVA: 0x00178967 File Offset: 0x00176F67
		private void OnCurrentStateInvalidated(object sender, EventArgs args)
		{
			this._hasStickySnapshotValue = false;
			((AnimationClock)sender).CurrentStateInvalidated -= this.OnCurrentStateInvalidated;
		}

		// Token: 0x06004883 RID: 18563 RVA: 0x00178988 File Offset: 0x00176F88
		private void OnRemoveRequested(object sender, EventArgs args)
		{
			AnimationClock animationClock = (AnimationClock)sender;
			int num = this._animationClocks.IndexOf(animationClock);
			if (this._hasStickySnapshotValue && num == 0)
			{
				this._animationClocks[0].CurrentStateInvalidated -= this.OnCurrentStateInvalidated;
				this._hasStickySnapshotValue = false;
			}
			this._animationClocks.RemoveAt(num);
			this._ownerStorage.DetachAnimationClock(animationClock, this._removeRequestedHandler);
			AnimationStorage ownerStorage = this._ownerStorage;
			if (this._animationClocks.Count == 0)
			{
				this._animationClocks = null;
				this._snapshotValue = DependencyProperty.UnsetValue;
				this._ownerStorage.RemoveLayer(this);
				this._ownerStorage = null;
			}
			ownerStorage.WritePostscript();
		}

		// Token: 0x06004884 RID: 18564 RVA: 0x00178A34 File Offset: 0x00177034
		private void AppendAnimationClocks(IList<AnimationClock> newAnimationClocks)
		{
			int count = newAnimationClocks.Count;
			List<AnimationClock> list = this._animationClocks as List<AnimationClock>;
			if (list == null)
			{
				int num = (this._animationClocks == null) ? 0 : this._animationClocks.Count;
				list = new List<AnimationClock>(num + count);
				for (int i = 0; i < num; i++)
				{
					list.Add(this._animationClocks[i]);
				}
				this._animationClocks = list;
			}
			for (int j = 0; j < count; j++)
			{
				AnimationClock animationClock = newAnimationClocks[j];
				list.Add(animationClock);
				this._ownerStorage.AttachAnimationClock(animationClock, this._removeRequestedHandler);
			}
		}

		// Token: 0x06004885 RID: 18565 RVA: 0x00178AD4 File Offset: 0x001770D4
		internal object GetCurrentValue(object defaultDestinationValue)
		{
			if (this._hasStickySnapshotValue && this._animationClocks[0].CurrentState == ClockState.Stopped)
			{
				return this._snapshotValue;
			}
			if (this._animationClocks == null)
			{
				return this._snapshotValue;
			}
			object obj = this._snapshotValue;
			bool flag = false;
			if (obj == DependencyProperty.UnsetValue)
			{
				obj = defaultDestinationValue;
			}
			int count = this._animationClocks.Count;
			for (int i = 0; i < count; i++)
			{
				AnimationClock animationClock = this._animationClocks[i];
				if (animationClock.CurrentState != ClockState.Stopped)
				{
					flag = true;
					obj = animationClock.GetCurrentValue(obj, defaultDestinationValue);
				}
			}
			if (flag)
			{
				return obj;
			}
			return defaultDestinationValue;
		}

		// Token: 0x04002D31 RID: 11569
		private object _snapshotValue = DependencyProperty.UnsetValue;

		// Token: 0x04002D32 RID: 11570
		private IList<AnimationClock> _animationClocks;

		// Token: 0x04002D33 RID: 11571
		private AnimationStorage _ownerStorage;

		// Token: 0x04002D34 RID: 11572
		private EventHandler _removeRequestedHandler;

		// Token: 0x04002D35 RID: 11573
		private bool _hasStickySnapshotValue;
	}
}
