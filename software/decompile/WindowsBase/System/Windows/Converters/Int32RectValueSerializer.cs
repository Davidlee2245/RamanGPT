using System;
using System.Windows.Markup;

namespace System.Windows.Converters
{
	// Token: 0x020001A3 RID: 419
	public class Int32RectValueSerializer : ValueSerializer
	{
		// Token: 0x06001051 RID: 4177 RVA: 0x0002537C File Offset: 0x0002397C
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0005B854 File Offset: 0x00059E54
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Int32Rect;
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0005B861 File Offset: 0x00059E61
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Int32Rect.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0005B87C File Offset: 0x00059E7C
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Int32Rect)
			{
				return ((Int32Rect)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
