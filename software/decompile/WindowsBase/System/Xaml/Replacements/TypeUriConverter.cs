using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Xaml.Replacements
{
	// Token: 0x0200010E RID: 270
	internal class TypeUriConverter : TypeConverter
	{
		// Token: 0x060008DA RID: 2266 RVA: 0x000433E2 File Offset: 0x000419E2
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (sourceType == null)
			{
				throw new ArgumentNullException("sourceType");
			}
			return sourceType == typeof(string) || sourceType == typeof(Uri);
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0004341C File Offset: 0x00041A1C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string) || destinationType == typeof(Uri);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00043454 File Offset: 0x00041A54
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			Uri uri = value as Uri;
			if (uri != null)
			{
				UriKind uriKind = UriKind.RelativeOrAbsolute;
				if (uri.IsWellFormedOriginalString())
				{
					uriKind = (uri.IsAbsoluteUri ? UriKind.Absolute : UriKind.Relative);
				}
				if (destinationType == typeof(InstanceDescriptor))
				{
					return new InstanceDescriptor(typeof(Uri).GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, new Type[]
					{
						typeof(string),
						typeof(UriKind)
					}, null), new object[]
					{
						uri.OriginalString,
						uriKind
					});
				}
				if (destinationType == typeof(string))
				{
					return uri.OriginalString;
				}
				if (destinationType == typeof(Uri))
				{
					return new Uri(uri.OriginalString, uriKind);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00043534 File Offset: 0x00041B34
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				if (Uri.IsWellFormedUriString(text, UriKind.Absolute))
				{
					return new Uri(text, UriKind.Absolute);
				}
				if (Uri.IsWellFormedUriString(text, UriKind.Relative))
				{
					return new Uri(text, UriKind.Relative);
				}
				return new Uri(text, UriKind.RelativeOrAbsolute);
			}
			else
			{
				Uri uri = value as Uri;
				if (!(uri != null))
				{
					return base.ConvertFrom(context, culture, value);
				}
				if (uri.IsWellFormedOriginalString())
				{
					return new Uri(uri.OriginalString, uri.IsAbsoluteUri ? UriKind.Absolute : UriKind.Relative);
				}
				return new Uri(uri.OriginalString, UriKind.RelativeOrAbsolute);
			}
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x000435BC File Offset: 0x00041BBC
		public override bool IsValid(ITypeDescriptorContext context, object value)
		{
			string text = value as string;
			if (text != null)
			{
				Uri uri;
				return Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out uri);
			}
			return value is Uri;
		}
	}
}
