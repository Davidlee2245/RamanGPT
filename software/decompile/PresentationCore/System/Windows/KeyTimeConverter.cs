using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Windows.Media.Animation;

namespace System.Windows
{
	// Token: 0x02000464 RID: 1124
	public class KeyTimeConverter : TypeConverter
	{
		// Token: 0x06002FB0 RID: 12208 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext typeDescriptorContext, Type type)
		{
			return type == typeof(string) || base.CanConvertFrom(typeDescriptorContext, type);
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x001293B8 File Offset: 0x001279B8
		public override bool CanConvertTo(ITypeDescriptorContext typeDescriptorContext, Type type)
		{
			return type == typeof(InstanceDescriptor) || type == typeof(string) || base.CanConvertTo(typeDescriptorContext, type);
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x0012B4C4 File Offset: 0x00129AC4
		public override object ConvertFrom(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object value)
		{
			string text = value as string;
			if (text == null)
			{
				return base.ConvertFrom(typeDescriptorContext, cultureInfo, value);
			}
			text = text.Trim();
			if (text == "Uniform")
			{
				return KeyTime.Uniform;
			}
			if (text == "Paced")
			{
				return KeyTime.Paced;
			}
			if (text[text.Length - 1] != KeyTimeConverter._percentCharacter[0])
			{
				return KeyTime.FromTimeSpan((TimeSpan)TypeDescriptor.GetConverter(typeof(TimeSpan)).ConvertFrom(typeDescriptorContext, cultureInfo, text));
			}
			text = text.TrimEnd(KeyTimeConverter._percentCharacter);
			double num = (double)TypeDescriptor.GetConverter(typeof(double)).ConvertFrom(typeDescriptorContext, cultureInfo, text);
			if (num == 0.0)
			{
				return KeyTime.FromPercent(0.0);
			}
			if (num == 100.0)
			{
				return KeyTime.FromPercent(1.0);
			}
			return KeyTime.FromPercent(num / 100.0);
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x0012B5DC File Offset: 0x00129BDC
		public override object ConvertTo(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object value, Type destinationType)
		{
			if (value != null && value is KeyTime)
			{
				KeyTime keyTime = (KeyTime)value;
				if (destinationType == typeof(InstanceDescriptor))
				{
					switch (keyTime.Type)
					{
					case KeyTimeType.Uniform:
						return new InstanceDescriptor(typeof(KeyTime).GetProperty("Uniform"), null);
					case KeyTimeType.Percent:
						return new InstanceDescriptor(typeof(KeyTime).GetMethod("FromPercent", new Type[]
						{
							typeof(double)
						}), new object[]
						{
							keyTime.Percent
						});
					case KeyTimeType.TimeSpan:
						return new InstanceDescriptor(typeof(KeyTime).GetMethod("FromTimeSpan", new Type[]
						{
							typeof(TimeSpan)
						}), new object[]
						{
							keyTime.TimeSpan
						});
					case KeyTimeType.Paced:
						return new InstanceDescriptor(typeof(KeyTime).GetProperty("Paced"), null);
					}
				}
				else if (destinationType == typeof(string))
				{
					switch (keyTime.Type)
					{
					case KeyTimeType.Uniform:
						return "Uniform";
					case KeyTimeType.Percent:
						return (string)TypeDescriptor.GetConverter(typeof(double)).ConvertTo(typeDescriptorContext, cultureInfo, keyTime.Percent * 100.0, destinationType) + KeyTimeConverter._percentCharacter[0].ToString();
					case KeyTimeType.TimeSpan:
						return TypeDescriptor.GetConverter(typeof(TimeSpan)).ConvertTo(typeDescriptorContext, cultureInfo, keyTime.TimeSpan, destinationType);
					case KeyTimeType.Paced:
						return "Paced";
					}
				}
			}
			return base.ConvertTo(typeDescriptorContext, cultureInfo, value, destinationType);
		}

		// Token: 0x04001F29 RID: 7977
		private static char[] _percentCharacter = new char[]
		{
			'%'
		};
	}
}
