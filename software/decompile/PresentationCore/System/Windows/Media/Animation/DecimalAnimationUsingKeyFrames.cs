using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007AE RID: 1966
	[ContentProperty("KeyFrames")]
	public class DecimalAnimationUsingKeyFrames : DecimalAnimationBase, IKeyFrameAnimation, IAddChild
	{
		// Token: 0x06004BF2 RID: 19442 RVA: 0x001836F5 File Offset: 0x00181CF5
		public DecimalAnimationUsingKeyFrames()
		{
			this._areKeyTimesValid = true;
		}

		// Token: 0x06004BF3 RID: 19443 RVA: 0x00183704 File Offset: 0x00181D04
		public new DecimalAnimationUsingKeyFrames Clone()
		{
			return (DecimalAnimationUsingKeyFrames)base.Clone();
		}

		// Token: 0x06004BF4 RID: 19444 RVA: 0x00183711 File Offset: 0x00181D11
		public new DecimalAnimationUsingKeyFrames CloneCurrentValue()
		{
			return (DecimalAnimationUsingKeyFrames)base.CloneCurrentValue();
		}

		// Token: 0x06004BF5 RID: 19445 RVA: 0x0018371E File Offset: 0x00181D1E
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking) & Freezable.Freeze(this._keyFrames, isChecking);
			if (flag & !this._areKeyTimesValid)
			{
				this.ResolveKeyTimes();
			}
			return flag;
		}

		// Token: 0x06004BF6 RID: 19446 RVA: 0x00183747 File Offset: 0x00181D47
		protected override void OnChanged()
		{
			this._areKeyTimesValid = false;
			base.OnChanged();
		}

		// Token: 0x06004BF7 RID: 19447 RVA: 0x00183756 File Offset: 0x00181D56
		protected override Freezable CreateInstanceCore()
		{
			return new DecimalAnimationUsingKeyFrames();
		}

		// Token: 0x06004BF8 RID: 19448 RVA: 0x00183760 File Offset: 0x00181D60
		protected override void CloneCore(Freezable sourceFreezable)
		{
			DecimalAnimationUsingKeyFrames sourceAnimation = (DecimalAnimationUsingKeyFrames)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceAnimation, false);
		}

		// Token: 0x06004BF9 RID: 19449 RVA: 0x00183784 File Offset: 0x00181D84
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			DecimalAnimationUsingKeyFrames sourceAnimation = (DecimalAnimationUsingKeyFrames)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceAnimation, true);
		}

		// Token: 0x06004BFA RID: 19450 RVA: 0x001837A8 File Offset: 0x00181DA8
		protected override void GetAsFrozenCore(Freezable source)
		{
			DecimalAnimationUsingKeyFrames sourceAnimation = (DecimalAnimationUsingKeyFrames)source;
			base.GetAsFrozenCore(source);
			this.CopyCommon(sourceAnimation, false);
		}

		// Token: 0x06004BFB RID: 19451 RVA: 0x001837CC File Offset: 0x00181DCC
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			DecimalAnimationUsingKeyFrames sourceAnimation = (DecimalAnimationUsingKeyFrames)source;
			base.GetCurrentValueAsFrozenCore(source);
			this.CopyCommon(sourceAnimation, true);
		}

		// Token: 0x06004BFC RID: 19452 RVA: 0x001837F0 File Offset: 0x00181DF0
		private void CopyCommon(DecimalAnimationUsingKeyFrames sourceAnimation, bool isCurrentValueClone)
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
					this._keyFrames = (DecimalKeyFrameCollection)sourceAnimation._keyFrames.CloneCurrentValue();
				}
				else
				{
					this._keyFrames = sourceAnimation._keyFrames.Clone();
				}
				base.OnFreezablePropertyChanged(null, this._keyFrames);
			}
		}

		// Token: 0x06004BFD RID: 19453 RVA: 0x00183870 File Offset: 0x00181E70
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

		// Token: 0x06004BFE RID: 19454 RVA: 0x00183894 File Offset: 0x00181E94
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddChild(object child)
		{
			DecimalKeyFrame decimalKeyFrame = child as DecimalKeyFrame;
			if (decimalKeyFrame != null)
			{
				this.KeyFrames.Add(decimalKeyFrame);
				return;
			}
			throw new ArgumentException(SR.Get("Animation_ChildMustBeKeyFrame"), "child");
		}

		// Token: 0x06004BFF RID: 19455 RVA: 0x001838CD File Offset: 0x00181ECD
		void IAddChild.AddText(string childText)
		{
			if (childText == null)
			{
				throw new ArgumentNullException("childText");
			}
			this.AddText(childText);
		}

		// Token: 0x06004C00 RID: 19456 RVA: 0x0017E7B0 File Offset: 0x0017CDB0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddText(string childText)
		{
			throw new InvalidOperationException(SR.Get("Animation_NoTextChildren"));
		}

		// Token: 0x06004C01 RID: 19457 RVA: 0x001838E4 File Offset: 0x00181EE4
		protected sealed override decimal GetCurrentValueCore(decimal defaultOriginValue, decimal defaultDestinationValue, AnimationClock animationClock)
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
			decimal num3;
			if (i == num)
			{
				num3 = this.GetResolvedKeyFrameValue(num2);
			}
			else if (value == this._sortedResolvedKeyFrames[i]._resolvedKeyTime)
			{
				num3 = this.GetResolvedKeyFrameValue(i);
			}
			else
			{
				decimal baseValue;
				double keyFrameProgress;
				if (i == 0)
				{
					if (this.IsAdditive)
					{
						baseValue = AnimatedTypeHelpers.GetZeroValueDecimal(defaultOriginValue);
					}
					else
					{
						baseValue = defaultOriginValue;
					}
					keyFrameProgress = value.TotalMilliseconds / this._sortedResolvedKeyFrames[0]._resolvedKeyTime.TotalMilliseconds;
				}
				else
				{
					int num4 = i - 1;
					TimeSpan resolvedKeyTime = this._sortedResolvedKeyFrames[num4]._resolvedKeyTime;
					baseValue = this.GetResolvedKeyFrameValue(num4);
					TimeSpan timeSpan = value - resolvedKeyTime;
					TimeSpan timeSpan2 = this._sortedResolvedKeyFrames[i]._resolvedKeyTime - resolvedKeyTime;
					keyFrameProgress = timeSpan.TotalMilliseconds / timeSpan2.TotalMilliseconds;
				}
				num3 = this.GetResolvedKeyFrame(i).InterpolateValue(baseValue, keyFrameProgress);
			}
			if (this.IsCumulative)
			{
				double num5 = (double)(animationClock.CurrentIteration - 1).Value;
				if (num5 > 0.0)
				{
					num3 = AnimatedTypeHelpers.AddDecimal(num3, AnimatedTypeHelpers.ScaleDecimal(this.GetResolvedKeyFrameValue(num2), num5));
				}
			}
			if (this.IsAdditive)
			{
				return AnimatedTypeHelpers.AddDecimal(defaultOriginValue, num3);
			}
			return num3;
		}

		// Token: 0x06004C02 RID: 19458 RVA: 0x00183AE1 File Offset: 0x001820E1
		protected sealed override Duration GetNaturalDurationCore(Clock clock)
		{
			return new Duration(this.LargestTimeSpanKeyTime);
		}

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x06004C03 RID: 19459 RVA: 0x00183AEE File Offset: 0x001820EE
		// (set) Token: 0x06004C04 RID: 19460 RVA: 0x00183AF6 File Offset: 0x001820F6
		IList IKeyFrameAnimation.KeyFrames
		{
			get
			{
				return this.KeyFrames;
			}
			set
			{
				this.KeyFrames = (DecimalKeyFrameCollection)value;
			}
		}

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x06004C05 RID: 19461 RVA: 0x00183B04 File Offset: 0x00182104
		// (set) Token: 0x06004C06 RID: 19462 RVA: 0x00183B5E File Offset: 0x0018215E
		public DecimalKeyFrameCollection KeyFrames
		{
			get
			{
				base.ReadPreamble();
				if (this._keyFrames == null)
				{
					if (base.IsFrozen)
					{
						this._keyFrames = DecimalKeyFrameCollection.Empty;
					}
					else
					{
						base.WritePreamble();
						this._keyFrames = new DecimalKeyFrameCollection();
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

		// Token: 0x06004C07 RID: 19463 RVA: 0x00183B97 File Offset: 0x00182197
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeKeyFrames()
		{
			base.ReadPreamble();
			return this._keyFrames != null && this._keyFrames.Count > 0;
		}

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x06004C08 RID: 19464 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06004C09 RID: 19465 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x06004C0A RID: 19466 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06004C0B RID: 19467 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x06004C0C RID: 19468 RVA: 0x00183BB7 File Offset: 0x001821B7
		private decimal GetResolvedKeyFrameValue(int resolvedKeyFrameIndex)
		{
			return this.GetResolvedKeyFrame(resolvedKeyFrameIndex).Value;
		}

		// Token: 0x06004C0D RID: 19469 RVA: 0x00183BC5 File Offset: 0x001821C5
		private DecimalKeyFrame GetResolvedKeyFrame(int resolvedKeyFrameIndex)
		{
			return this._keyFrames[this._sortedResolvedKeyFrames[resolvedKeyFrameIndex]._originalKeyFrameIndex];
		}

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x06004C0E RID: 19470 RVA: 0x00183BE4 File Offset: 0x001821E4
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

		// Token: 0x06004C0F RID: 19471 RVA: 0x00183C64 File Offset: 0x00182264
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
						DecimalAnimationUsingKeyFrames.KeyTimeBlock keyTimeBlock = default(DecimalAnimationUsingKeyFrames.KeyTimeBlock);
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
				DecimalAnimationUsingKeyFrames.KeyTimeBlock keyTimeBlock2 = (DecimalAnimationUsingKeyFrames.KeyTimeBlock)arrayList[j];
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

		// Token: 0x06004C10 RID: 19472 RVA: 0x00183F40 File Offset: 0x00182540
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
					decimal from = this._keyFrames[num - 1].Value;
					do
					{
						decimal value = this._keyFrames[num].Value;
						num4 += AnimatedTypeHelpers.GetSegmentLengthDecimal(from, value);
						list.Add(num4);
						from = value;
						num++;
					}
					while (num < num2 && this._keyFrames[num].KeyTime.Type == KeyTimeType.Paced);
					num4 += AnimatedTypeHelpers.GetSegmentLengthDecimal(from, this._keyFrames[num].Value);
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

		// Token: 0x04002E08 RID: 11784
		private DecimalKeyFrameCollection _keyFrames;

		// Token: 0x04002E09 RID: 11785
		private ResolvedKeyFrameEntry[] _sortedResolvedKeyFrames;

		// Token: 0x04002E0A RID: 11786
		private bool _areKeyTimesValid;

		// Token: 0x020007AF RID: 1967
		private struct KeyTimeBlock
		{
			// Token: 0x04002E0B RID: 11787
			public int BeginIndex;

			// Token: 0x04002E0C RID: 11788
			public int EndIndex;
		}
	}
}
