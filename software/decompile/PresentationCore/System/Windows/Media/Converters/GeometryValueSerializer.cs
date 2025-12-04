using System;
using System.Windows.Markup;

namespace System.Windows.Media.Converters
{
	// Token: 0x02000860 RID: 2144
	public class GeometryValueSerializer : ValueSerializer
	{
		// Token: 0x0600543D RID: 21565 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x0600543E RID: 21566 RVA: 0x0019B33F File Offset: 0x0019993F
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Geometry && ((Geometry)value).CanSerializeToString();
		}

		// Token: 0x0600543F RID: 21567 RVA: 0x0019B356 File Offset: 0x00199956
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Geometry.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06005440 RID: 21568 RVA: 0x0019B36C File Offset: 0x0019996C
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (!(value is Geometry))
			{
				return base.ConvertToString(value, context);
			}
			Geometry geometry = (Geometry)value;
			if (!geometry.CanSerializeToString())
			{
				return base.ConvertToString(value, context);
			}
			return geometry.ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
		}
	}
}
