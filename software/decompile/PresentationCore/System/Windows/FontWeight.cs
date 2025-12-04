using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x0200013D RID: 317
	[Localizability(LocalizationCategory.None)]
	[TypeConverter(typeof(FontWeightConverter))]
	public struct FontWeight : IFormattable
	{
		// Token: 0x0600106A RID: 4202 RVA: 0x000B0453 File Offset: 0x000AEA53
		internal FontWeight(int weight)
		{
			this._weight = weight - 400;
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x000B0464 File Offset: 0x000AEA64
		public static FontWeight FromOpenTypeWeight(int weightValue)
		{
			if (weightValue < 1 || weightValue > 999)
			{
				throw new ArgumentOutOfRangeException("weightValue", SR.Get("ParameterMustBeBetween", new object[]
				{
					1,
					999
				}));
			}
			return new FontWeight(weightValue);
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x000B04B4 File Offset: 0x000AEAB4
		public int ToOpenTypeWeight()
		{
			return this.RealWeight;
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x000B04BC File Offset: 0x000AEABC
		public static int Compare(FontWeight left, FontWeight right)
		{
			return left._weight - right._weight;
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x000B04CB File Offset: 0x000AEACB
		public static bool operator <(FontWeight left, FontWeight right)
		{
			return FontWeight.Compare(left, right) < 0;
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x000B04D7 File Offset: 0x000AEAD7
		public static bool operator <=(FontWeight left, FontWeight right)
		{
			return FontWeight.Compare(left, right) <= 0;
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x000B04E6 File Offset: 0x000AEAE6
		public static bool operator >(FontWeight left, FontWeight right)
		{
			return FontWeight.Compare(left, right) > 0;
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x000B04F2 File Offset: 0x000AEAF2
		public static bool operator >=(FontWeight left, FontWeight right)
		{
			return FontWeight.Compare(left, right) >= 0;
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x000B0501 File Offset: 0x000AEB01
		public static bool operator ==(FontWeight left, FontWeight right)
		{
			return FontWeight.Compare(left, right) == 0;
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x000B050D File Offset: 0x000AEB0D
		public static bool operator !=(FontWeight left, FontWeight right)
		{
			return !(left == right);
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x000B0519 File Offset: 0x000AEB19
		public bool Equals(FontWeight obj)
		{
			return this == obj;
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x000B0527 File Offset: 0x000AEB27
		public override bool Equals(object obj)
		{
			return obj is FontWeight && this == (FontWeight)obj;
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x000B04B4 File Offset: 0x000AEAB4
		public override int GetHashCode()
		{
			return this.RealWeight;
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x000B0544 File Offset: 0x000AEB44
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x000B054E File Offset: 0x000AEB4E
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x000B0558 File Offset: 0x000AEB58
		private string ConvertToString(string format, IFormatProvider provider)
		{
			string result;
			if (!FontWeights.FontWeightToString(this.RealWeight, out result))
			{
				return this.RealWeight.ToString(provider);
			}
			return result;
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x000B0585 File Offset: 0x000AEB85
		private int RealWeight
		{
			get
			{
				return this._weight + 400;
			}
		}

		// Token: 0x04000B85 RID: 2949
		private int _weight;
	}
}
