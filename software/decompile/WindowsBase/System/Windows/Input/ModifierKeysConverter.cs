using System;
using System.ComponentModel;
using System.Globalization;
using MS.Internal.WindowsBase;

namespace System.Windows.Input
{
	// Token: 0x0200019F RID: 415
	public class ModifierKeysConverter : TypeConverter
	{
		// Token: 0x0600103F RID: 4159 RVA: 0x000596CE File Offset: 0x00057CCE
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x0005B4A8 File Offset: 0x00059AA8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) && context != null && context.Instance != null && context.Instance is ModifierKeys && ModifierKeysConverter.IsDefinedModifierKeys((ModifierKeys)context.Instance);
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x0005B4E8 File Offset: 0x00059AE8
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object source)
		{
			if (source is string)
			{
				string modifiersToken = ((string)source).Trim();
				return this.GetModifierKeys(modifiersToken, CultureInfo.InvariantCulture);
			}
			throw base.GetConvertFromException(source);
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x0005B524 File Offset: 0x00059B24
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(destinationType == typeof(string)))
			{
				throw base.GetConvertToException(value, destinationType);
			}
			ModifierKeys modifierKeys = (ModifierKeys)value;
			if (!ModifierKeysConverter.IsDefinedModifierKeys(modifierKeys))
			{
				throw new InvalidEnumArgumentException("value", (int)modifierKeys, typeof(ModifierKeys));
			}
			string text = "";
			if ((modifierKeys & ModifierKeys.Control) == ModifierKeys.Control)
			{
				text += ModifierKeysConverter.MatchModifiers(ModifierKeys.Control);
			}
			if ((modifierKeys & ModifierKeys.Alt) == ModifierKeys.Alt)
			{
				if (text.Length > 0)
				{
					text += "+";
				}
				text += ModifierKeysConverter.MatchModifiers(ModifierKeys.Alt);
			}
			if ((modifierKeys & ModifierKeys.Windows) == ModifierKeys.Windows)
			{
				if (text.Length > 0)
				{
					text += "+";
				}
				text += ModifierKeysConverter.MatchModifiers(ModifierKeys.Windows);
			}
			if ((modifierKeys & ModifierKeys.Shift) == ModifierKeys.Shift)
			{
				if (text.Length > 0)
				{
					text += "+";
				}
				text += ModifierKeysConverter.MatchModifiers(ModifierKeys.Shift);
			}
			return text;
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x0005B620 File Offset: 0x00059C20
		private ModifierKeys GetModifierKeys(string modifiersToken, CultureInfo culture)
		{
			ModifierKeys modifierKeys = ModifierKeys.None;
			if (modifiersToken.Length != 0)
			{
				string text;
				for (;;)
				{
					int num = modifiersToken.IndexOf('+');
					text = ((num < 0) ? modifiersToken : modifiersToken.Substring(0, num));
					text = text.Trim();
					text = text.ToUpper(culture);
					if (text == string.Empty)
					{
						return modifierKeys;
					}
					if (!(text == "CONTROL") && !(text == "CTRL"))
					{
						if (!(text == "SHIFT"))
						{
							if (!(text == "ALT"))
							{
								if (!(text == "WINDOWS") && !(text == "WIN"))
								{
									break;
								}
								modifierKeys |= ModifierKeys.Windows;
							}
							else
							{
								modifierKeys |= ModifierKeys.Alt;
							}
						}
						else
						{
							modifierKeys |= ModifierKeys.Shift;
						}
					}
					else
					{
						modifierKeys |= ModifierKeys.Control;
					}
					modifiersToken = modifiersToken.Substring(num + 1);
					if (num == -1)
					{
						return modifierKeys;
					}
				}
				throw new NotSupportedException(SR.Get("Unsupported_Modifier", new object[]
				{
					text
				}));
			}
			return modifierKeys;
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x0005B709 File Offset: 0x00059D09
		public static bool IsDefinedModifierKeys(ModifierKeys modifierKeys)
		{
			return modifierKeys == ModifierKeys.None || (modifierKeys & ~ModifierKeysConverter.ModifierKeysFlag) == ModifierKeys.None;
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0005B71C File Offset: 0x00059D1C
		internal static string MatchModifiers(ModifierKeys modifierKeys)
		{
			string result = string.Empty;
			switch (modifierKeys)
			{
			case ModifierKeys.Alt:
				result = "Alt";
				break;
			case ModifierKeys.Control:
				result = "Ctrl";
				break;
			case ModifierKeys.Alt | ModifierKeys.Control:
				break;
			case ModifierKeys.Shift:
				result = "Shift";
				break;
			default:
				if (modifierKeys == ModifierKeys.Windows)
				{
					result = "Windows";
				}
				break;
			}
			return result;
		}

		// Token: 0x0400139F RID: 5023
		private const char Modifier_Delimiter = '+';

		// Token: 0x040013A0 RID: 5024
		private static ModifierKeys ModifierKeysFlag = ModifierKeys.Alt | ModifierKeys.Control | ModifierKeys.Shift | ModifierKeys.Windows;
	}
}
