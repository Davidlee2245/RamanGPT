using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;

namespace System.Windows
{
	// Token: 0x02000449 RID: 1097
	public class DurationConverter : TypeConverter
	{
		// Token: 0x06002ED2 RID: 11986 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
		{
			return t == typeof(string);
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x00128D7E File Offset: 0x0012737E
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string);
		}

		// Token: 0x06002ED4 RID: 11988 RVA: 0x00128DA8 File Offset: 0x001273A8
		public override object ConvertFrom(ITypeDescriptorContext td, CultureInfo cultureInfo, object value)
		{
			string text = value as string;
			if (text != null)
			{
				text = text.Trim();
				if (text == "Automatic")
				{
					return Duration.Automatic;
				}
				if (text == "Forever")
				{
					return Duration.Forever;
				}
			}
			TimeSpan zero = TimeSpan.Zero;
			if (DurationConverter._timeSpanConverter == null)
			{
				DurationConverter._timeSpanConverter = new TimeSpanConverter();
			}
			return new Duration((TimeSpan)DurationConverter._timeSpanConverter.ConvertFrom(td, cultureInfo, value));
		}

		// Token: 0x06002ED5 RID: 11989 RVA: 0x00128E2C File Offset: 0x0012742C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo cultureInfo, object value, Type destinationType)
		{
			if (destinationType != null && value is Duration)
			{
				Duration t = (Duration)value;
				if (destinationType == typeof(InstanceDescriptor))
				{
					if (t.HasTimeSpan)
					{
						return new InstanceDescriptor(typeof(Duration).GetConstructor(new Type[]
						{
							typeof(TimeSpan)
						}), new object[]
						{
							t.TimeSpan
						});
					}
					if (t == Duration.Forever)
					{
						return new InstanceDescriptor(typeof(Duration).GetProperty("Forever"), null);
					}
					return new InstanceDescriptor(typeof(Duration).GetProperty("Automatic"), null);
				}
				else if (destinationType == typeof(string))
				{
					return t.ToString();
				}
			}
			return base.ConvertTo(context, cultureInfo, value, destinationType);
		}

		// Token: 0x04001EE3 RID: 7907
		private static TimeSpanConverter _timeSpanConverter;
	}
}
