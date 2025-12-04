using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Xaml.Replacements;

namespace System.Xaml
{
	// Token: 0x02000053 RID: 83
	internal static class TypeConverterHelper
	{
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00028225 File Offset: 0x00027025
		internal static CultureInfo InvariantEnglishUS
		{
			get
			{
				return TypeConverterHelper.invariantEnglishUS;
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0002822C File Offset: 0x0002702C
		internal static Type GetConverterType(Type type)
		{
			Type type2 = null;
			string typeConverterAttributeData = ReflectionHelper.GetTypeConverterAttributeData(type, out type2);
			if (type2 == null)
			{
				type2 = TypeConverterHelper.GetConverterTypeFromName(typeConverterAttributeData);
			}
			return type2;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00028258 File Offset: 0x00027058
		private static Type GetConverterTypeFromName(string converterName)
		{
			Type type = null;
			if (!string.IsNullOrEmpty(converterName))
			{
				type = ReflectionHelper.GetQualifiedType(converterName);
				if (type != null && !ReflectionHelper.IsPublicType(type))
				{
					type = null;
				}
			}
			return type;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0002828C File Offset: 0x0002708C
		private static TypeConverter GetCoreConverterFromCoreType(Type type)
		{
			TypeConverter result = null;
			if (type == typeof(int))
			{
				result = new Int32Converter();
			}
			else if (type == typeof(short))
			{
				result = new Int16Converter();
			}
			else if (type == typeof(long))
			{
				result = new Int64Converter();
			}
			else if (type == typeof(uint))
			{
				result = new UInt32Converter();
			}
			else if (type == typeof(ushort))
			{
				result = new UInt16Converter();
			}
			else if (type == typeof(ulong))
			{
				result = new UInt64Converter();
			}
			else if (type == typeof(bool))
			{
				result = new BooleanConverter();
			}
			else if (type == typeof(double))
			{
				result = new DoubleConverter();
			}
			else if (type == typeof(float))
			{
				result = new SingleConverter();
			}
			else if (type == typeof(byte))
			{
				result = new ByteConverter();
			}
			else if (type == typeof(sbyte))
			{
				result = new SByteConverter();
			}
			else if (type == typeof(char))
			{
				result = new CharConverter();
			}
			else if (type == typeof(decimal))
			{
				result = new DecimalConverter();
			}
			else if (type == typeof(TimeSpan))
			{
				result = new TimeSpanConverter();
			}
			else if (type == typeof(Guid))
			{
				result = new GuidConverter();
			}
			else if (type == typeof(string))
			{
				result = new StringConverter();
			}
			else if (type == typeof(CultureInfo))
			{
				result = new CultureInfoConverter();
			}
			else if (type == typeof(Type))
			{
				result = new TypeTypeConverter();
			}
			else if (type == typeof(DateTime))
			{
				result = new DateTimeConverter2();
			}
			else if (ReflectionHelper.IsNullableType(type))
			{
				result = new NullableConverter(type);
			}
			return result;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x000284C4 File Offset: 0x000272C4
		internal static TypeConverter GetCoreConverterFromCustomType(Type type)
		{
			TypeConverter result = null;
			if (type.IsEnum)
			{
				result = new EnumConverter(type);
			}
			else if (typeof(int).IsAssignableFrom(type))
			{
				result = new Int32Converter();
			}
			else if (typeof(short).IsAssignableFrom(type))
			{
				result = new Int16Converter();
			}
			else if (typeof(long).IsAssignableFrom(type))
			{
				result = new Int64Converter();
			}
			else if (typeof(uint).IsAssignableFrom(type))
			{
				result = new UInt32Converter();
			}
			else if (typeof(ushort).IsAssignableFrom(type))
			{
				result = new UInt16Converter();
			}
			else if (typeof(ulong).IsAssignableFrom(type))
			{
				result = new UInt64Converter();
			}
			else if (typeof(bool).IsAssignableFrom(type))
			{
				result = new BooleanConverter();
			}
			else if (typeof(double).IsAssignableFrom(type))
			{
				result = new DoubleConverter();
			}
			else if (typeof(float).IsAssignableFrom(type))
			{
				result = new SingleConverter();
			}
			else if (typeof(byte).IsAssignableFrom(type))
			{
				result = new ByteConverter();
			}
			else if (typeof(sbyte).IsAssignableFrom(type))
			{
				result = new SByteConverter();
			}
			else if (typeof(char).IsAssignableFrom(type))
			{
				result = new CharConverter();
			}
			else if (typeof(decimal).IsAssignableFrom(type))
			{
				result = new DecimalConverter();
			}
			else if (typeof(TimeSpan).IsAssignableFrom(type))
			{
				result = new TimeSpanConverter();
			}
			else if (typeof(Guid).IsAssignableFrom(type))
			{
				result = new GuidConverter();
			}
			else if (typeof(string).IsAssignableFrom(type))
			{
				result = new StringConverter();
			}
			else if (typeof(CultureInfo).IsAssignableFrom(type))
			{
				result = new CultureInfoConverter();
			}
			else if (type == typeof(Type))
			{
				result = new TypeTypeConverter();
			}
			else if (typeof(DateTime).IsAssignableFrom(type))
			{
				result = new DateTimeConverter2();
			}
			else if (typeof(Uri).IsAssignableFrom(type))
			{
				result = new TypeUriConverter();
			}
			return result;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0002871C File Offset: 0x0002751C
		internal static TypeConverter GetTypeConverter(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			TypeConverter typeConverter = TypeConverterHelper.GetCoreConverterFromCoreType(type);
			if (typeConverter == null)
			{
				Type converterType = TypeConverterHelper.GetConverterType(type);
				if (converterType != null)
				{
					typeConverter = (Activator.CreateInstance(converterType, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, null, TypeConverterHelper.InvariantEnglishUS) as TypeConverter);
				}
				else
				{
					typeConverter = TypeConverterHelper.GetCoreConverterFromCustomType(type);
				}
				if (typeConverter == null)
				{
					typeConverter = new TypeConverter();
				}
			}
			return typeConverter;
		}

		// Token: 0x0400029F RID: 671
		private static CultureInfo invariantEnglishUS = CultureInfo.InvariantCulture;
	}
}
