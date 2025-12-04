using System;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D.Converters
{
	// Token: 0x0200074B RID: 1867
	public class Point3DValueSerializer : ValueSerializer
	{
		// Token: 0x06004849 RID: 18505 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x0600484A RID: 18506 RVA: 0x0017836F File Offset: 0x0017696F
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Point3D;
		}

		// Token: 0x0600484B RID: 18507 RVA: 0x0017837C File Offset: 0x0017697C
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Point3D.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600484C RID: 18508 RVA: 0x00178398 File Offset: 0x00176998
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Point3D)
			{
				return ((Point3D)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
