using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Xaml.Schema
{
	// Token: 0x02000083 RID: 131
	public class XamlTypeTypeConverter : TypeConverter
	{
		// Token: 0x060006B2 RID: 1714 RVA: 0x0002A838 File Offset: 0x00029638
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00031F8C File Offset: 0x00030D8C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (context != null && text != null)
			{
				XamlType xamlType = XamlTypeTypeConverter.ConvertStringToXamlType(context, text);
				if (xamlType != null)
				{
					return xamlType;
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0002A838 File Offset: 0x00029638
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00031FC4 File Offset: 0x00030DC4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			XamlType xamlType = value as XamlType;
			if (context != null && xamlType != null && destinationType == typeof(string))
			{
				string text = XamlTypeTypeConverter.ConvertXamlTypeToString(context, xamlType);
				if (text != null)
				{
					return text;
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00032010 File Offset: 0x00030E10
		internal static string ConvertXamlTypeToString(ITypeDescriptorContext context, XamlType xamlType)
		{
			INamespacePrefixLookup service = XamlTypeTypeConverter.GetService<INamespacePrefixLookup>(context);
			if (service == null)
			{
				return null;
			}
			return new XamlTypeName(xamlType).ToString(service);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00032038 File Offset: 0x00030E38
		private static XamlType ConvertStringToXamlType(ITypeDescriptorContext context, string typeName)
		{
			IXamlNamespaceResolver service = XamlTypeTypeConverter.GetService<IXamlNamespaceResolver>(context);
			if (service == null)
			{
				return null;
			}
			XamlTypeName typeName2 = XamlTypeName.Parse(typeName, service);
			IXamlSchemaContextProvider service2 = XamlTypeTypeConverter.GetService<IXamlSchemaContextProvider>(context);
			if (service2 == null)
			{
				return null;
			}
			if (service2.SchemaContext == null)
			{
				return null;
			}
			return XamlTypeTypeConverter.GetXamlTypeOrUnknown(service2.SchemaContext, typeName2);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0002A97A File Offset: 0x0002977A
		private static TService GetService<TService>(ITypeDescriptorContext context) where TService : class
		{
			return context.GetService(typeof(TService)) as TService;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0003207C File Offset: 0x00030E7C
		private static XamlType GetXamlTypeOrUnknown(XamlSchemaContext schemaContext, XamlTypeName typeName)
		{
			XamlType xamlType = schemaContext.GetXamlType(typeName);
			if (xamlType != null)
			{
				return xamlType;
			}
			XamlType[] array = null;
			if (typeName.HasTypeArgs)
			{
				array = new XamlType[typeName.TypeArguments.Count];
				for (int i = 0; i < typeName.TypeArguments.Count; i++)
				{
					array[i] = XamlTypeTypeConverter.GetXamlTypeOrUnknown(schemaContext, typeName.TypeArguments[i]);
				}
			}
			return new XamlType(typeName.Namespace, typeName.Name, array, schemaContext);
		}
	}
}
