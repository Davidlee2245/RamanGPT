using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Media3D;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200084B RID: 2123
	[ContentProperty("KeyFrames")]
	public class Vector3DAnimationUsingKeyFrames : Vector3DAnimationBase, IKeyFrameAnimation, IAddChild
	{
		// Token: 0x06005377 RID: 21367 RVA: 0x001989CD File Offset: 0x00196FCD
		public Vector3DAnimationUsingKeyFrames()
		{
			this._areKeyTimesValid = true;
		}

		// Token: 0x06005378 RID: 21368 RVA: 0x001989DC File Offset: 0x00196FDC
		public new Vector3DAnimationUsingKeyFrames Clone()
		{
			return (Vector3DAnimationUsingKeyFrames)base.Clone();
		}

		// Token: 0x06005379 RID: 21369 RVA: 0x001989E9 File Offset: 0x00196FE9
		public new Vector3DAnimationUsingKeyFrames CloneCurrentValue()
		{
			return (Vector3DAnimationUsingKeyFrames)base.CloneCurrentValue();
		}

		// Token: 0x0600537A RID: 21370 RVA: 0x001989F6 File Offset: 0x00196FF6
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking) & Freezable.Freeze(this._keyFrames, isChecking);
			if (flag & !this._areKeyTimesValid)
			{
				this.ResolveKeyTimes();
			}
			return flag;
		}

		// Token: 0x0600537B RID: 21371 RVA: 0x00198A1F File Offset: 0x0019701F
		protected override void OnChanged()
		{
			this._areKeyTimesValid = false;
			base.OnChanged();
		}

		// Token: 0x0600537C RID: 21372 RVA: 0x00198A2E File Offset: 0x0019702E
		protected override Freezable CreateInstanceCore()
		{
			return new Vector3DAnimationUsingKeyFrames();
		}

		// Token: 0x0600537D RID: 21373 RVA: 0x00198A38 File Offset: 0x00197038
		protected override void CloneCore(Freezable sourceFreezable)
		{
			Vector3DAnimationUsingKeyFrames sourceAnimation = (Vector3DAnimationUsingKeyFrames)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceAnimation, false);
		}

		// Token: 0x0600537E RID: 21374 RVA: 0x00198A5C File Offset: 0x0019705C
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			Vector3DAnimationUsingKeyFrames sourceAnimation = (Vector3DAnimationUsingKeyFrames)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceAnimation, true);
		}

		// Token: 0x0600537F RID: 21375 RVA: 0x00198A80 File Offset: 0x00197080
		protected override void GetAsFrozenCore(Freezable source)
		{
			Vector3DAnimationUsingKeyFrames sourceAnimation = (Vector3DAnimationUsingKeyFrames)source;
			base.GetAsFrozenCore(source);
			this.CopyCommon(sourceAnimation, false);
		}

		// Token: 0x06005380 RID: 21376 RVA: 0x00198AA4 File Offset: 0x001970A4
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			Vector3DAnimationUsingKeyFrames sourceAnimation = (Vector3DAnimationUsingKeyFrames)source;
			base.GetCurrentValueAsFrozenCore(source);
			this.CopyCommon(sourceAnimation, true);
		}

		// Token: 0x06005381 RID: 21377 RVA: 0x00198AC8 File Offset: 0x001970C8
		private void CopyCommon(Vector3DAnimationUsingKeyFrames sourceAnimation, bool isCurrentValueClone)
		{
			this._areKeyTimesValid = sourceAnimation._areKeyTimesValid;
			if (this._areKeyTimesValid && sourceAnimation._sortedResolvedKeyFrames != null)
			{
				this._sortedResolvedKeyFrames = (ResolvedKeyFrameEntry[])sourceAnimation._sortedResolvedKeyFrames.Clone();
			}
			if (sourceAnimation._keyFrames != null)
			{
				if (isCurrentValueClone)
				{
					this._keyFrames = (Vector3DKeyFrameCollection)sourceAnimation._keyFrames.CloneCurrentValue();
				}
				else
				{
					this._keyFrames = sourceAnimation._keyFrames.Clone();
				}
				base.OnFreezablePropertyChanged(null, this._keyFrames);
			}
		}

		// Token: 0x06005382 RID: 21378 RVA: 0x00198B48 File Offset: 0x00197148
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

		// Token: 0x06005383 RID: 21379 RVA: 0x00198B6C File Offset: 0x0019716C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddChild(object child)
		{
			Vector3DKeyFrame vector3DKeyFrame = child as Vector3DKeyFrame;
			if (vector3DKeyFrame != null)
			{
				this.KeyFrames.Add(vector3DKeyFrame);
				return;
			}
			throw new ArgumentException(SR.Get("Animation_ChildMustBeKeyFrame"), "child");
		}

		// Token: 0x06005384 RID: 21380 RVA: 0x00198BA5 File Offset: 0x001971A5
		void IAddChild.AddText(string childText)
		{
			if (childText == null)
			{
				throw new ArgumentNullException("childText");
			}
			this.AddText(childText);
		}

		// Token: 0x06005385 RID: 21381 RVA: 0x0017E7B0 File Offset: 0x0017CDB0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddText(string childText)
		{
			throw new InvalidOperationException(SR.Get("Animation_NoTextChildren"));
		}

		// Token: 0x06005386 RID: 21382 RVA: 0x00198BBC File Offset: 0x001971BC
		protected sealed override Vector3D GetCurrentValueCore(Vector3D defaultOriginValue, Vector3D defaultDestinationValue, AnimationClock animationClock)
		{
			if (this._keyFrames == null)
			{
				return defaultDestinationValue;
			}
			if (!this._areKeyTimesValid)
			{
				this.ResolveKeyTimes();
			}
			if (this._sortedResolvedKeyFrames == null)
			{
				return defaultDestinationValue;
			}
			TimeSpan value = animationClock.CurrentTime.Value;
			int num = this._sortedResolvedKeyFrames.Length;
			int num2 = num - 1;
			int i;
			for (i = 0; i < num; i++)
			{
				if (!(value > this._sortedResolvedKeyFrames[i]._resolvedKeyTime))
				{
					break;
				}
			}
			while (i < num2 && value == this._sortedResolvedKeyFrames[i + 1]._resolvedKeyTime)
			{
				i++;
			}
			Vector3D vector3D;
			if (i == num)
			{
				vector3D = this.GetResolvedKeyFrameValue(num2);
			}
			else if (value == this._sortedResolvedKeyFrames[i]._resolvedKeyTime)
			{
				vector3D = this.GetResolvedKeyFrameValue(i);
			}
			else
			{
				Vector3D baseValue;
				double keyFrameProgress;
				if (i == 0)
				{
					if (this.IsAdditive)
					{
						baseValue = AnimatedTypeHelpers.GetZeroValueVector3D(defaultOriginValue);
					}
					else
					{
						baseValue = defaultOriginValue;
					}
					keyFrameProgress = value.TotalMilliseconds / this._sortedResolvedKeyFrames[0]._resolvedKeyTime.TotalMilliseconds;
				}
				else
				{
					int num3 = i - 1;
					TimeSpan resolvedKeyTime = this._sortedResolvedKeyFrames[num3]._resolvedKeyTime;
					baseValue = this.GetResolvedKeyFrameValue(num3);
					TimeSpan timeSpan = value - resolvedKeyTime;
					TimeSpan timeSpan2 = this._sortedResolvedKeyFrames[i]._resolvedKeyTime - resolvedKeyTime;
					keyFrameProgress = timeSpan.TotalMilliseconds / timeSpan2.TotalMilliseconds;
				}
				vector3D = this.GetResolvedKeyFrame(i).InterpolateValue(baseValue, keyFrameProgress);
			}
			if (this.IsCumulative)
			{
				double num4 = (double)(animationClock.CurrentIteration - 1).Value;
				if (num4 > 0.0)
				{
					vector3D = AnimatedTypeHelpers.AddVector3D(vector3D, AnimatedTypeHelpers.ScaleVector3D(this.GetResolvedKeyFrameValue(num2), num4));
				}
			}
			if (this.IsAdditive)
			{
				return AnimatedTypeHelpers.AddVector3D(defaultOriginValue, vector3D);
			}
			return vector3D;
		}

		// Token: 0x06005387 RID: 21383 RVA: 0x00198DB9 File Offset: 0x001973B9
		protected sealed override Duration GetNaturalDurationCore(Clock clock)
		{
			return new Duration(this.LargestTimeSpanKeyTime);
		}

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06005388 RID: 21384 RVA: 0x00198DC6 File Offset: 0x001973C6
		// (set) Token: 0x06005389 RID: 21385 RVA: 0x00198DCE File Offset: 0x001973CE
		IList IKeyFrameAnimation.KeyFrames
		{
			get
			{
				return this.KeyFrames;
			}
			set
			{
				this.KeyFrames = (Vector3DKeyFrameCollection)value;
			}
		}

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x0600538A RID: 21386 RVA: 0x00198DDC File Offset: 0x001973DC
		// (set) Token: 0x0600538B RID: 21387 RVA: 0x00198E36 File Offset: 0x00197436
		public Vector3DKeyFrameCollection KeyFrames
		{
			get
			{
				base.ReadPreamble();
				if (this._keyFrames == null)
				{
					if (base.IsFrozen)
					{
						this._keyFrames = Vector3DKeyFrameCollection.Empty;
					}
					else
					{
						base.WritePreamble();
						this._keyFrames = new Vector3DKeyFrameCollection();
						base.OnFreezablePropertyChanged(null, this._keyFrames);
						base.WritePostscript();
					}
				}
				return this._keyFrames;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.WritePreamble();
				if (value != this._keyFrames)
				{
					base.OnFreezablePropertyChanged(this._keyFrames, value);
					this._keyFrames = value;
					base.WritePostscript();
				}
			}
		}

		// Token: 0x0600538C RID: 21388 RVA: 0x00198E6F File Offset: 0x0019746F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeKeyFrames()
		{
			base.ReadPreamble();
			return this._keyFrames != null && this._keyFrames.Count > 0;
		}

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x0600538D RID: 21389 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x0600538E RID: 21390 RVA: 0x0017DD9A File Offset: 0x0017C39A
		public bool IsAdditive
		{
			get
			{
				return (bool)base.GetValue(AnimationTimeline.IsAdditiveProperty);
			}
			set
			{
				base.SetValueInternal(AnimationTimeline.IsAdditiveProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x0600538F RID: 21391 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06005390 RID: 21392 RVA: 0x0017DDAD File Offset: 0x0017C3AD
		public bool IsCumulative
		{
			get
			{
				return (bool)base.GetValue(AnimationTimeline.IsCumulativeProperty);
			}
			set
			{
				base.SetValueInternal(AnimationTimeline.IsCumulativeProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x06005391 RID: 21393 RVA: 0x00198E8F File Offset: 0x0019748F
		private Vector3D GetResolvedKeyFrameValue(int resolvedKeyFrameIndex)
		{
			return this.GetResolvedKeyFrame(resolvedKeyFrameIndex).Value;
		}

		// Token: 0x06005392 RID: 21394 RVA: 0x00198E9D File Offset: 0x0019749D
		private Vector3DKeyFrame GetResolvedKeyFrame(int resolvedKeyFrameIndex)
		{
			return this._keyFrames[this._sortedResolvedKeyFrames[resolvedKeyFrameIndex]._originalKeyFrameIndex];
		}

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x06005393 RID: 21395 RVA: 0x00198EBC File Offset: 0x001974BC
		private TimeSpan LargestTimeSpanKeyTime
		{
			get
			{
				bool flag = false;
				TimeSpan timeSpan = TimeSpan.Zero;
				if (this._keyFrames != null)
				{
					int count = this._keyFrames.Count;
					for (int i = 0; i < count; i++)
					{
						KeyTime keyTime = this._keyFrames[i].KeyTime;
						if (keyTime.Type == KeyTimeType.TimeSpan)
						{
							flag = true;
							if (keyTime.TimeSpan > timeSpan)
							{
								timeSpan = keyTime.TimeSpan;
							}
						}
					}
				}
				if (flag)
				{
					return timeSpan;
				}
				return TimeSpan.FromSeconds(1.0);
			}
		}

		// Token: 0x06005394 RID: 21396 RVA: 0x00198F3C File Offset: 0x0019753C
		private void ResolveKeyTimes()
		{
			int num = 0;
			if (this._keyFrames != null)
			{
				num = this._keyFrames.Count;
			}
			if (num == 0)
			{
				this._sortedResolvedKeyFrames = null;
				this._areKeyTimesValid = true;
				return;
			}
			this._sortedResolvedKeyFrames = new ResolvedKeyFrameEntry[num];
			int i;
			for (i = 0; i < num; i++)
			{
				this._sortedResolvedKeyFrames[i]._originalKeyFrameIndex = i;
			}
			TimeSpan resolvedKeyTime = TimeSpan.Zero;
			Duration duration = base.Duration;
			if (duration.HasTimeSpan)
			{
				resolvedKeyTime = duration.TimeSpan;
			}
			else
			{
				resolvedKeyTime = this.LargestTimeSpanKeyTime;
			}
			int num2 = num - 1;
			ArrayList arrayList = new ArrayList();
			bool flag = false;
			i = 0;
			while (i < num)
			{
				KeyTime keyTime = this._keyFrames[i].KeyTime;
				switch (keyTime.Type)
				{
				case KeyTimeType.Uniform:
				case KeyTimeType.Paced:
					if (i == num2)
					{
						this._sortedResolvedKeyFrames[i]._resolvedKeyTime = resolvedKeyTime;
						i++;
					}
					else if (i == 0 && keyTime.Type == KeyTimeType.Paced)
					{
						this._sortedResolvedKeyFrames[i]._resolvedKeyTime = TimeSpan.Zero;
						i++;
					}
					else
					{
						if (keyTime.Type == KeyTimeType.Paced)
						{
							flag = true;
						}
						Vector3DAnimationUsingKeyFrames.KeyTimeBlock keyTimeBlock = default(Vector3DAnimationUsingKeyFrames.KeyTimeBlock);
						keyTimeBlock.BeginIndex = i;
						while (++i < num2)
						{
							KeyTimeType type = this._keyFrames[i].KeyTime.Type;
							if (type == KeyTimeType.Percent || type == KeyTimeType.TimeSpan)
							{
								break;
							}
							if (type == KeyTimeType.Paced)
							{
								flag = true;
							}
						}
						keyTimeBlock.EndIndex = i;
						arrayList.Add(keyTimeBlock);
					}
					break;
				case KeyTimeType.Percent:
					this._sortedResolvedKeyFrames[i]._resolvedKeyTime = TimeSpan.FromMilliseconds(keyTime.Percent * resolvedKeyTime.TotalMilliseconds);
					i++;
					break;
				case KeyTimeType.TimeSpan:
					this._sortedResolvedKeyFrames[i]._resolvedKeyTime = keyTime.TimeSpan;
					i++;
					break;
				}
			}
			for (int j = 0; j < arrayList.Count; j++)
			{
				Vector3DAnimationUsingKeyFrames.KeyTimeBlock keyTimeBlock2 = (Vector3DAnimationUsingKeyFrames.KeyTimeBlock)arrayList[j];
				TimeSpan timeSpan = TimeSpan.Zero;
				if (keyTimeBlock2.BeginIndex > 0)
				{
					timeSpan = this._sortedResolvedKeyFrames[keyTimeBlock2.BeginIndex - 1]._resolvedKeyTime;
				}
				long num3 = (long)(keyTimeBlock2.EndIndex - keyTimeBlock2.BeginIndex + 1);
				TimeSpan t = TimeSpan.FromTicks((this._sortedResolvedKeyFrames[keyTimeBlock2.EndIndex]._resolvedKeyTime - timeSpan).Ticks / num3);
				i = keyTimeBlock2.BeginIndex;
				TimeSpan timeSpan2 = timeSpan + t;
				while (i < keyTimeBlock2.EndIndex)
				{
					this._sortedResolvedKeyFrames[i]._resolvedKeyTime = timeSpan2;
					timeSpan2 += t;
					i++;
				}
			}
			if (flag)
			{
				this.ResolvePacedKeyTimes();
			}
			Array.Sort<ResolvedKeyFrameEntry>(this._sortedResolvedKeyFrames);
			this._areKeyTimesValid = true;
		}

		// Token: 0x06005395 RID: 21397 RVA: 0x00199218 File Offset: 0x00197818
		private void ResolvePacedKeyTimes()
		{
			int num = 1;
			int num2 = this._sortedResolvedKeyFrames.Length - 1;
			do
			{
				if (this._keyFrames[num].KeyTime.Type == KeyTimeType.Paced)
				{
					int num3 = num;
					List<double> list = new List<double>();
					TimeSpan resolvedKeyTime = this._sortedResolvedKeyFrames[num - 1]._resolvedKeyTime;
					double num4 = 0.0;
					Vector3D from = this._keyFrames[num - 1].Value;
					do
					{
						Vector3D value = this._keyFrames[num].Value;
						num4 += AnimatedTypeHelpers.GetSegmentLengthVector3D(from, value);
						list.Add(num4);
						from = value;
						num++;
					}
					while (num < num2 && this._keyFrames[num].KeyTime.Type == KeyTimeType.Paced);
					num4 += AnimatedTypeHelpers.GetSegmentLengthVector3D(from, this._keyFrames[num].Value);
					TimeSpan timeSpan = this._sortedResolvedKeyFrames[num]._resolvedKeyTime - resolvedKeyTime;
					int i = 0;
					int num5 = num3;
					while (i < list.Count)
					{
						this._sortedResolvedKeyFrames[num5]._resolvedKeyTime = resolvedKeyTime + TimeSpan.FromMilliseconds(list[i] / num4 * timeSpan.TotalMilliseconds);
						i++;
						num5++;
					}
				}
				else
				{
					num++;
				}
			}
			while (num < num2);
		}

		// Token: 0x04002F15 RID: 12053
		private Vector3DKeyFrameCollection _keyFrames;

		// Token: 0x04002F16 RID: 12054
		private ResolvedKeyFrameEntry[] _sortedResolvedKeyFrames;

		// Token: 0x04002F17 RID: 12055
		private bool _areKeyTimesValid;

		// Token: 0x0200084C RID: 2124
		private struct KeyTimeBlock
		{
			// Token: 0x04002F18 RID: 12056
			public int BeginIndex;

			// Token: 0x04002F19 RID: 12057
			public int EndIndex;
		}
	}
}
