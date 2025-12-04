using System;
using System.Windows.Markup;

namespace System.Windows.Media.Converters
{
	// Token: 0x02000864 RID: 2148
	public class TransformValueSerializer : ValueSerializer
	{
		// Token: 0x06005451 RID: 21585 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06005452 RID: 21586 RVA: 0x0019B4A7 File Offset: 0x00199AA7
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Transform && ((Transform)value).CanSerializeToString();
		}

		// Token: 0x06005453 RID: 21587 RVA: 0x0019B4BE File Offset: 0x00199ABE
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Transform.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06005454 RID: 21588 RVA: 0x0019B4D4 File Offset: 0x00199AD4
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (!(value is Transform))
			{
				return base.ConvertToString(value, context);
			}
			Transform transform = (Transform)value;
			if (!transform.CanSerializeToString())
			{
				return base.ConvertToString(value, context);
			}
			return transform.ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
		}
	}
}
