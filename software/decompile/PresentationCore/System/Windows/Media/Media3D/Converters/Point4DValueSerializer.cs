using System;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D.Converters
{
	// Token: 0x0200074C RID: 1868
	public class Point4DValueSerializer : ValueSerializer
	{
		// Token: 0x0600484E RID: 18510 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x0600484F RID: 18511 RVA: 0x001783CA File Offset: 0x001769CA
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Point4D;
		}

		// Token: 0x06004850 RID: 18512 RVA: 0x001783D7 File Offset: 0x001769D7
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Point4D.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06004851 RID: 18513 RVA: 0x001783F0 File Offset: 0x001769F0
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Point4D)
			{
				return ((Point4D)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
