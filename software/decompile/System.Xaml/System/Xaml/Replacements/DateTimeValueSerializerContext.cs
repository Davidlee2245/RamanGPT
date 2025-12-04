using System;
using System.ComponentModel;
using System.Windows.Markup;

namespace System.Xaml.Replacements
{
	// Token: 0x0200005F RID: 95
	internal class DateTimeValueSerializerContext : IValueSerializerContext, ITypeDescriptorContext, IServiceProvider
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x00020633 File Offset: 0x0001F433
		public ValueSerializer GetValueSerializerFor(PropertyDescriptor descriptor)
		{
			return null;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00020633 File Offset: 0x0001F433
		public ValueSerializer GetValueSerializerFor(Type type)
		{
			return null;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00020633 File Offset: 0x0001F433
		public IContainer Container
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00020633 File Offset: 0x0001F433
		public object Instance
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0002A836 File Offset: 0x00029636
		public void OnComponentChanged()
		{
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00019ACB File Offset: 0x000188CB
		public bool OnComponentChanging()
		{
			return false;
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00020633 File Offset: 0x0001F433
		public PropertyDescriptor PropertyDescriptor
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00020633 File Offset: 0x0001F433
		public object GetService(Type serviceType)
		{
			return null;
		}
	}
}
