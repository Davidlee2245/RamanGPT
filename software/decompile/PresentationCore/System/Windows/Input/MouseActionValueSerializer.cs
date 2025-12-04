using System;
using System.ComponentModel;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x020004F7 RID: 1271
	public class MouseActionValueSerializer : ValueSerializer
	{
		// Token: 0x060033FD RID: 13309 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x00137E98 File Offset: 0x00136498
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is MouseAction && MouseActionConverter.IsDefinedMouseAction((MouseAction)value);
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x00137EB0 File Offset: 0x001364B0
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(MouseAction));
			if (converter != null)
			{
				return converter.ConvertFromString(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x00137EE0 File Offset: 0x001364E0
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(MouseAction));
			if (converter != null)
			{
				return converter.ConvertToInvariantString(value);
			}
			return base.ConvertToString(value, context);
		}
	}
}
