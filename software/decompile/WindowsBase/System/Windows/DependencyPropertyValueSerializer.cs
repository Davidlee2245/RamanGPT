using System;
using System.Collections.Generic;
using System.Windows.Markup;

namespace System.Windows
{
	// Token: 0x0200014C RID: 332
	internal class DependencyPropertyValueSerializer : ValueSerializer
	{
		// Token: 0x06000C1D RID: 3101 RVA: 0x0004E67D File Offset: 0x0004CC7D
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return ValueSerializer.GetSerializerFor(typeof(Type), context) != null;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0004E67D File Offset: 0x0004CC7D
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return ValueSerializer.GetSerializerFor(typeof(Type), context) != null;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0004E694 File Offset: 0x0004CC94
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			DependencyProperty dependencyProperty = value as DependencyProperty;
			if (dependencyProperty != null)
			{
				ValueSerializer serializerFor = ValueSerializer.GetSerializerFor(typeof(Type), context);
				if (serializerFor != null)
				{
					return serializerFor.ConvertToString(dependencyProperty.OwnerType, context) + "." + dependencyProperty.Name;
				}
			}
			throw base.GetConvertToException(value, typeof(string));
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0004E6F0 File Offset: 0x0004CCF0
		public override IEnumerable<Type> TypeReferences(object value, IValueSerializerContext context)
		{
			DependencyProperty dependencyProperty = value as DependencyProperty;
			if (dependencyProperty != null)
			{
				return new Type[]
				{
					dependencyProperty.OwnerType
				};
			}
			return base.TypeReferences(value, context);
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0004E720 File Offset: 0x0004CD20
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			ValueSerializer serializerFor = ValueSerializer.GetSerializerFor(typeof(Type), context);
			if (serializerFor != null)
			{
				int num = value.IndexOf('.');
				if (num >= 0)
				{
					string text = value.Substring(0, num - 1);
					Type type = serializerFor.ConvertFromString(text, context) as Type;
					if (type != null)
					{
						return DependencyProperty.FromName(text, type);
					}
				}
			}
			throw base.GetConvertFromException(value);
		}
	}
}
