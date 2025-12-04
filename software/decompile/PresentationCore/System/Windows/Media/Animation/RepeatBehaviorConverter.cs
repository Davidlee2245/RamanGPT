using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200078B RID: 1931
	public sealed class RepeatBehaviorConverter : TypeConverter
	{
		// Token: 0x06004A3D RID: 19005 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
		{
			return t == typeof(string);
		}

		// Token: 0x06004A3E RID: 19006 RVA: 0x00128D7E File Offset: 0x0012737E
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string);
		}

		// Token: 0x06004A3F RID: 19007 RVA: 0x0017DE54 File Offset: 0x0017C454
		public override object ConvertFrom(ITypeDescriptorContext td, CultureInfo cultureInfo, object value)
		{
			string text = value as string;
			if (text != null)
			{
				text = text.Trim();
				if (text == "Forever")
				{
					return RepeatBehavior.Forever;
				}
				if (text.Length > 0 && text[text.Length - 1] == RepeatBehaviorConverter._iterationCharacter[0])
				{
					string value2 = text.TrimEnd(RepeatBehaviorConverter._iterationCharacter);
					return new RepeatBehavior((double)TypeDescriptor.GetConverter(typeof(double)).ConvertFrom(td, cultureInfo, value2));
				}
			}
			return new RepeatBehavior((TimeSpan)TypeDescriptor.GetConverter(typeof(TimeSpan)).ConvertFrom(td, cultureInfo, text));
		}

		// Token: 0x06004A40 RID: 19008 RVA: 0x0017DF04 File Offset: 0x0017C504
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo cultureInfo, object value, Type destinationType)
		{
			if (value is RepeatBehavior && destinationType != null)
			{
				RepeatBehavior repeatBehavior = (RepeatBehavior)value;
				if (destinationType == typeof(InstanceDescriptor))
				{
					if (repeatBehavior == RepeatBehavior.Forever)
					{
						return new InstanceDescriptor(typeof(RepeatBehavior).GetProperty("Forever"), null);
					}
					if (repeatBehavior.HasCount)
					{
						return new InstanceDescriptor(typeof(RepeatBehavior).GetConstructor(new Type[]
						{
							typeof(double)
						}), new object[]
						{
							repeatBehavior.Count
						});
					}
					if (repeatBehavior.HasDuration)
					{
						return new InstanceDescriptor(typeof(RepeatBehavior).GetConstructor(new Type[]
						{
							typeof(TimeSpan)
						}), new object[]
						{
							repeatBehavior.Duration
						});
					}
				}
				else if (destinationType == typeof(string))
				{
					return repeatBehavior.InternalToString(null, cultureInfo);
				}
			}
			return base.ConvertTo(context, cultureInfo, value, destinationType);
		}

		// Token: 0x04002DBA RID: 11706
		private static char[] _iterationCharacter = new char[]
		{
			'x'
		};
	}
}
