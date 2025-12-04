using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Markup;
using System.Xaml.Schema;

namespace System.Xaml.Replacements
{
	// Token: 0x02000062 RID: 98
	internal class TypeTypeConverter : TypeConverter
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x0002A838 File Offset: 0x00029638
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0002A8B4 File Offset: 0x000296B4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (context != null && text != null)
			{
				IXamlTypeResolver service = TypeTypeConverter.GetService<IXamlTypeResolver>(context);
				if (service != null)
				{
					return service.Resolve(text);
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0002A838 File Offset: 0x00029638
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0002A8EC File Offset: 0x000296EC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			Type type = value as Type;
			if (context != null && type != null && destinationType == typeof(string))
			{
				string text = TypeTypeConverter.ConvertTypeToString(context, type);
				if (text != null)
				{
					return text;
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0002A938 File Offset: 0x00029738
		private static string ConvertTypeToString(ITypeDescriptorContext context, Type type)
		{
			IXamlSchemaContextProvider service = TypeTypeConverter.GetService<IXamlSchemaContextProvider>(context);
			if (service == null)
			{
				return null;
			}
			if (service.SchemaContext == null)
			{
				return null;
			}
			XamlType xamlType = service.SchemaContext.GetXamlType(type);
			if (xamlType == null)
			{
				return null;
			}
			return XamlTypeTypeConverter.ConvertXamlTypeToString(context, xamlType);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0002A97A File Offset: 0x0002977A
		private static TService GetService<TService>(ITypeDescriptorContext context) where TService : class
		{
			return context.GetService(typeof(TService)) as TService;
		}
	}
}
