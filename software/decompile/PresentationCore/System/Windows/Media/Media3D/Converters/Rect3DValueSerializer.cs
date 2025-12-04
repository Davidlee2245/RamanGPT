using System;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D.Converters
{
	// Token: 0x0200074E RID: 1870
	public class Rect3DValueSerializer : ValueSerializer
	{
		// Token: 0x06004858 RID: 18520 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06004859 RID: 18521 RVA: 0x0017847A File Offset: 0x00176A7A
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Rect3D;
		}

		// Token: 0x0600485A RID: 18522 RVA: 0x00178487 File Offset: 0x00176A87
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Rect3D.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600485B RID: 18523 RVA: 0x001784A0 File Offset: 0x00176AA0
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Rect3D)
			{
				return ((Rect3D)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
