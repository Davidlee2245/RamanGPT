using System;
using System.ComponentModel;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x0200013E RID: 318
	[Localizability(LocalizationCategory.None)]
	[TypeConverter(typeof(FontStretchConverter))]
	public struct FontStretch : IFormattable
	{
		// Token: 0x0600107B RID: 4219 RVA: 0x000B0593 File Offset: 0x000AEB93
		internal FontStretch(int stretch)
		{
			this._stretch = stretch - 5;
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x000B059E File Offset: 0x000AEB9E
		public static FontStretch FromOpenTypeStretch(int stretchValue)
		{
			if (stretchValue < 1 || stretchValue > 9)
			{
				throw new ArgumentOutOfRangeException("stretchValue", SR.Get("ParameterMustBeBetween", new object[]
				{
					1,
					9
				}));
			}
			return new FontStretch(stretchValue);
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x000B05DD File Offset: 0x000AEBDD
		public int ToOpenTypeStretch()
		{
			return this.RealStretch;
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x000B05E5 File Offset: 0x000AEBE5
		public static int Compare(FontStretch left, FontStretch right)
		{
			return left._stretch - right._stretch;
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x000B05F4 File Offset: 0x000AEBF4
		public static bool operator <(FontStretch left, FontStretch right)
		{
			return FontStretch.Compare(left, right) < 0;
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x000B0600 File Offset: 0x000AEC00
		public static bool operator <=(FontStretch left, FontStretch right)
		{
			return FontStretch.Compare(left, right) <= 0;
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x000B060F File Offset: 0x000AEC0F
		public static bool operator >(FontStretch left, FontStretch right)
		{
			return FontStretch.Compare(left, right) > 0;
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x000B061B File Offset: 0x000AEC1B
		public static bool operator >=(FontStretch left, FontStretch right)
		{
			return FontStretch.Compare(left, right) >= 0;
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x000B062A File Offset: 0x000AEC2A
		public static bool operator ==(FontStretch left, FontStretch right)
		{
			return FontStretch.Compare(left, right) == 0;
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x000B0636 File Offset: 0x000AEC36
		public static bool operator !=(FontStretch left, FontStretch right)
		{
			return !(left == right);
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x000B0642 File Offset: 0x000AEC42
		public bool Equals(FontStretch obj)
		{
			return this == obj;
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x000B0650 File Offset: 0x000AEC50
		public override bool Equals(object obj)
		{
			return obj is FontStretch && this == (FontStretch)obj;
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x000B05DD File Offset: 0x000AEBDD
		public override int GetHashCode()
		{
			return this.RealStretch;
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x000B066D File Offset: 0x000AEC6D
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x000B0677 File Offset: 0x000AEC77
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x000B0684 File Offset: 0x000AEC84
		private string ConvertToString(string format, IFormatProvider provider)
		{
			string result;
			if (!FontStretches.FontStretchToString(this.RealStretch, out result))
			{
				Invariant.Assert(false);
			}
			return result;
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x000B06A7 File Offset: 0x000AECA7
		private int RealStretch
		{
			get
			{
				return this._stretch + 5;
			}
		}

		// Token: 0x04000B86 RID: 2950
		private int _stretch;
	}
}
