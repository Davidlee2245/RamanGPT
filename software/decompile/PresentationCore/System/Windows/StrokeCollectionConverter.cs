using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Ink;

namespace System.Windows
{
	// Token: 0x02000461 RID: 1121
	public class StrokeCollectionConverter : TypeConverter
	{
		// Token: 0x06002F8E RID: 12174 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x0012AB21 File Offset: 0x00129121
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x0012AB40 File Offset: 0x00129140
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				text = text.Trim();
				if (text.Length != 0)
				{
					using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(text)))
					{
						return new StrokeCollection(memoryStream);
					}
				}
				return new StrokeCollection();
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x0012ABA8 File Offset: 0x001291A8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			StrokeCollection strokeCollection = value as StrokeCollection;
			if (strokeCollection != null)
			{
				if (destinationType == typeof(string))
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						strokeCollection.Save(memoryStream, true);
						memoryStream.Position = 0L;
						return Convert.ToBase64String(memoryStream.ToArray());
					}
				}
				if (destinationType == typeof(InstanceDescriptor))
				{
					MemberInfo constructor = typeof(StrokeCollection).GetConstructor(new Type[]
					{
						typeof(Stream)
					});
					MemoryStream memoryStream2 = new MemoryStream();
					strokeCollection.Save(memoryStream2, true);
					memoryStream2.Position = 0L;
					return new InstanceDescriptor(constructor, new object[]
					{
						memoryStream2
					});
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x000864F4 File Offset: 0x00084AF4
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return false;
		}
	}
}
