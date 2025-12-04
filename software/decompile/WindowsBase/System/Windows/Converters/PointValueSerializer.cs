using System;
using System.Windows.Markup;

namespace System.Windows.Converters
{
	// Token: 0x020001A4 RID: 420
	public class PointValueSerializer : ValueSerializer
	{
		// Token: 0x06001056 RID: 4182 RVA: 0x0002537C File Offset: 0x0002397C
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x0005B8AE File Offset: 0x00059EAE
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Point;
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0005B8BB File Offset: 0x00059EBB
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Point.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0005B8D4 File Offset: 0x00059ED4
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Point)
			{
				return ((Point)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
