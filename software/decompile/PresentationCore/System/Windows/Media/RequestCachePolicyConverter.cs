using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Net.Cache;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020006C0 RID: 1728
	public sealed class RequestCachePolicyConverter : TypeConverter
	{
		// Token: 0x06004392 RID: 17298 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
		{
			return t == typeof(string);
		}

		// Token: 0x06004393 RID: 17299 RVA: 0x00128D7E File Offset: 0x0012737E
		public override bool CanConvertTo(ITypeDescriptorContext typeDescriptorContext, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string);
		}

		// Token: 0x06004394 RID: 17300 RVA: 0x0016B884 File Offset: 0x00169E84
		public override object ConvertFrom(ITypeDescriptorContext td, CultureInfo ci, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text == null)
			{
				throw new ArgumentException(SR.Get("General_BadType", new object[]
				{
					"ConvertFrom"
				}), "value");
			}
			return new HttpRequestCachePolicy((HttpRequestCacheLevel)Enum.Parse(typeof(HttpRequestCacheLevel), text, true));
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x0016B8E4 File Offset: 0x00169EE4
		public override object ConvertTo(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			HttpRequestCachePolicy httpRequestCachePolicy = value as HttpRequestCachePolicy;
			if (httpRequestCachePolicy != null)
			{
				if (destinationType == typeof(string))
				{
					return httpRequestCachePolicy.Level.ToString();
				}
				if (destinationType == typeof(InstanceDescriptor))
				{
					return new InstanceDescriptor(typeof(HttpRequestCachePolicy).GetConstructor(new Type[]
					{
						typeof(HttpRequestCachePolicy)
					}), new object[]
					{
						httpRequestCachePolicy.Level
					});
				}
			}
			RequestCachePolicy requestCachePolicy = value as RequestCachePolicy;
			if (requestCachePolicy != null)
			{
				if (destinationType == typeof(string))
				{
					return requestCachePolicy.Level.ToString();
				}
				if (destinationType == typeof(InstanceDescriptor))
				{
					return new InstanceDescriptor(typeof(RequestCachePolicy).GetConstructor(new Type[]
					{
						typeof(RequestCachePolicy)
					}), new object[]
					{
						requestCachePolicy.Level
					});
				}
			}
			throw base.GetConvertToException(value, destinationType);
		}
	}
}
