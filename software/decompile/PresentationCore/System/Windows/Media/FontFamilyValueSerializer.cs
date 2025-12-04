using System;
using System.Windows.Markup;

namespace System.Windows.Media
{
	// Token: 0x0200063E RID: 1598
	public class FontFamilyValueSerializer : ValueSerializer
	{
		// Token: 0x06003F92 RID: 16274 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06003F93 RID: 16275 RVA: 0x0015F6D0 File Offset: 0x0015DCD0
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw base.GetConvertFromException(value);
			}
			return new FontFamily(value);
		}

		// Token: 0x06003F94 RID: 16276 RVA: 0x0015F6E8 File Offset: 0x0015DCE8
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			FontFamily fontFamily = value as FontFamily;
			return fontFamily != null && fontFamily.Source != null && fontFamily.Source.Length != 0;
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x0015F718 File Offset: 0x0015DD18
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			FontFamily fontFamily = value as FontFamily;
			if (fontFamily == null || fontFamily.Source == null)
			{
				throw base.GetConvertToException(value, typeof(string));
			}
			return fontFamily.Source;
		}
	}
}
