using System;
using System.ComponentModel;
using System.Globalization;
using System.Xaml.Schema;

namespace System.Xaml
{
	// Token: 0x0200000B RID: 11
	internal class EventConverter : TypeConverter
	{
		// Token: 0x0600003B RID: 59 RVA: 0x0001A39C File Offset: 0x0001919C
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0001A3BC File Offset: 0x000191BC
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				object obj = null;
				Type type = null;
				EventConverter.GetRootObjectAndDelegateType(context, out obj, out type);
				if (obj != null && type != null)
				{
					return SafeReflectionInvoker.CreateDelegate(type, obj, text);
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x0001A400 File Offset: 0x00019200
		internal static void GetRootObjectAndDelegateType(ITypeDescriptorContext context, out object rootObject, out Type delegateType)
		{
			rootObject = null;
			delegateType = null;
			if (context == null)
			{
				return;
			}
			IRootObjectProvider rootObjectProvider = context.GetService(typeof(IRootObjectProvider)) as IRootObjectProvider;
			if (rootObjectProvider == null)
			{
				return;
			}
			rootObject = rootObjectProvider.RootObject;
			IDestinationTypeProvider destinationTypeProvider = context.GetService(typeof(IDestinationTypeProvider)) as IDestinationTypeProvider;
			if (destinationTypeProvider == null)
			{
				return;
			}
			delegateType = destinationTypeProvider.GetDestinationType();
		}
	}
}
