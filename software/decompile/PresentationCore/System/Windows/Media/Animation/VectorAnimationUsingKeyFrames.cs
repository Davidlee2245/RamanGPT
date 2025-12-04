using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000851 RID: 2129
	[ContentProperty("KeyFrames")]
	public class VectorAnimationUsingKeyFrames : VectorAnimationBase, IKeyFrameAnimation, IAddChild
	{
		// Token: 0x060053D5 RID: 21461 RVA: 0x00199EC9 File Offset: 0x001984C9
		public VectorAnimationUsingKeyFrames()
		{
			this._areKeyTimesValid = true;
		}

		// Token: 0x060053D6 RID: 21462 RVA: 0x00199ED8 File Offset: 0x001984D8
		public new VectorAnimationUsingKeyFrames Clone()
		{
			return (VectorAnimationUsingKeyFrames)base.Clone();
		}

		// Token: 0x060053D7 RID: 21463 RVA: 0x00199EE5 File Offset: 0x001984E5
		public new VectorAnimationUsingKeyFrames CloneCurrentValue()
		{
			return (VectorAnimationUsingKeyFrames)base.CloneCurrentValue();
		}

		// Token: 0x060053D8 RID: 21464 RVA: 0x00199EF2 File Offset: 0x001984F2
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking) & Freezable.Freeze(this._keyFrames, isChecking);
			if (flag & !this._areKeyTimesValid)
			{
				this.ResolveKeyTimes();
			}
			return flag;
		}

		// Token: 0x060053D9 RID: 21465 RVA: 0x00199F1B File Offset: 0x0019851B
		protected override void OnChanged()
		{
			this._areKeyTimesValid = false;
			base.OnChanged();
		}

		// Token: 0x060053DA RID: 21466 RVA: 0x00199F2A File Offset: 0x0019852A
		protected override Freezable CreateInstanceCore()
		{
			return new VectorAnimationUsingKeyFrames();
		}

		// Token: 0x060053DB RID: 21467 RVA: 0x00199F34 File Offset: 0x00198534
		protected override void CloneCore(Freezable sourceFreezable)
		{
			VectorAnimationUsingKeyFrames sourceAnimation = (VectorAnimationUsingKeyFrames)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceAnimation, false);
		}

		// Token: 0x060053DC RID: 21468 RVA: 0x00199F58 File Offset: 0x00198558
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			VectorAnimationUsingKeyFrames sourceAnimation = (VectorAnimationUsingKeyFrames)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceAnimation, true);
		}

		// Token: 0x060053DD RID: 21469 RVA: 0x00199F7C File Offset: 0x0019857C
		protected override void GetAsFrozenCore(Freezable source)
		{
			VectorAnimationUsingKeyFrames sourceAnimation = (VectorAnimationUsingKeyFrames)source;
			base.GetAsFrozenCore(source);
			this.CopyCommon(sourceAnimation, false);
		}

		// Token: 0x060053DE RID: 21470 RVA: 0x00199FA0 File Offset: 0x001985A0
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			VectorAnimationUsingKeyFrames sourceAnimation = (VectorAnimationUsingKeyFrames)source;
			base.GetCurrentValueAsFrozenCore(source);
			this.CopyCommon(sourceAnimation, true);
		}

		// Token: 0x060053DF RID: 21471 RVA: 0x00199FC4 File Offset: 0x001985C4
		private void CopyCommon(VectorAnimationUsingKeyFrames sourceAnimation, bool isCurrentValueClone)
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
					this._keyFrames = (VectorKeyFrameCollection)sourceAnimation._keyFrames.CloneCurrentValue();
				}
				else
				{
					this._keyFrames = sourceAnimation._keyFrames.Clone();
				}
				base.OnFreezablePropertyChanged(null, this._keyFrames);
			}
		}

		// Token: 0x060053E0 RID: 21472 RVA: 0x0019A044 File Offset: 0x00198644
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

		// Token: 0x060053E1 RID: 21473 RVA: 0x0019A068 File Offset: 0x00198668
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddChild(object child)
		{
			VectorKeyFrame vectorKeyFrame = child as VectorKeyFrame;
			if (vectorKeyFrame != null)
			{
				this.KeyFrames.Add(vectorKeyFrame);
				return;
			}
			throw new ArgumentException(SR.Get("Animation_ChildMustBeKeyFrame"), "child");
		}

		// Token: 0x060053E2 RID: 21474 RVA: 0x0019A0A1 File Offset: 0x001986A1
		void IAddChild.AddText(string childText)
		{
			if (childText == null)
			{
				throw new ArgumentNullException("childText");
			}
			this.AddText(childText);
		}

		// Token: 0x060053E3 RID: 21475 RVA: 0x0017E7B0 File Offset: 0x0017CDB0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddText(string childText)
		{
			throw new InvalidOperationException(SR.Get("Animation_NoTextChildren"));
		}

		// Token: 0x060053E4 RID: 21476 RVA: 0x0019A0B8 File Offset: 0x001986B8
		protected sealed override Vector GetCurrentValueCore(Vector defaultOriginValue, Vector defaultDestinationValue, AnimationClock animationClock)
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
			Vector vector;
			if (i == num)
			{
				vector = this.GetResolvedKeyFrameValue(num2);
			}
			else if (value == this._sortedResolvedKeyFrames[i]._resolvedKeyTime)
			{
				vector = this.GetResolvedKeyFrameValue(i);
			}
			else
			{
				Vector baseValue;
				double keyFrameProgress;
				if (i == 0)
				{
					if (this.IsAdditive)
					{
						baseValue = AnimatedTypeHelpers.GetZeroValueVector(defaultOriginValue);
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
				vector = this.GetResolvedKeyFrame(i).InterpolateValue(baseValue, keyFrameProgress);
			}
			if (this.IsCumulative)
			{
				double num4 = (double)(animationClock.CurrentIteration - 1).Value;
				if (num4 > 0.0)
				{
					vector = AnimatedTypeHelpers.AddVector(vector, AnimatedTypeHelpers.ScaleVector(this.GetResolvedKeyFrameValue(num2), num4));
				}
			}
			if (this.IsAdditive)
			{
				return AnimatedTypeHelpers.AddVector(defaultOriginValue, vector);
			}
			return vector;
		}

		// Token: 0x060053E5 RID: 21477 RVA: 0x0019A2B5 File Offset: 0x001988B5
		protected sealed override Duration GetNaturalDurationCore(Clock clock)
		{
			return new Duration(this.LargestTimeSpanKeyTime);
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x060053E6 RID: 21478 RVA: 0x0019A2C2 File Offset: 0x001988C2
		// (set) Token: 0x060053E7 RID: 21479 RVA: 0x0019A2CA File Offset: 0x001988CA
		IList IKeyFrameAnimation.KeyFrames
		{
			get
			{
				return this.KeyFrames;
			}
			set
			{
				this.KeyFrames = (VectorKeyFrameCollection)value;
			}
		}

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x060053E8 RID: 21480 RVA: 0x0019A2D8 File Offset: 0x001988D8
		// (set) Token: 0x060053E9 RID: 21481 RVA: 0x0019A332 File Offset: 0x00198932
		public VectorKeyFrameCollection KeyFrames
		{
			get
			{
				base.ReadPreamble();
				if (this._keyFrames == null)
				{
					if (base.IsFrozen)
					{
						this._keyFrames = VectorKeyFrameCollection.Empty;
					}
					else
					{
						base.WritePreamble();
						this._keyFrames = new VectorKeyFrameCollection();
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

		// Token: 0x060053EA RID: 21482 RVA: 0x0019A36B File Offset: 0x0019896B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeKeyFrames()
		{
			base.ReadPreamble();
			return this._keyFrames != null && this._keyFrames.Count > 0;
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x060053EB RID: 21483 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x060053EC RID: 21484 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x060053ED RID: 21485 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x060053EE RID: 21486 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x060053EF RID: 21487 RVA: 0x0019A38B File Offset: 0x0019898B
		private Vector GetResolvedKeyFrameValue(int resolvedKeyFrameIndex)
		{
			return this.GetResolvedKeyFrame(resolvedKeyFrameIndex).Value;
		}

		// Token: 0x060053F0 RID: 21488 RVA: 0x0019A399 File Offset: 0x00198999
		private VectorKeyFrame GetResolvedKeyFrame(int resolvedKeyFrameIndex)
		{
			return this._keyFrames[this._sortedResolvedKeyFrames[resolvedKeyFrameIndex]._originalKeyFrameIndex];
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x060053F1 RID: 21489 RVA: 0x0019A3B8 File Offset: 0x001989B8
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

		// Token: 0x060053F2 RID: 21490 RVA: 0x0019A438 File Offset: 0x00198A38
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
						VectorAnimationUsingKeyFrames.KeyTimeBlock keyTimeBlock = default(VectorAnimationUsingKeyFrames.KeyTimeBlock);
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
				VectorAnimationUsingKeyFrames.KeyTimeBlock keyTimeBlock2 = (VectorAnimationUsingKeyFrames.KeyTimeBlock)arrayList[j];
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

		// Token: 0x060053F3 RID: 21491 RVA: 0x0019A714 File Offset: 0x00198D14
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
					Vector from = this._keyFrames[num - 1].Value;
					do
					{
						Vector value = this._keyFrames[num].Value;
						num4 += AnimatedTypeHelpers.GetSegmentLengthVector(from, value);
						list.Add(num4);
						from = value;
						num++;
					}
					while (num < num2 && this._keyFrames[num].KeyTime.Type == KeyTimeType.Paced);
					num4 += AnimatedTypeHelpers.GetSegmentLengthVector(from, this._keyFrames[num].Value);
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

		// Token: 0x04002F26 RID: 12070
		private VectorKeyFrameCollection _keyFrames;

		// Token: 0x04002F27 RID: 12071
		private ResolvedKeyFrameEntry[] _sortedResolvedKeyFrames;

		// Token: 0x04002F28 RID: 12072
		private bool _areKeyTimesValid;

		// Token: 0x02000852 RID: 2130
		private struct KeyTimeBlock
		{
			// Token: 0x04002F29 RID: 12073
			public int BeginIndex;

			// Token: 0x04002F2A RID: 12074
			public int EndIndex;
		}
	}
}
