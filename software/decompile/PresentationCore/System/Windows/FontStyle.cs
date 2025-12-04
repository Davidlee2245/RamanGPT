using System;
using System.ComponentModel;

namespace System.Windows
{
	// Token: 0x0200013C RID: 316
	[Localizability(LocalizationCategory.None)]
	[TypeConverter(typeof(FontStyleConverter))]
	public struct FontStyle : IFormattable
	{
		// Token: 0x06001060 RID: 4192 RVA: 0x000B03C3 File Offset: 0x000AE9C3
		internal FontStyle(int style)
		{
			this._style = style;
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x000B03CC File Offset: 0x000AE9CC
		public static bool operator ==(FontStyle left, FontStyle right)
		{
			return left._style == right._style;
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x000B03DC File Offset: 0x000AE9DC
		public static bool operator !=(FontStyle left, FontStyle right)
		{
			return !(left == right);
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x000B03E8 File Offset: 0x000AE9E8
		public bool Equals(FontStyle obj)
		{
			return this == obj;
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x000B03F6 File Offset: 0x000AE9F6
		public override bool Equals(object obj)
		{
			return obj is FontStyle && this == (FontStyle)obj;
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x000B0413 File Offset: 0x000AEA13
		public override int GetHashCode()
		{
			return this._style;
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x000B041B File Offset: 0x000AEA1B
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x000B0425 File Offset: 0x000AEA25
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x000B0413 File Offset: 0x000AEA13
		internal int GetStyleForInternalConstruction()
		{
			return this._style;
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x000B042F File Offset: 0x000AEA2F
		private string ConvertToString(string format, IFormatProvider provider)
		{
			if (this._style == 0)
			{
				return "Normal";
			}
			if (this._style == 1)
			{
				return "Oblique";
			}
			return "Italic";
		}

		// Token: 0x04000B84 RID: 2948
		private int _style;
	}
}
