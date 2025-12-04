using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;

namespace System.Windows.Markup
{
	// Token: 0x0200009F RID: 159
	internal class StaticExtensionConverter : TypeConverter
	{
		// Token: 0x06000710 RID: 1808 RVA: 0x000327DA File Offset: 0x000315DA
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000327F8 File Offset: 0x000315F8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (!(destinationType == typeof(InstanceDescriptor)))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			StaticExtension staticExtension = value as StaticExtension;
			if (staticExtension == null)
			{
				throw new ArgumentException(SR.Get("MustBeOfType", new object[]
				{
					"value",
					"StaticExtension"
				}));
			}
			return new InstanceDescriptor(typeof(StaticExtension).GetConstructor(new Type[]
			{
				typeof(string)
			}), new object[]
			{
				staticExtension.Member
			});
		}
	}
}
