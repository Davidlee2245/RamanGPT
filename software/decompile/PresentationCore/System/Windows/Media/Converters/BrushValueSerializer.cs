using System;
using System.Windows.Markup;

namespace System.Windows.Media.Converters
{
	// Token: 0x0200085D RID: 2141
	public class BrushValueSerializer : ValueSerializer
	{
		// Token: 0x0600542E RID: 21550 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x0600542F RID: 21551 RVA: 0x0019B219 File Offset: 0x00199819
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Brush && ((Brush)value).CanSerializeToString();
		}

		// Token: 0x06005430 RID: 21552 RVA: 0x0019B230 File Offset: 0x00199830
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Brush.Parse(value, context);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06005431 RID: 21553 RVA: 0x0019B248 File Offset: 0x00199848
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (!(value is Brush))
			{
				return base.ConvertToString(value, context);
			}
			Brush brush = (Brush)value;
			if (!brush.CanSerializeToString())
			{
				return base.ConvertToString(value, context);
			}
			return brush.ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
		}
	}
}
