using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xaml;
using System.Xaml.Replacements;
using MS.Internal.Serialization;

namespace System.Windows.Markup
{
	// Token: 0x020000A4 RID: 164
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class ValueSerializer
	{
		// Token: 0x06000722 RID: 1826 RVA: 0x00019ACB File Offset: 0x000188CB
		public virtual bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return false;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00019ACB File Offset: 0x000188CB
		public virtual bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return false;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00032A91 File Offset: 0x00031891
		public virtual string ConvertToString(object value, IValueSerializerContext context)
		{
			throw this.GetConvertToException(value, typeof(string));
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00032AA4 File Offset: 0x000318A4
		public virtual object ConvertFromString(string value, IValueSerializerContext context)
		{
			throw this.GetConvertFromException(value);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00032AAD File Offset: 0x000318AD
		public virtual IEnumerable<Type> TypeReferences(object value, IValueSerializerContext context)
		{
			return ValueSerializer.Empty;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00032AB4 File Offset: 0x000318B4
		public static ValueSerializer GetSerializerFor(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			object obj = ValueSerializer._valueSerializers[type];
			if (obj == null)
			{
				ValueSerializerAttribute valueSerializerAttribute = TypeDescriptor.GetAttributes(type)[typeof(ValueSerializerAttribute)] as ValueSerializerAttribute;
				ValueSerializer valueSerializer = null;
				if (valueSerializerAttribute != null)
				{
					valueSerializer = (ValueSerializer)Activator.CreateInstance(valueSerializerAttribute.ValueSerializerType);
				}
				if (valueSerializer == null)
				{
					if (type == typeof(string))
					{
						valueSerializer = new StringValueSerializer();
					}
					else
					{
						TypeConverter typeConverter = TypeConverterHelper.GetTypeConverter(type);
						if (typeConverter.GetType() == typeof(DateTimeConverter2))
						{
							valueSerializer = new DateTimeValueSerializer();
						}
						else if (typeConverter.CanConvertTo(typeof(string)) && typeConverter.CanConvertFrom(typeof(string)) && !(typeConverter is ReferenceConverter))
						{
							valueSerializer = new TypeConverterValueSerializer(typeConverter);
						}
					}
				}
				object valueSerializersLock = ValueSerializer._valueSerializersLock;
				lock (valueSerializersLock)
				{
					ValueSerializer._valueSerializers[type] = ((valueSerializer == null) ? ValueSerializer._valueSerializersLock : valueSerializer);
				}
				return valueSerializer;
			}
			if (obj != ValueSerializer._valueSerializersLock)
			{
				return obj as ValueSerializer;
			}
			return null;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00032BE4 File Offset: 0x000319E4
		public static ValueSerializer GetSerializerFor(PropertyDescriptor descriptor)
		{
			if (descriptor == null)
			{
				throw new ArgumentNullException("descriptor");
			}
			ValueSerializerAttribute valueSerializerAttribute = descriptor.Attributes[typeof(ValueSerializerAttribute)] as ValueSerializerAttribute;
			ValueSerializer valueSerializer;
			if (valueSerializerAttribute != null)
			{
				valueSerializer = (ValueSerializer)Activator.CreateInstance(valueSerializerAttribute.ValueSerializerType);
			}
			else
			{
				valueSerializer = ValueSerializer.GetSerializerFor(descriptor.PropertyType);
				if (valueSerializer == null || valueSerializer is TypeConverterValueSerializer)
				{
					TypeConverter converter = descriptor.Converter;
					if (converter != null && converter.CanConvertTo(typeof(string)) && converter.CanConvertFrom(typeof(string)) && !(converter is ReferenceConverter))
					{
						valueSerializer = new TypeConverterValueSerializer(converter);
					}
				}
			}
			return valueSerializer;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00032C88 File Offset: 0x00031A88
		public static ValueSerializer GetSerializerFor(Type type, IValueSerializerContext context)
		{
			if (context != null)
			{
				ValueSerializer valueSerializerFor = context.GetValueSerializerFor(type);
				if (valueSerializerFor != null)
				{
					return valueSerializerFor;
				}
			}
			return ValueSerializer.GetSerializerFor(type);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00032CAC File Offset: 0x00031AAC
		public static ValueSerializer GetSerializerFor(PropertyDescriptor descriptor, IValueSerializerContext context)
		{
			if (context != null)
			{
				ValueSerializer valueSerializerFor = context.GetValueSerializerFor(descriptor);
				if (valueSerializerFor != null)
				{
					return valueSerializerFor;
				}
			}
			return ValueSerializer.GetSerializerFor(descriptor);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00032CD0 File Offset: 0x00031AD0
		protected Exception GetConvertToException(object value, Type destinationType)
		{
			string text;
			if (value == null)
			{
				text = SR.Get("ToStringNull");
			}
			else
			{
				text = value.GetType().FullName;
			}
			return new NotSupportedException(SR.Get("ConvertToException", new object[]
			{
				base.GetType().Name,
				text,
				destinationType.FullName
			}));
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00032D2C File Offset: 0x00031B2C
		protected Exception GetConvertFromException(object value)
		{
			string text;
			if (value == null)
			{
				text = SR.Get("ToStringNull");
			}
			else
			{
				text = value.GetType().FullName;
			}
			return new NotSupportedException(SR.Get("ConvertFromException", new object[]
			{
				base.GetType().Name,
				text
			}));
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00032D7C File Offset: 0x00031B7C
		private static void TypeDescriptorRefreshed(RefreshEventArgs args)
		{
			ValueSerializer._valueSerializers = new Hashtable();
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00032D88 File Offset: 0x00031B88
		static ValueSerializer()
		{
			TypeDescriptor.Refreshed += ValueSerializer.TypeDescriptorRefreshed;
		}

		// Token: 0x040003AA RID: 938
		private static List<Type> Empty = new List<Type>();

		// Token: 0x040003AB RID: 939
		private static object _valueSerializersLock = new object();

		// Token: 0x040003AC RID: 940
		private static Hashtable _valueSerializers = new Hashtable();
	}
}
