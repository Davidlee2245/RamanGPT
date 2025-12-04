using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Markup;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000808 RID: 2056
	[ContentProperty("KeyFrames")]
	public class MatrixAnimationUsingKeyFrames : MatrixAnimationBase, IKeyFrameAnimation, IAddChild
	{
		// Token: 0x06004F9F RID: 20383 RVA: 0x0018BE23 File Offset: 0x0018A423
		public MatrixAnimationUsingKeyFrames()
		{
			this._areKeyTimesValid = true;
		}

		// Token: 0x06004FA0 RID: 20384 RVA: 0x0018BE32 File Offset: 0x0018A432
		public new MatrixAnimationUsingKeyFrames Clone()
		{
			return (MatrixAnimationUsingKeyFrames)base.Clone();
		}

		// Token: 0x06004FA1 RID: 20385 RVA: 0x0018BE3F File Offset: 0x0018A43F
		public new MatrixAnimationUsingKeyFrames CloneCurrentValue()
		{
			return (MatrixAnimationUsingKeyFrames)base.CloneCurrentValue();
		}

		// Token: 0x06004FA2 RID: 20386 RVA: 0x0018BE4C File Offset: 0x0018A44C
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking) & Freezable.Freeze(this._keyFrames, isChecking);
			if (flag & !this._areKeyTimesValid)
			{
				this.ResolveKeyTimes();
			}
			return flag;
		}

		// Token: 0x06004FA3 RID: 20387 RVA: 0x0018BE75 File Offset: 0x0018A475
		protected override void OnChanged()
		{
			this._areKeyTimesValid = false;
			base.OnChanged();
		}

		// Token: 0x06004FA4 RID: 20388 RVA: 0x0018BE84 File Offset: 0x0018A484
		protected override Freezable CreateInstanceCore()
		{
			return new MatrixAnimationUsingKeyFrames();
		}

		// Token: 0x06004FA5 RID: 20389 RVA: 0x0018BE8C File Offset: 0x0018A48C
		protected override void CloneCore(Freezable sourceFreezable)
		{
			MatrixAnimationUsingKeyFrames sourceAnimation = (MatrixAnimationUsingKeyFrames)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CopyCommon(sourceAnimation, false);
		}

		// Token: 0x06004FA6 RID: 20390 RVA: 0x0018BEB0 File Offset: 0x0018A4B0
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			MatrixAnimationUsingKeyFrames sourceAnimation = (MatrixAnimationUsingKeyFrames)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CopyCommon(sourceAnimation, true);
		}

		// Token: 0x06004FA7 RID: 20391 RVA: 0x0018BED4 File Offset: 0x0018A4D4
		protected override void GetAsFrozenCore(Freezable source)
		{
			MatrixAnimationUsingKeyFrames sourceAnimation = (MatrixAnimationUsingKeyFrames)source;
			base.GetAsFrozenCore(source);
			this.CopyCommon(sourceAnimation, false);
		}

		// Token: 0x06004FA8 RID: 20392 RVA: 0x0018BEF8 File Offset: 0x0018A4F8
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			MatrixAnimationUsingKeyFrames sourceAnimation = (MatrixAnimationUsingKeyFrames)source;
			base.GetCurrentValueAsFrozenCore(source);
			this.CopyCommon(sourceAnimation, true);
		}

		// Token: 0x06004FA9 RID: 20393 RVA: 0x0018BF1C File Offset: 0x0018A51C
		private void CopyCommon(MatrixAnimationUsingKeyFrames sourceAnimation, bool isCurrentValueClone)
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
					this._keyFrames = (MatrixKeyFrameCollection)sourceAnimation._keyFrames.CloneCurrentValue();
				}
				else
				{
					this._keyFrames = sourceAnimation._keyFrames.Clone();
				}
				base.OnFreezablePropertyChanged(null, this._keyFrames);
			}
		}

		// Token: 0x06004FAA RID: 20394 RVA: 0x0018BF9C File Offset: 0x0018A59C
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

		// Token: 0x06004FAB RID: 20395 RVA: 0x0018BFC0 File Offset: 0x0018A5C0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddChild(object child)
		{
			MatrixKeyFrame matrixKeyFrame = child as MatrixKeyFrame;
			if (matrixKeyFrame != null)
			{
				this.KeyFrames.Add(matrixKeyFrame);
				return;
			}
			throw new ArgumentException(SR.Get("Animation_ChildMustBeKeyFrame"), "child");
		}

		// Token: 0x06004FAC RID: 20396 RVA: 0x0018BFF9 File Offset: 0x0018A5F9
		void IAddChild.AddText(string childText)
		{
			if (childText == null)
			{
				throw new ArgumentNullException("childText");
			}
			this.AddText(childText);
		}

		// Token: 0x06004FAD RID: 20397 RVA: 0x0017E7B0 File Offset: 0x0017CDB0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AddText(string childText)
		{
			throw new InvalidOperationException(SR.Get("Animation_NoTextChildren"));
		}

		// Token: 0x06004FAE RID: 20398 RVA: 0x0018C010 File Offset: 0x0018A610
		protected sealed override Matrix GetCurrentValueCore(Matrix defaultOriginValue, Matrix defaultDestinationValue, AnimationClock animationClock)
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
			Matrix result;
			if (i == num)
			{
				result = this.GetResolvedKeyFrameValue(num2);
			}
			else if (value == this._sortedResolvedKeyFrames[i]._resolvedKeyTime)
			{
				result = this.GetResolvedKeyFrameValue(i);
			}
			else
			{
				Matrix baseValue;
				double keyFrameProgress;
				if (i == 0)
				{
					baseValue = defaultOriginValue;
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
				result = this.GetResolvedKeyFrame(i).InterpolateValue(baseValue, keyFrameProgress);
			}
			return result;
		}

		// Token: 0x06004FAF RID: 20399 RVA: 0x0018C18A File Offset: 0x0018A78A
		protected sealed override Duration GetNaturalDurationCore(Clock clock)
		{
			return new Duration(this.LargestTimeSpanKeyTime);
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x06004FB0 RID: 20400 RVA: 0x0018C197 File Offset: 0x0018A797
		// (set) Token: 0x06004FB1 RID: 20401 RVA: 0x0018C19F File Offset: 0x0018A79F
		IList IKeyFrameAnimation.KeyFrames
		{
			get
			{
				return this.KeyFrames;
			}
			set
			{
				this.KeyFrames = (MatrixKeyFrameCollection)value;
			}
		}

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06004FB2 RID: 20402 RVA: 0x0018C1B0 File Offset: 0x0018A7B0
		// (set) Token: 0x06004FB3 RID: 20403 RVA: 0x0018C20A File Offset: 0x0018A80A
		public MatrixKeyFrameCollection KeyFrames
		{
			get
			{
				base.ReadPreamble();
				if (this._keyFrames == null)
				{
					if (base.IsFrozen)
					{
						this._keyFrames = MatrixKeyFrameCollection.Empty;
					}
					else
					{
						base.WritePreamble();
						this._keyFrames = new MatrixKeyFrameCollection();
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

		// Token: 0x06004FB4 RID: 20404 RVA: 0x0018C243 File Offset: 0x0018A843
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeKeyFrames()
		{
			base.ReadPreamble();
			return this._keyFrames != null && this._keyFrames.Count > 0;
		}

		// Token: 0x06004FB5 RID: 20405 RVA: 0x0018C263 File Offset: 0x0018A863
		private Matrix GetResolvedKeyFrameValue(int resolvedKeyFrameIndex)
		{
			return this.GetResolvedKeyFrame(resolvedKeyFrameIndex).Value;
		}

		// Token: 0x06004FB6 RID: 20406 RVA: 0x0018C271 File Offset: 0x0018A871
		private MatrixKeyFrame GetResolvedKeyFrame(int resolvedKeyFrameIndex)
		{
			return this._keyFrames[this._sortedResolvedKeyFrames[resolvedKeyFrameIndex]._originalKeyFrameIndex];
		}

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x06004FB7 RID: 20407 RVA: 0x0018C290 File Offset: 0x0018A890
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

		// Token: 0x06004FB8 RID: 20408 RVA: 0x0018C310 File Offset: 0x0018A910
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
						MatrixAnimationUsingKeyFrames.KeyTimeBlock keyTimeBlock = default(MatrixAnimationUsingKeyFrames.KeyTimeBlock);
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
				MatrixAnimationUsingKeyFrames.KeyTimeBlock keyTimeBlock2 = (MatrixAnimationUsingKeyFrames.KeyTimeBlock)arrayList[j];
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

		// Token: 0x06004FB9 RID: 20409 RVA: 0x0018C5EC File Offset: 0x0018ABEC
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
					Matrix from = this._keyFrames[num - 1].Value;
					do
					{
						Matrix value = this._keyFrames[num].Value;
						num4 += AnimatedTypeHelpers.GetSegmentLengthMatrix(from, value);
						list.Add(num4);
						from = value;
						num++;
					}
					while (num < num2 && this._keyFrames[num].KeyTime.Type == KeyTimeType.Paced);
					num4 += AnimatedTypeHelpers.GetSegmentLengthMatrix(from, this._keyFrames[num].Value);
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

		// Token: 0x04002E79 RID: 11897
		private MatrixKeyFrameCollection _keyFrames;

		// Token: 0x04002E7A RID: 11898
		private ResolvedKeyFrameEntry[] _sortedResolvedKeyFrames;

		// Token: 0x04002E7B RID: 11899
		private bool _areKeyTimesValid;

		// Token: 0x02000809 RID: 2057
		private struct KeyTimeBlock
		{
			// Token: 0x04002E7C RID: 11900
			public int BeginIndex;

			// Token: 0x04002E7D RID: 11901
			public int EndIndex;
		}
	}
}
