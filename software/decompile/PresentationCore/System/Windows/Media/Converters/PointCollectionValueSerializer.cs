using System;
using System.Windows.Markup;

namespace System.Windows.Media.Converters
{
	// Token: 0x02000863 RID: 2147
	public class PointCollectionValueSerializer : ValueSerializer
	{
		// Token: 0x0600544C RID: 21580 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x0600544D RID: 21581 RVA: 0x0019B462 File Offset: 0x00199A62
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is PointCollection;
		}

		// Token: 0x0600544E RID: 21582 RVA: 0x0019B46F File Offset: 0x00199A6F
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return PointCollection.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600544F RID: 21583 RVA: 0x0019B483 File Offset: 0x00199A83
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is PointCollection)
			{
				return ((PointCollection)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
