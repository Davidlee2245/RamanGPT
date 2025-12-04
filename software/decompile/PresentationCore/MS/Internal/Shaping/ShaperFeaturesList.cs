using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200019D RID: 413
	internal class ShaperFeaturesList
	{
		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x000BB811 File Offset: 0x000B9E11
		public int FeaturesCount
		{
			get
			{
				return (int)this._featuresCount;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x000BB819 File Offset: 0x000B9E19
		public Feature[] Features
		{
			get
			{
				return this._features;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x000BB811 File Offset: 0x000B9E11
		public int NextIx
		{
			get
			{
				return (int)this._featuresCount;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x000BB821 File Offset: 0x000B9E21
		public uint CurrentTag
		{
			get
			{
				if (this._featuresCount != 0)
				{
					return this._features[(int)(this._featuresCount - 1)].Tag;
				}
				return 0U;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060013C4 RID: 5060 RVA: 0x000BB811 File Offset: 0x000B9E11
		public int Length
		{
			get
			{
				return (int)this._featuresCount;
			}
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x000BB841 File Offset: 0x000B9E41
		public void SetFeatureParameter(ushort featureIx, uint paramValue)
		{
			Invariant.Assert(this._featuresCount > featureIx);
			this._features[(int)featureIx].Parameter = paramValue;
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x000BB860 File Offset: 0x000B9E60
		internal bool Initialize(ushort newSize)
		{
			if (this._features == null || (int)newSize > this._features.Length || newSize == 0)
			{
				Feature[] array = new Feature[(int)newSize];
				if (array != null)
				{
					this._features = array;
				}
			}
			this._featuresCount = 0;
			this._minimumAddCount = 3;
			return this._features != null;
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x000BB8AC File Offset: 0x000B9EAC
		internal bool Resize(ushort newSize, ushort keepCount)
		{
			this._featuresCount = keepCount;
			if (this._features != null && this._features.Length != 0 && keepCount > 0 && this._features.Length >= (int)keepCount)
			{
				ushort num = (ushort)this._features.Length;
				if (newSize < keepCount)
				{
					newSize = keepCount;
				}
				if (newSize > num)
				{
					if (newSize < num + this._minimumAddCount)
					{
						newSize = num + this._minimumAddCount;
					}
					Feature[] array = new Feature[(int)newSize];
					if (array == null)
					{
						return false;
					}
					for (int i = 0; i < (int)keepCount; i++)
					{
						array[i] = this._features[i];
					}
					this._features = array;
				}
				return true;
			}
			return this.Initialize(newSize);
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x000BB940 File Offset: 0x000B9F40
		internal void AddFeature(Feature feature)
		{
			if ((int)this._featuresCount == this._features.Length && !this.Resize(this._featuresCount + 1, this._featuresCount))
			{
				return;
			}
			this._features[(int)this._featuresCount] = feature;
			this._featuresCount += 1;
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x000BB994 File Offset: 0x000B9F94
		internal void AddFeature(ushort startIndex, ushort length, uint featureTag, uint parameter)
		{
			if ((int)this._featuresCount == this._features.Length && !this.Resize(this._featuresCount + 1, this._featuresCount))
			{
				return;
			}
			if (this._features[(int)this._featuresCount] != null)
			{
				this._features[(int)this._featuresCount].Tag = featureTag;
				this._features[(int)this._featuresCount].StartIndex = startIndex;
				this._features[(int)this._featuresCount].Length = length;
				this._features[(int)this._featuresCount].Parameter = parameter;
			}
			else
			{
				this._features[(int)this._featuresCount] = new Feature(startIndex, length, featureTag, parameter);
			}
			this._featuresCount += 1;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x000BBA50 File Offset: 0x000BA050
		internal void AddFeature(ushort charIx, uint featureTag)
		{
			if (featureTag == 1U)
			{
				return;
			}
			if (this._featuresCount <= 0)
			{
				if (featureTag != 0U)
				{
					this.AddFeature(charIx, 1, featureTag, 1U);
				}
				return;
			}
			ushort num = this._featuresCount - 1;
			if ((featureTag == 0U || featureTag == this._features[(int)num].Tag) && this._features[(int)num].StartIndex + this._features[(int)num].Length == charIx)
			{
				Feature feature = this._features[(int)num];
				feature.Length += 1;
				return;
			}
			this.AddFeature(charIx, 1, (featureTag == 0U) ? this._features[(int)num].Tag : featureTag, 1U);
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x000BBAE8 File Offset: 0x000BA0E8
		internal void UpdatePreviousShapedChar(uint featureTag)
		{
			if (featureTag <= 1U)
			{
				return;
			}
			if (this._featuresCount > 0)
			{
				ushort num = this._featuresCount - 1;
				if (this._features[(int)num].Tag != featureTag)
				{
					this._features[(int)num].Tag = featureTag;
				}
			}
		}

		// Token: 0x04000D84 RID: 3460
		private ushort _minimumAddCount;

		// Token: 0x04000D85 RID: 3461
		private ushort _featuresCount;

		// Token: 0x04000D86 RID: 3462
		private Feature[] _features;
	}
}
