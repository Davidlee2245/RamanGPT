using System;
using System.ComponentModel;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x020001A0 RID: 416
	public class ModifierKeysValueSerializer : ValueSerializer
	{
		// Token: 0x06001048 RID: 4168 RVA: 0x0002537C File Offset: 0x0002397C
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x0005B775 File Offset: 0x00059D75
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is ModifierKeys && ModifierKeysConverter.IsDefinedModifierKeys((ModifierKeys)value);
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x0005B78C File Offset: 0x00059D8C
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(ModifierKeys));
			if (converter != null)
			{
				return converter.ConvertFromString(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0005B7BC File Offset: 0x00059DBC
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(ModifierKeys));
			if (converter != null)
			{
				return converter.ConvertToInvariantString(value);
			}
			return base.ConvertToString(value, context);
		}
	}
}
