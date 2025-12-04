using System;

namespace System.Windows
{
	// Token: 0x0200014A RID: 330
	public static class FontStyles
	{
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x000B289F File Offset: 0x000B0E9F
		public static FontStyle Normal
		{
			get
			{
				return new FontStyle(0);
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x000B28A7 File Offset: 0x000B0EA7
		public static FontStyle Oblique
		{
			get
			{
				return new FontStyle(1);
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06001156 RID: 4438 RVA: 0x000B28AF File Offset: 0x000B0EAF
		public static FontStyle Italic
		{
			get
			{
				return new FontStyle(2);
			}
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x000B28B8 File Offset: 0x000B0EB8
		internal static bool FontStyleStringToKnownStyle(string s, IFormatProvider provider, ref FontStyle fontStyle)
		{
			if (s.Equals("Normal", StringComparison.OrdinalIgnoreCase))
			{
				fontStyle = FontStyles.Normal;
				return true;
			}
			if (s.Equals("Italic", StringComparison.OrdinalIgnoreCase))
			{
				fontStyle = FontStyles.Italic;
				return true;
			}
			if (s.Equals("Oblique", StringComparison.OrdinalIgnoreCase))
			{
				fontStyle = FontStyles.Oblique;
				return true;
			}
			return false;
		}
	}
}
