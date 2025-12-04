using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Windows.Markup;
using System.Xaml.Replacements;

namespace System.Xaml.Schema
{
	// Token: 0x02000073 RID: 115
	internal static class BuiltInValueConverter
	{
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0002D798 File Offset: 0x0002C598
		internal static XamlValueConverter<TypeConverter> Int32
		{
			get
			{
				if (BuiltInValueConverter.s_Int32 == null)
				{
					BuiltInValueConverter.s_Int32 = new BuiltInValueConverter<TypeConverter>(typeof(Int32Converter), () => new Int32Converter());
				}
				return BuiltInValueConverter.s_Int32;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0002D7E4 File Offset: 0x0002C5E4
		internal static XamlValueConverter<TypeConverter> String
		{
			get
			{
				if (BuiltInValueConverter.s_String == null)
				{
					BuiltInValueConverter.s_String = new BuiltInValueConverter<TypeConverter>(typeof(StringConverter), () => new StringConverter());
				}
				return BuiltInValueConverter.s_String;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0002D830 File Offset: 0x0002C630
		internal static XamlValueConverter<TypeConverter> Object
		{
			get
			{
				if (BuiltInValueConverter.s_Object == null)
				{
					BuiltInValueConverter.s_Object = new XamlValueConverter<TypeConverter>(null, XamlLanguage.Object);
				}
				return BuiltInValueConverter.s_Object;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x0002D850 File Offset: 0x0002C650
		internal static XamlValueConverter<TypeConverter> Event
		{
			get
			{
				if (BuiltInValueConverter.s_Delegate == null)
				{
					BuiltInValueConverter.s_Delegate = new BuiltInValueConverter<TypeConverter>(typeof(EventConverter), () => new EventConverter());
				}
				return BuiltInValueConverter.s_Delegate;
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0002D89C File Offset: 0x0002C69C
		internal static XamlValueConverter<TypeConverter> GetTypeConverter(Type targetType)
		{
			if (typeof(string) == targetType)
			{
				return BuiltInValueConverter.String;
			}
			if (typeof(object) == targetType)
			{
				return BuiltInValueConverter.Object;
			}
			if (typeof(int) == targetType)
			{
				return BuiltInValueConverter.Int32;
			}
			if (typeof(short) == targetType)
			{
				if (BuiltInValueConverter.s_Int16 == null)
				{
					BuiltInValueConverter.s_Int16 = new BuiltInValueConverter<TypeConverter>(typeof(Int16Converter), () => new Int16Converter());
				}
				return BuiltInValueConverter.s_Int16;
			}
			if (typeof(long) == targetType)
			{
				if (BuiltInValueConverter.s_Int64 == null)
				{
					BuiltInValueConverter.s_Int64 = new BuiltInValueConverter<TypeConverter>(typeof(Int64Converter), () => new Int64Converter());
				}
				return BuiltInValueConverter.s_Int64;
			}
			if (typeof(uint) == targetType)
			{
				if (BuiltInValueConverter.s_UInt32 == null)
				{
					BuiltInValueConverter.s_UInt32 = new BuiltInValueConverter<TypeConverter>(typeof(UInt32Converter), () => new UInt32Converter());
				}
				return BuiltInValueConverter.s_UInt32;
			}
			if (typeof(ushort) == targetType)
			{
				if (BuiltInValueConverter.s_UInt16 == null)
				{
					BuiltInValueConverter.s_UInt16 = new BuiltInValueConverter<TypeConverter>(typeof(UInt16Converter), () => new UInt16Converter());
				}
				return BuiltInValueConverter.s_UInt16;
			}
			if (typeof(ulong) == targetType)
			{
				if (BuiltInValueConverter.s_UInt64 == null)
				{
					BuiltInValueConverter.s_UInt64 = new BuiltInValueConverter<TypeConverter>(typeof(UInt64Converter), () => new UInt64Converter());
				}
				return BuiltInValueConverter.s_UInt64;
			}
			if (typeof(bool) == targetType)
			{
				if (BuiltInValueConverter.s_Boolean == null)
				{
					BuiltInValueConverter.s_Boolean = new BuiltInValueConverter<TypeConverter>(typeof(BooleanConverter), () => new BooleanConverter());
				}
				return BuiltInValueConverter.s_Boolean;
			}
			if (typeof(double) == targetType)
			{
				if (BuiltInValueConverter.s_Double == null)
				{
					BuiltInValueConverter.s_Double = new BuiltInValueConverter<TypeConverter>(typeof(DoubleConverter), () => new DoubleConverter());
				}
				return BuiltInValueConverter.s_Double;
			}
			if (typeof(float) == targetType)
			{
				if (BuiltInValueConverter.s_Single == null)
				{
					BuiltInValueConverter.s_Single = new BuiltInValueConverter<TypeConverter>(typeof(SingleConverter), () => new SingleConverter());
				}
				return BuiltInValueConverter.s_Single;
			}
			if (typeof(byte) == targetType)
			{
				if (BuiltInValueConverter.s_Byte == null)
				{
					BuiltInValueConverter.s_Byte = new BuiltInValueConverter<TypeConverter>(typeof(ByteConverter), () => new ByteConverter());
				}
				return BuiltInValueConverter.s_Byte;
			}
			if (typeof(sbyte) == targetType)
			{
				if (BuiltInValueConverter.s_SByte == null)
				{
					BuiltInValueConverter.s_SByte = new BuiltInValueConverter<TypeConverter>(typeof(SByteConverter), () => new SByteConverter());
				}
				return BuiltInValueConverter.s_SByte;
			}
			if (typeof(char) == targetType)
			{
				if (BuiltInValueConverter.s_Char == null)
				{
					BuiltInValueConverter.s_Char = new BuiltInValueConverter<TypeConverter>(typeof(CharConverter), () => new CharConverter());
				}
				return BuiltInValueConverter.s_Char;
			}
			if (typeof(decimal) == targetType)
			{
				if (BuiltInValueConverter.s_Decimal == null)
				{
					BuiltInValueConverter.s_Decimal = new BuiltInValueConverter<TypeConverter>(typeof(DecimalConverter), () => new DecimalConverter());
				}
				return BuiltInValueConverter.s_Decimal;
			}
			if (typeof(TimeSpan) == targetType)
			{
				if (BuiltInValueConverter.s_TimeSpan == null)
				{
					BuiltInValueConverter.s_TimeSpan = new BuiltInValueConverter<TypeConverter>(typeof(TimeSpanConverter), () => new TimeSpanConverter());
				}
				return BuiltInValueConverter.s_TimeSpan;
			}
			if (typeof(Guid) == targetType)
			{
				if (BuiltInValueConverter.s_Guid == null)
				{
					BuiltInValueConverter.s_Guid = new BuiltInValueConverter<TypeConverter>(typeof(GuidConverter), () => new GuidConverter());
				}
				return BuiltInValueConverter.s_Guid;
			}
			if (typeof(Type).IsAssignableFrom(targetType))
			{
				if (BuiltInValueConverter.s_Type == null)
				{
					BuiltInValueConverter.s_Type = new BuiltInValueConverter<TypeConverter>(typeof(TypeTypeConverter), () => new TypeTypeConverter());
				}
				return BuiltInValueConverter.s_Type;
			}
			if (typeof(Type[]).IsAssignableFrom(targetType))
			{
				if (BuiltInValueConverter.s_TypeList == null)
				{
					BuiltInValueConverter.s_TypeList = new BuiltInValueConverter<TypeConverter>(typeof(System.Xaml.Replacements.TypeListConverter), () => new System.Xaml.Replacements.TypeListConverter());
				}
				return BuiltInValueConverter.s_TypeList;
			}
			if (typeof(DateTime) == targetType)
			{
				if (BuiltInValueConverter.s_DateTime == null)
				{
					BuiltInValueConverter.s_DateTime = new BuiltInValueConverter<TypeConverter>(typeof(DateTimeConverter2), () => new DateTimeConverter2());
				}
				return BuiltInValueConverter.s_DateTime;
			}
			if (typeof(DateTimeOffset) == targetType)
			{
				if (BuiltInValueConverter.s_DateTimeOffset == null)
				{
					BuiltInValueConverter.s_DateTimeOffset = new BuiltInValueConverter<TypeConverter>(typeof(DateTimeOffsetConverter2), () => new DateTimeOffsetConverter2());
				}
				return BuiltInValueConverter.s_DateTimeOffset;
			}
			if (typeof(CultureInfo).IsAssignableFrom(targetType))
			{
				if (BuiltInValueConverter.s_CultureInfo == null)
				{
					BuiltInValueConverter.s_CultureInfo = new BuiltInValueConverter<TypeConverter>(typeof(CultureInfoConverter), () => new CultureInfoConverter());
				}
				return BuiltInValueConverter.s_CultureInfo;
			}
			if (typeof(Delegate).IsAssignableFrom(targetType))
			{
				if (BuiltInValueConverter.s_Delegate == null)
				{
					BuiltInValueConverter.s_Delegate = new BuiltInValueConverter<TypeConverter>(typeof(EventConverter), () => new EventConverter());
				}
				return BuiltInValueConverter.s_Delegate;
			}
			if (typeof(Uri).IsAssignableFrom(targetType))
			{
				if (BuiltInValueConverter.s_Uri == null)
				{
					TypeConverter typeConverter = null;
					try
					{
						typeConverter = TypeDescriptor.GetConverter(typeof(Uri));
						if (typeConverter == null || !typeConverter.CanConvertFrom(typeof(string)) || !typeConverter.CanConvertFrom(typeof(Uri)) || !typeConverter.CanConvertTo(typeof(string)) || !typeConverter.CanConvertTo(typeof(Uri)) || !typeConverter.CanConvertTo(typeof(InstanceDescriptor)))
						{
							typeConverter = null;
						}
					}
					catch (NotSupportedException)
					{
					}
					if (typeConverter == null)
					{
						BuiltInValueConverter.s_Uri = new BuiltInValueConverter<TypeConverter>(typeof(TypeUriConverter), () => new TypeUriConverter());
					}
					else
					{
						BuiltInValueConverter.s_Uri = new BuiltInValueConverter<TypeConverter>(typeConverter.GetType(), () => TypeDescriptor.GetConverter(typeof(Uri)));
					}
				}
				return BuiltInValueConverter.s_Uri;
			}
			return null;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0002E06C File Offset: 0x0002CE6C
		internal static XamlValueConverter<ValueSerializer> GetValueSerializer(Type targetType)
		{
			if (typeof(string) == targetType)
			{
				if (BuiltInValueConverter.s_StringSerializer == null)
				{
					ValueSerializer stringSerializer = ValueSerializer.GetSerializerFor(typeof(string));
					BuiltInValueConverter.s_StringSerializer = new BuiltInValueConverter<ValueSerializer>(stringSerializer.GetType(), () => stringSerializer);
				}
				return BuiltInValueConverter.s_StringSerializer;
			}
			return null;
		}

		// Token: 0x04000318 RID: 792
		private static XamlValueConverter<TypeConverter> s_String;

		// Token: 0x04000319 RID: 793
		private static XamlValueConverter<TypeConverter> s_Object;

		// Token: 0x0400031A RID: 794
		private static XamlValueConverter<TypeConverter> s_Int32;

		// Token: 0x0400031B RID: 795
		private static XamlValueConverter<TypeConverter> s_Int16;

		// Token: 0x0400031C RID: 796
		private static XamlValueConverter<TypeConverter> s_Int64;

		// Token: 0x0400031D RID: 797
		private static XamlValueConverter<TypeConverter> s_UInt32;

		// Token: 0x0400031E RID: 798
		private static XamlValueConverter<TypeConverter> s_UInt16;

		// Token: 0x0400031F RID: 799
		private static XamlValueConverter<TypeConverter> s_UInt64;

		// Token: 0x04000320 RID: 800
		private static XamlValueConverter<TypeConverter> s_Boolean;

		// Token: 0x04000321 RID: 801
		private static XamlValueConverter<TypeConverter> s_Double;

		// Token: 0x04000322 RID: 802
		private static XamlValueConverter<TypeConverter> s_Single;

		// Token: 0x04000323 RID: 803
		private static XamlValueConverter<TypeConverter> s_Byte;

		// Token: 0x04000324 RID: 804
		private static XamlValueConverter<TypeConverter> s_SByte;

		// Token: 0x04000325 RID: 805
		private static XamlValueConverter<TypeConverter> s_Char;

		// Token: 0x04000326 RID: 806
		private static XamlValueConverter<TypeConverter> s_Decimal;

		// Token: 0x04000327 RID: 807
		private static XamlValueConverter<TypeConverter> s_TimeSpan;

		// Token: 0x04000328 RID: 808
		private static XamlValueConverter<TypeConverter> s_Guid;

		// Token: 0x04000329 RID: 809
		private static XamlValueConverter<TypeConverter> s_Type;

		// Token: 0x0400032A RID: 810
		private static XamlValueConverter<TypeConverter> s_TypeList;

		// Token: 0x0400032B RID: 811
		private static XamlValueConverter<TypeConverter> s_DateTime;

		// Token: 0x0400032C RID: 812
		private static XamlValueConverter<TypeConverter> s_DateTimeOffset;

		// Token: 0x0400032D RID: 813
		private static XamlValueConverter<TypeConverter> s_CultureInfo;

		// Token: 0x0400032E RID: 814
		private static XamlValueConverter<ValueSerializer> s_StringSerializer;

		// Token: 0x0400032F RID: 815
		private static XamlValueConverter<TypeConverter> s_Delegate;

		// Token: 0x04000330 RID: 816
		private static XamlValueConverter<TypeConverter> s_Uri;
	}
}
