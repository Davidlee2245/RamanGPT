using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Input
{
	// Token: 0x020004FA RID: 1274
	public class MouseGestureConverter : TypeConverter
	{
		// Token: 0x06003421 RID: 13345 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x001383E4 File Offset: 0x001369E4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object source)
		{
			if (source is string && source != null)
			{
				string text = ((string)source).Trim();
				if (text == string.Empty)
				{
					return new MouseGesture(MouseAction.None, ModifierKeys.None);
				}
				int num = text.LastIndexOf('+');
				string text2;
				string value;
				if (num >= 0)
				{
					text2 = text.Substring(0, num);
					value = text.Substring(num + 1);
				}
				else
				{
					text2 = string.Empty;
					value = text;
				}
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(MouseAction));
				if (converter != null)
				{
					object obj = converter.ConvertFrom(context, culture, value);
					if (obj != null)
					{
						if (!(text2 != string.Empty))
						{
							return new MouseGesture((MouseAction)obj);
						}
						TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(ModifierKeys));
						if (converter2 != null)
						{
							object obj2 = converter2.ConvertFrom(context, culture, text2);
							if (obj2 != null && obj2 is ModifierKeys)
							{
								return new MouseGesture((MouseAction)obj, (ModifierKeys)obj2);
							}
						}
					}
				}
			}
			throw base.GetConvertFromException(source);
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x001384D8 File Offset: 0x00136AD8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (destinationType == typeof(string) && context != null && context.Instance != null)
			{
				MouseGesture mouseGesture = context.Instance as MouseGesture;
				if (mouseGesture != null)
				{
					return ModifierKeysConverter.IsDefinedModifierKeys(mouseGesture.Modifiers) && MouseActionConverter.IsDefinedMouseAction(mouseGesture.MouseAction);
				}
			}
			return false;
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x00138530 File Offset: 0x00136B30
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string))
			{
				if (value == null)
				{
					return string.Empty;
				}
				MouseGesture mouseGesture = value as MouseGesture;
				if (mouseGesture != null)
				{
					string text = "";
					TypeConverter converter = TypeDescriptor.GetConverter(typeof(ModifierKeys));
					if (converter != null)
					{
						text += (converter.ConvertTo(context, culture, mouseGesture.Modifiers, destinationType) as string);
						if (text != string.Empty)
						{
							text += "+";
						}
					}
					TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(MouseAction));
					if (converter2 != null)
					{
						text += (converter2.ConvertTo(context, culture, mouseGesture.MouseAction, destinationType) as string);
					}
					return text;
				}
			}
			throw base.GetConvertToException(value, destinationType);
		}

		// Token: 0x040021DD RID: 8669
		private const char MODIFIERS_DELIMITER = '+';
	}
}
