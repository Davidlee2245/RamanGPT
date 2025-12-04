using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x02000462 RID: 1122
	public class KeySplineConverter : TypeConverter
	{
		// Token: 0x06002F93 RID: 12179 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext typeDescriptor, Type destinationType)
		{
			return destinationType == typeof(string);
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x00128D7E File Offset: 0x0012737E
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string);
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x0012AC90 File Offset: 0x00129290
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo cultureInfo, object value)
		{
			string str = value as string;
			if (value == null)
			{
				throw new NotSupportedException(SR.Get("Converter_ConvertFromNotSupported"));
			}
			TokenizerHelper tokenizerHelper = new TokenizerHelper(str, cultureInfo);
			return new KeySpline(Convert.ToDouble(tokenizerHelper.NextTokenRequired(), cultureInfo), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), cultureInfo), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), cultureInfo), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), cultureInfo));
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x0012ACF4 File Offset: 0x001292F4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo cultureInfo, object value, Type destinationType)
		{
			KeySpline keySpline = value as KeySpline;
			if (keySpline != null && destinationType != null)
			{
				if (destinationType == typeof(InstanceDescriptor))
				{
					return new InstanceDescriptor(typeof(KeySpline).GetConstructor(new Type[]
					{
						typeof(double),
						typeof(double),
						typeof(double),
						typeof(double)
					}), new object[]
					{
						keySpline.ControlPoint1.X,
						keySpline.ControlPoint1.Y,
						keySpline.ControlPoint2.X,
						keySpline.ControlPoint2.Y
					});
				}
				if (destinationType == typeof(string))
				{
					return string.Format(cultureInfo, "{0}{4}{1}{4}{2}{4}{3}", new object[]
					{
						keySpline.ControlPoint1.X,
						keySpline.ControlPoint1.Y,
						keySpline.ControlPoint2.X,
						keySpline.ControlPoint2.Y,
						(cultureInfo != null) ? cultureInfo.TextInfo.ListSeparator : CultureInfo.InvariantCulture.TextInfo.ListSeparator
					});
				}
			}
			return base.ConvertTo(context, cultureInfo, value, destinationType);
		}
	}
}
