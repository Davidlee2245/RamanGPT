using System;
using System.Windows.Markup;

namespace System.Windows.Media.Converters
{
	// Token: 0x02000861 RID: 2145
	public class Int32CollectionValueSerializer : ValueSerializer
	{
		// Token: 0x06005442 RID: 21570 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06005443 RID: 21571 RVA: 0x0019B3AE File Offset: 0x001999AE
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Int32Collection;
		}

		// Token: 0x06005444 RID: 21572 RVA: 0x0019B3BB File Offset: 0x001999BB
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Int32Collection.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06005445 RID: 21573 RVA: 0x0019B3CF File Offset: 0x001999CF
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Int32Collection)
			{
				return ((Int32Collection)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
