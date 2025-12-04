using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Markup;
using System.Windows.Navigation;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200063D RID: 1597
	public class FontFamilyConverter : TypeConverter
	{
		// Token: 0x06003F8D RID: 16269 RVA: 0x000E29CC File Offset: 0x000E0FCC
		public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
		{
			return t == typeof(string);
		}

		// Token: 0x06003F8E RID: 16270 RVA: 0x0015F458 File Offset: 0x0015DA58
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				return destinationType == typeof(FontFamily) || base.CanConvertTo(context, destinationType);
			}
			if (context != null)
			{
				FontFamily fontFamily = context.Instance as FontFamily;
				return fontFamily != null && fontFamily.Source != null && fontFamily.Source.Length != 0;
			}
			return true;
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x0015F4C0 File Offset: 0x0015DAC0
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo cultureInfo, object o)
		{
			if (o == null || !(o.GetType() == typeof(string)))
			{
				return base.ConvertFrom(context, cultureInfo, o);
			}
			string text = o as string;
			if (text == null || text.Length == 0)
			{
				throw base.GetConvertFromException(text);
			}
			Uri uri = null;
			if (context != null)
			{
				IUriContext uriContext = (IUriContext)context.GetService(typeof(IUriContext));
				if (uriContext != null)
				{
					if (uriContext.BaseUri != null)
					{
						uri = uriContext.BaseUri;
						if (!uri.IsAbsoluteUri)
						{
							uri = new Uri(BaseUriHelper.BaseUri, uri);
						}
					}
					else
					{
						uri = BaseUriHelper.BaseUri;
					}
				}
			}
			return new FontFamily(uri, text);
		}

		// Token: 0x06003F90 RID: 16272 RVA: 0x0015F564 File Offset: 0x0015DB64
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			FontFamily fontFamily = value as FontFamily;
			if (fontFamily == null)
			{
				throw new ArgumentException(SR.Get("General_Expected_Type", new object[]
				{
					"FontFamily"
				}), "value");
			}
			if (null == destinationType)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(destinationType == typeof(string)))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if (fontFamily.Source != null)
			{
				return fontFamily.Source;
			}
			string text = null;
			CultureInfo cultureInfo = null;
			if (culture != null)
			{
				if (culture.Equals(CultureInfo.InvariantCulture))
				{
					culture = null;
				}
				else
				{
					cultureInfo = culture.Parent;
					if (cultureInfo != null && (cultureInfo.Equals(CultureInfo.InvariantCulture) || cultureInfo == culture))
					{
						cultureInfo = null;
					}
				}
			}
			LanguageSpecificStringDictionary familyNames = fontFamily.FamilyNames;
			if ((culture == null || !familyNames.TryGetValue(XmlLanguage.GetLanguage(culture.IetfLanguageTag), out text)) && (cultureInfo == null || !familyNames.TryGetValue(XmlLanguage.GetLanguage(cultureInfo.IetfLanguageTag), out text)) && !familyNames.TryGetValue(XmlLanguage.Empty, out text))
			{
				foreach (FontFamilyMap fontFamilyMap in fontFamily.FamilyMaps)
				{
					if (FontFamilyMap.MatchCulture(fontFamilyMap.Language, culture))
					{
						text = fontFamilyMap.Target;
						break;
					}
				}
				if (text == null)
				{
					text = "#GLOBAL USER INTERFACE";
				}
			}
			return text;
		}
	}
}
