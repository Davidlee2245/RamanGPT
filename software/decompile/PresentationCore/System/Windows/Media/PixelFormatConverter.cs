using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000698 RID: 1688
	public sealed class PixelFormatConverter : TypeConverter
	{
		// Token: 0x06004325 RID: 17189 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
		{
			return t == typeof(string);
		}

		// Token: 0x06004326 RID: 17190 RVA: 0x001293B8 File Offset: 0x001279B8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06004327 RID: 17191 RVA: 0x0016A6C4 File Offset: 0x00168CC4
		public new object ConvertFromString(string value)
		{
			if (value == null)
			{
				return null;
			}
			return new PixelFormat(value);
		}

		// Token: 0x06004328 RID: 17192 RVA: 0x0016A6D6 File Offset: 0x00168CD6
		public override object ConvertFrom(ITypeDescriptorContext td, CultureInfo ci, object o)
		{
			if (o == null)
			{
				return null;
			}
			return new PixelFormat(o as string);
		}

		// Token: 0x06004329 RID: 17193 RVA: 0x0016A6F0 File Offset: 0x00168CF0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (null == destinationType)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is PixelFormat))
			{
				throw new ArgumentException(SR.Get("General_Expected_Type", new object[]
				{
					"PixelFormat"
				}));
			}
			if (destinationType == typeof(InstanceDescriptor))
			{
				return new InstanceDescriptor(typeof(PixelFormat).GetConstructor(new Type[]
				{
					typeof(string)
				}), new object[]
				{
					((PixelFormat)value).ToString()
				});
			}
			if (destinationType == typeof(string))
			{
				return ((PixelFormat)value).ToString();
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
