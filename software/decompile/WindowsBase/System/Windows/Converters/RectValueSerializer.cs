using System;
using System.Windows.Markup;

namespace System.Windows.Converters
{
	// Token: 0x020001A5 RID: 421
	public class RectValueSerializer : ValueSerializer
	{
		// Token: 0x0600105B RID: 4187 RVA: 0x0002537C File Offset: 0x0002397C
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x0005B906 File Offset: 0x00059F06
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Rect;
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x0005B913 File Offset: 0x00059F13
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Rect.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x0005B92C File Offset: 0x00059F2C
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Rect)
			{
				return ((Rect)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
