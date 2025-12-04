using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Xaml.Replacements
{
	// Token: 0x02000063 RID: 99
	internal class TypeUriConverter : TypeConverter
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x0002A996 File Offset: 0x00029796
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (sourceType == null)
			{
				throw new ArgumentNullException("sourceType");
			}
			return sourceType == typeof(string) || sourceType == typeof(Uri);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0002A9D0 File Offset: 0x000297D0
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string) || destinationType == typeof(Uri);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0002AA08 File Offset: 0x00029808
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

		// Token: 0x060004C9 RID: 1225 RVA: 0x0002AAE8 File Offset: 0x000298E8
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

		// Token: 0x060004CA RID: 1226 RVA: 0x0002AB70 File Offset: 0x00029970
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
