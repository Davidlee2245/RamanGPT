using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Input
{
	// Token: 0x020004F2 RID: 1266
	public class KeyGestureConverter : TypeConverter
	{
		// Token: 0x060033EB RID: 13291 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x00137928 File Offset: 0x00135F28
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (destinationType == typeof(string) && context != null && context.Instance != null)
			{
				KeyGesture keyGesture = context.Instance as KeyGesture;
				if (keyGesture != null)
				{
					return ModifierKeysConverter.IsDefinedModifierKeys(keyGesture.Modifiers) && KeyGestureConverter.IsDefinedKey(keyGesture.Key);
				}
			}
			return false;
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x00137980 File Offset: 0x00135F80
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object source)
		{
			if (source != null && source is string)
			{
				string text = ((string)source).Trim();
				if (text == string.Empty)
				{
					return new KeyGesture(Key.None);
				}
				int num = text.IndexOf(',');
				string displayString;
				if (num >= 0)
				{
					displayString = text.Substring(num + 1).Trim();
					text = text.Substring(0, num).Trim();
				}
				else
				{
					displayString = string.Empty;
				}
				num = text.LastIndexOf('+');
				string value;
				string value2;
				if (num >= 0)
				{
					value = text.Substring(0, num);
					value2 = text.Substring(num + 1);
				}
				else
				{
					value = string.Empty;
					value2 = text;
				}
				ModifierKeys modifiers = ModifierKeys.None;
				object obj = KeyGestureConverter.keyConverter.ConvertFrom(context, culture, value2);
				if (obj != null)
				{
					object obj2 = KeyGestureConverter.modifierKeysConverter.ConvertFrom(context, culture, value);
					if (obj2 != null)
					{
						modifiers = (ModifierKeys)obj2;
					}
					return new KeyGesture((Key)obj, modifiers, displayString);
				}
			}
			throw base.GetConvertFromException(source);
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x00137A6C File Offset: 0x0013606C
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
				KeyGesture keyGesture = value as KeyGesture;
				if (keyGesture != null)
				{
					if (keyGesture.Key == Key.None)
					{
						return string.Empty;
					}
					string text = "";
					string text2 = (string)KeyGestureConverter.keyConverter.ConvertTo(context, culture, keyGesture.Key, destinationType);
					if (text2 != string.Empty)
					{
						text += (KeyGestureConverter.modifierKeysConverter.ConvertTo(context, culture, keyGesture.Modifiers, destinationType) as string);
						if (text != string.Empty)
						{
							text += "+";
						}
						text += text2;
						if (!string.IsNullOrEmpty(keyGesture.DisplayString))
						{
							text = text + "," + keyGesture.DisplayString;
						}
					}
					return text;
				}
			}
			throw base.GetConvertToException(value, destinationType);
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x0009F045 File Offset: 0x0009D645
		internal static bool IsDefinedKey(Key key)
		{
			return key >= Key.None && key <= Key.OemClear;
		}

		// Token: 0x040021B1 RID: 8625
		private const char MODIFIERS_DELIMITER = '+';

		// Token: 0x040021B2 RID: 8626
		internal const char DISPLAYSTRING_SEPARATOR = ',';

		// Token: 0x040021B3 RID: 8627
		private static KeyConverter keyConverter = new KeyConverter();

		// Token: 0x040021B4 RID: 8628
		private static ModifierKeysConverter modifierKeysConverter = new ModifierKeysConverter();
	}
}
