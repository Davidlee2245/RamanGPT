using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;

namespace System.Windows.Markup
{
	// Token: 0x020000A2 RID: 162
	internal class TypeExtensionConverter : TypeConverter
	{
		// Token: 0x0600071C RID: 1820 RVA: 0x000327DA File Offset: 0x000315DA
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x000329E8 File Offset: 0x000317E8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (!(destinationType == typeof(InstanceDescriptor)))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			TypeExtension typeExtension = value as TypeExtension;
			if (typeExtension == null)
			{
				throw new ArgumentException(SR.Get("MustBeOfType", new object[]
				{
					"value",
					"TypeExtension"
				}));
			}
			return new InstanceDescriptor(typeof(TypeExtension).GetConstructor(new Type[]
			{
				typeof(Type)
			}), new object[]
			{
				typeExtension.Type
			});
		}
	}
}
