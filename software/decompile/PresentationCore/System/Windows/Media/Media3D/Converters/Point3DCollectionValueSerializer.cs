using System;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D.Converters
{
	// Token: 0x0200074A RID: 1866
	public class Point3DCollectionValueSerializer : ValueSerializer
	{
		// Token: 0x06004844 RID: 18500 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06004845 RID: 18501 RVA: 0x0017832A File Offset: 0x0017692A
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Point3DCollection;
		}

		// Token: 0x06004846 RID: 18502 RVA: 0x00178337 File Offset: 0x00176937
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Point3DCollection.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06004847 RID: 18503 RVA: 0x0017834B File Offset: 0x0017694B
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Point3DCollection)
			{
				return ((Point3DCollection)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
