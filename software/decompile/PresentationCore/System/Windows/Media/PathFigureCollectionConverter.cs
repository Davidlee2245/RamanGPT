using System;
using System.ComponentModel;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020006F0 RID: 1776
	public sealed class PathFigureCollectionConverter : TypeConverter
	{
		// Token: 0x0600449B RID: 17563 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x0016E094 File Offset: 0x0016C694
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				return base.CanConvertTo(context, destinationType);
			}
			if (context == null || context.Instance == null)
			{
				return true;
			}
			if (!(context.Instance is PathFigureCollection))
			{
				throw new ArgumentException(SR.Get("General_Expected_Type", new object[]
				{
					"PathFigureCollection"
				}), "context");
			}
			return ((PathFigureCollection)context.Instance).CanSerializeToString();
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x0016E10C File Offset: 0x0016C70C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return PathFigureCollection.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x0016E140 File Offset: 0x0016C740
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is PathFigureCollection)
			{
				PathFigureCollection pathFigureCollection = (PathFigureCollection)value;
				if (destinationType == typeof(string))
				{
					if (context != null && context.Instance != null && !pathFigureCollection.CanSerializeToString())
					{
						throw new NotSupportedException(SR.Get("Converter_ConvertToNotSupported"));
					}
					return pathFigureCollection.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
