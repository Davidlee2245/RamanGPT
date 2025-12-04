using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Xaml.Replacements;

namespace System.Windows.Markup
{
	// Token: 0x020001B1 RID: 433
	internal static class TypeConverterHelper
	{
		// Token: 0x170002FF RID: 767
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x0005C0A0 File Offset: 0x0005A6A0
		internal static CultureInfo InvariantEnglishUS
		{
			get
			{
				return TypeConverterHelper.invariantEnglishUS;
			}
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x0005C0A8 File Offset: 0x0005A6A8
		internal static MemberInfo GetMemberInfoForPropertyConverter(object dpOrPiOrMi)
		{
			MemberInfo memberInfo = dpOrPiOrMi as PropertyInfo;
			if (memberInfo == null)
			{
				DependencyProperty dependencyProperty = dpOrPiOrMi as DependencyProperty;
				MethodInfo methodInfo;
				if (dependencyProperty != null)
				{
					memberInfo = dependencyProperty.OwnerType.GetProperty(dependencyProperty.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
					if (memberInfo == null)
					{
						memberInfo = dependencyProperty.OwnerType.GetMethod("Get" + dependencyProperty.Name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
					}
				}
				else if ((methodInfo = (dpOrPiOrMi as MethodInfo)) != null)
				{
					if (methodInfo.GetParameters().Length == 1)
					{
						memberInfo = methodInfo;
					}
					else
					{
						memberInfo = methodInfo.DeclaringType.GetMethod("Get" + methodInfo.Name.Substring("Set".Length), BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
					}
				}
			}
			return memberInfo;
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0005C15C File Offset: 0x0005A75C
		internal static Type GetConverterType(MemberInfo memberInfo)
		{
			Type type = null;
			string typeConverterAttributeData = ReflectionHelper.GetTypeConverterAttributeData(memberInfo, out type);
			if (type == null)
			{
				type = TypeConverterHelper.GetConverterTypeFromName(typeConverterAttributeData);
			}
			return type;
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x0005C188 File Offset: 0x0005A788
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

		// Token: 0x0600109E RID: 4254 RVA: 0x0005C1B4 File Offset: 0x0005A7B4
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

		// Token: 0x0600109F RID: 4255 RVA: 0x0005C1E8 File Offset: 0x0005A7E8
		internal static Type GetCoreConverterTypeFromCustomType(Type type)
		{
			Type result = null;
			if (type.IsEnum)
			{
				result = typeof(EnumConverter);
			}
			else if (typeof(int).IsAssignableFrom(type))
			{
				result = typeof(Int32Converter);
			}
			else if (typeof(short).IsAssignableFrom(type))
			{
				result = typeof(Int16Converter);
			}
			else if (typeof(long).IsAssignableFrom(type))
			{
				result = typeof(Int64Converter);
			}
			else if (typeof(uint).IsAssignableFrom(type))
			{
				result = typeof(UInt32Converter);
			}
			else if (typeof(ushort).IsAssignableFrom(type))
			{
				result = typeof(UInt16Converter);
			}
			else if (typeof(ulong).IsAssignableFrom(type))
			{
				result = typeof(UInt64Converter);
			}
			else if (typeof(bool).IsAssignableFrom(type))
			{
				result = typeof(BooleanConverter);
			}
			else if (typeof(double).IsAssignableFrom(type))
			{
				result = typeof(DoubleConverter);
			}
			else if (typeof(float).IsAssignableFrom(type))
			{
				result = typeof(SingleConverter);
			}
			else if (typeof(byte).IsAssignableFrom(type))
			{
				result = typeof(ByteConverter);
			}
			else if (typeof(sbyte).IsAssignableFrom(type))
			{
				result = typeof(SByteConverter);
			}
			else if (typeof(char).IsAssignableFrom(type))
			{
				result = typeof(CharConverter);
			}
			else if (typeof(decimal).IsAssignableFrom(type))
			{
				result = typeof(DecimalConverter);
			}
			else if (typeof(TimeSpan).IsAssignableFrom(type))
			{
				result = typeof(TimeSpanConverter);
			}
			else if (typeof(Guid).IsAssignableFrom(type))
			{
				result = typeof(GuidConverter);
			}
			else if (typeof(string).IsAssignableFrom(type))
			{
				result = typeof(StringConverter);
			}
			else if (typeof(CultureInfo).IsAssignableFrom(type))
			{
				result = typeof(CultureInfoConverter);
			}
			else if (typeof(Type).IsAssignableFrom(type))
			{
				result = typeof(TypeTypeConverter);
			}
			else if (typeof(DateTime).IsAssignableFrom(type))
			{
				result = typeof(DateTimeConverter2);
			}
			return result;
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x0005C488 File Offset: 0x0005AA88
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

		// Token: 0x060010A1 RID: 4257 RVA: 0x0005C6C0 File Offset: 0x0005ACC0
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
			else if (typeof(Type).IsAssignableFrom(type))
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

		// Token: 0x060010A2 RID: 4258 RVA: 0x0005C918 File Offset: 0x0005AF18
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

		// Token: 0x040013B5 RID: 5045
		private static CultureInfo invariantEnglishUS = CultureInfo.InvariantCulture;
	}
}
