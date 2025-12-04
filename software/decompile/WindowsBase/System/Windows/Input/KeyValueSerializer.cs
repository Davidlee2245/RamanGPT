using System;
using System.ComponentModel;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x0200019D RID: 413
	public class KeyValueSerializer : ValueSerializer
	{
		// Token: 0x0600103A RID: 4154 RVA: 0x0002537C File Offset: 0x0002397C
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x0005B418 File Offset: 0x00059A18
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			if (!(value is Key))
			{
				return false;
			}
			Key key = (Key)value;
			return key >= Key.None && key <= Key.OemClear;
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x0005B448 File Offset: 0x00059A48
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(Key));
			if (converter != null)
			{
				return converter.ConvertFromString(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x0005B478 File Offset: 0x00059A78
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(Key));
			if (converter != null)
			{
				return converter.ConvertToInvariantString(value);
			}
			return base.ConvertToString(value, context);
		}
	}
}
