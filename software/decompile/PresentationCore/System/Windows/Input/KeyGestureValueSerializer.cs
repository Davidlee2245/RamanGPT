using System;
using System.ComponentModel;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x020004F3 RID: 1267
	public class KeyGestureValueSerializer : ValueSerializer
	{
		// Token: 0x060033F2 RID: 13298 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x00137B84 File Offset: 0x00136184
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			KeyGesture keyGesture = value as KeyGesture;
			return keyGesture != null && ModifierKeysConverter.IsDefinedModifierKeys(keyGesture.Modifiers) && KeyGestureConverter.IsDefinedKey(keyGesture.Key);
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x00137BB8 File Offset: 0x001361B8
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(KeyGesture));
			if (converter != null)
			{
				return converter.ConvertFromString(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x00137BE8 File Offset: 0x001361E8
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(KeyGesture));
			if (converter != null)
			{
				return converter.ConvertToInvariantString(value);
			}
			return base.ConvertToString(value, context);
		}
	}
}
