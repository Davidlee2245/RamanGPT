using System;
using System.Windows.Markup;

namespace System.Windows.Media.Converters
{
	// Token: 0x02000865 RID: 2149
	public class VectorCollectionValueSerializer : ValueSerializer
	{
		// Token: 0x06005456 RID: 21590 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06005457 RID: 21591 RVA: 0x0019B516 File Offset: 0x00199B16
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is VectorCollection;
		}

		// Token: 0x06005458 RID: 21592 RVA: 0x0019B523 File Offset: 0x00199B23
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return VectorCollection.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06005459 RID: 21593 RVA: 0x0019B537 File Offset: 0x00199B37
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is VectorCollection)
			{
				return ((VectorCollection)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}
