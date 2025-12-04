using System;
using System.ComponentModel;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x020004FB RID: 1275
	public class MouseGestureValueSerializer : ValueSerializer
	{
		// Token: 0x06003426 RID: 13350 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x00138610 File Offset: 0x00136C10
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			bool result = false;
			MouseGesture mouseGesture = value as MouseGesture;
			if (mouseGesture != null && ModifierKeysConverter.IsDefinedModifierKeys(mouseGesture.Modifiers) && MouseActionConverter.IsDefinedMouseAction(mouseGesture.MouseAction))
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x00138648 File Offset: 0x00136C48
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(MouseGesture));
			if (converter != null)
			{
				return converter.ConvertFromString(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06003429 RID: 13353 RVA: 0x00138678 File Offset: 0x00136C78
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(MouseGesture));
			if (converter != null)
			{
				return converter.ConvertToInvariantString(value);
			}
			return base.ConvertToString(value, context);
		}
	}
}
