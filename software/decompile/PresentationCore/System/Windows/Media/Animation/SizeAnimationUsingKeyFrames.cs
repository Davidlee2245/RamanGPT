using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000832 RID: 2098
	[ContentProperty("KeyFrames")]
	public class SizeAnimationUsingKeyFrames : SizeAnimationBase, IKeyFrameAnimation, IAddChild
	{
		// Token: 0x0600524A RID: 21066 RVA: 0x0019567D File Offset: 0x00193C7D
		public SizeAnimationUsingKeyFrames()
		{
			this._areKeyTimesValid = true;
		}

		// Token: 0x0600524B RID: 21067 RVA: 0x0019568C File Offset: 0x00193C8C
		public new SizeAnimationUsingKeyFrames Clone()
		{
			return (SizeAnimationUsingKeyFrames)base.Clone();
		}

		// Token: 0x0600524C RID: 21068 RVA: 0x00195699 File Offset: 0x00193C99
		public new SizeAnimationUsingKeyFrames CloneCurrentValue()
		{
			return (SizeAnimationUsingKeyFrames)base.CloneCurrentValue();
		}

		// Token: 0x0600524D RID: 21069 RVA: 0x001956A6 File Offset: 0x00193CA6
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking) & Freezable.Freeze(this._keyFrames, isChecking);
			if (flag & !this._areKeyTimesValid)
			{
				this.ResolveKeyTimes();
			}
			return flag;
		}

		// Token: 0x0600524E RID: 21070 RVA: 0x001956CF File Offset: 0x00193CCF
		protected override void OnChanged()
		{
			this._areKeyTimesValid = false;
			base.OnChanged();
		}

		// Token: 0x0600524F RID: 21071 RVA: 0x001956DE File Offset: 0x00193CDE
		protected override Freezable CreateInstanceCore()
		{
			return new SizeAnimationUsingKeyFrames();
		}

		// Token: 0x06005250 RID: 21072 RVA: 0x001956E8 File Offset: 0x00193CE8
		protected override void CloneCore(Freezable sourceFreezable)
		{
			SizeAnimationUsingKeyFrames sourceAnimation = (SizeAnimationUsingKeyFrames)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceAnimation, false);
		}

		// Token: 0x06005251 RID: 21073 RVA: 0x0019570C File Offset: 0x00193D0C
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			SizeAnimationUsingKeyFrames sourceAnimation = (SizeAnimationUsingKeyFrames)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceAnimation, true);
		}

		// Token: 0x06005252 RID: 21074 RVA: 0x00195730 File Offset: 0x00193D30
		protected override void GetAsFrozenCore(Freezable source)
		{
			SizeAnimationUsingKeyFrames sourceAnimation = (SizeAnimationUsingKeyFrames)source;
			base.GetAsFrozenCore(source);
			this.CopyCommon(sourceAnimation, false);
		}

		// Token: 0x06005253 RID: 21075 RVA: 0x00195754 File Offset: 0x00193D54
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			SizeAnimationUsingKeyFrames sourceAnimation = (SizeAnimationUsingKeyFrames)source;
			base.GetCurrentValueAsFrozenCore(source);
			this.CopyCommon(sourceAnimation, true);
		}

		// Token: 0x06005254 RID: 21076 RVA: 0x00195778 File Offset: 0x00193D78
		private void CopyCommon(SizeAnimationUsingKeyFrames sourceAnimation, bool isCurrentValueClone)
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
					this._keyFrames = (SizeKeyFrameCollection)sourceAnimation._keyFrames.CloneCurrentValue();
				}
				else
				{
					this._keyFrames = sourceAnimation._keyFrames.Clone();
				}
				base.OnFreezablePropertyChanged(null, this._keyFrames);
			}
		}

		// Token: 0x06005255 RID: 21077 RVA: 0x001957F8 File Offset: 0x00193DF8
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

		// Token: 0x06005256 RID: 21078 RVA: 0x0019581C File Offset: 0x00193E1C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddChild(object child)
		{
			SizeKeyFrame sizeKeyFrame = child as SizeKeyFrame;
			if (sizeKeyFrame != null)
			{
				this.KeyFrames.Add(sizeKeyFrame);
				return;
			}
			throw new ArgumentException(SR.Get("Animation_ChildMustBeKeyFrame"), "child");
		}

		// Token: 0x06005257 RID: 21079 RVA: 0x00195855 File Offset: 0x00193E55
		void IAddChild.AddText(string childText)
		{
			if (childText == null)
			{
				throw new ArgumentNullException("childText");
			}
			this.AddText(childText);
		}

		// Token: 0x06005258 RID: 21080 RVA: 0x0017E7B0 File Offset: 0x0017CDB0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddText(string childText)
		{
			throw new InvalidOperationException(SR.Get("Animation_NoTextChildren"));
		}

		// Token: 0x06005259 RID: 21081 RVA: 0x0019586C File Offset: 0x00193E6C
		protected sealed override Size GetCurrentValueCore(Size defaultOriginValue, Size defaultDestinationValue, AnimationClock animationClock)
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
			Size size;
			if (i == num)
			{
				size = this.GetResolvedKeyFrameValue(num2);
			}
			else if (value == this._sortedResolvedKeyFrames[i]._resolvedKeyTime)
			{
				size = this.GetResolvedKeyFrameValue(i);
			}
			else
			{
				Size baseValue;
				double keyFrameProgress;
				if (i == 0)
				{
					if (this.IsAdditive)
					{
						baseValue = AnimatedTypeHelpers.GetZeroValueSize(defaultOriginValue);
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
				size = this.GetResolvedKeyFrame(i).InterpolateValue(baseValue, keyFrameProgress);
			}
			if (this.IsCumulative)
			{
				double num4 = (double)(animationClock.CurrentIteration - 1).Value;
				if (num4 > 0.0)
				{
					size = AnimatedTypeHelpers.AddSize(size, AnimatedTypeHelpers.ScaleSize(this.GetResolvedKeyFrameValue(num2), num4));
				}
			}
			if (this.IsAdditive)
			{
				return AnimatedTypeHelpers.AddSize(defaultOriginValue, size);
			}
			return size;
		}

		// Token: 0x0600525A RID: 21082 RVA: 0x00195A69 File Offset: 0x00194069
		protected sealed override Duration GetNaturalDurationCore(Clock clock)
		{
			return new Duration(this.LargestTimeSpanKeyTime);
		}

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x0600525B RID: 21083 RVA: 0x00195A76 File Offset: 0x00194076
		// (set) Token: 0x0600525C RID: 21084 RVA: 0x00195A7E File Offset: 0x0019407E
		IList IKeyFrameAnimation.KeyFrames
		{
			get
			{
				return this.KeyFrames;
			}
			set
			{
				this.KeyFrames = (SizeKeyFrameCollection)value;
			}
		}

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x0600525D RID: 21085 RVA: 0x00195A8C File Offset: 0x0019408C
		// (set) Token: 0x0600525E RID: 21086 RVA: 0x00195AE6 File Offset: 0x001940E6
		public SizeKeyFrameCollection KeyFrames
		{
			get
			{
				base.ReadPreamble();
				if (this._keyFrames == null)
				{
					if (base.IsFrozen)
					{
						this._keyFrames = SizeKeyFrameCollection.Empty;
					}
					else
					{
						base.WritePreamble();
						this._keyFrames = new SizeKeyFrameCollection();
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

		// Token: 0x0600525F RID: 21087 RVA: 0x00195B1F File Offset: 0x0019411F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeKeyFrames()
		{
			base.ReadPreamble();
			return this._keyFrames != null && this._keyFrames.Count > 0;
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06005260 RID: 21088 RVA: 0x0017C9AC File Offset: 0x0017AFAC
		// (set) Token: 0x06005261 RID: 21089 RVA: 0x0017DD9A File Offset: 0x0017C39A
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

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06005262 RID: 21090 RVA: 0x0017C9CC File Offset: 0x0017AFCC
		// (set) Token: 0x06005263 RID: 21091 RVA: 0x0017DDAD File Offset: 0x0017C3AD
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

		// Token: 0x06005264 RID: 21092 RVA: 0x00195B3F File Offset: 0x0019413F
		private Size GetResolvedKeyFrameValue(int resolvedKeyFrameIndex)
		{
			return this.GetResolvedKeyFrame(resolvedKeyFrameIndex).Value;
		}

		// Token: 0x06005265 RID: 21093 RVA: 0x00195B4D File Offset: 0x0019414D
		private SizeKeyFrame GetResolvedKeyFrame(int resolvedKeyFrameIndex)
		{
			return this._keyFrames[this._sortedResolvedKeyFrames[resolvedKeyFrameIndex]._originalKeyFrameIndex];
		}

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06005266 RID: 21094 RVA: 0x00195B6C File Offset: 0x0019416C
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

		// Token: 0x06005267 RID: 21095 RVA: 0x00195BEC File Offset: 0x001941EC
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
						SizeAnimationUsingKeyFrames.KeyTimeBlock keyTimeBlock = default(SizeAnimationUsingKeyFrames.KeyTimeBlock);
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
				SizeAnimationUsingKeyFrames.KeyTimeBlock keyTimeBlock2 = (SizeAnimationUsingKeyFrames.KeyTimeBlock)arrayList[j];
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

		// Token: 0x06005268 RID: 21096 RVA: 0x00195EC8 File Offset: 0x001944C8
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
					Size from = this._keyFrames[num - 1].Value;
					do
					{
						Size value = this._keyFrames[num].Value;
						num4 += AnimatedTypeHelpers.GetSegmentLengthSize(from, value);
						list.Add(num4);
						from = value;
						num++;
					}
					while (num < num2 && this._keyFrames[num].KeyTime.Type == KeyTimeType.Paced);
					num4 += AnimatedTypeHelpers.GetSegmentLengthSize(from, this._keyFrames[num].Value);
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

		// Token: 0x04002EED RID: 12013
		private SizeKeyFrameCollection _keyFrames;

		// Token: 0x04002EEE RID: 12014
		private ResolvedKeyFrameEntry[] _sortedResolvedKeyFrames;

		// Token: 0x04002EEF RID: 12015
		private bool _areKeyTimesValid;

		// Token: 0x02000833 RID: 2099
		private struct KeyTimeBlock
		{
			// Token: 0x04002EF0 RID: 12016
			public int BeginIndex;

			// Token: 0x04002EF1 RID: 12017
			public int EndIndex;
		}
	}
}
