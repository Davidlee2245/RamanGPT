using System;
using System.ComponentModel;

namespace System.Windows.Markup
{
	// Token: 0x020001AC RID: 428
	internal class DateTimeValueSerializerContext : IValueSerializerContext, ITypeDescriptorContext, IServiceProvider
	{
		// Token: 0x06001084 RID: 4228 RVA: 0x0004C95B File Offset: 0x0004AF5B
		public ValueSerializer GetValueSerializerFor(PropertyDescriptor descriptor)
		{
			return null;
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x0004C95B File Offset: 0x0004AF5B
		public ValueSerializer GetValueSerializerFor(Type type)
		{
			return null;
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x0004C95B File Offset: 0x0004AF5B
		public IContainer Container
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x0004C95B File Offset: 0x0004AF5B
		public object Instance
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x0002771B File Offset: 0x00025D1B
		public void OnComponentChanged()
		{
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x000312DA File Offset: 0x0002F8DA
		public bool OnComponentChanging()
		{
			return false;
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x0004C95B File Offset: 0x0004AF5B
		public PropertyDescriptor PropertyDescriptor
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x0004C95B File Offset: 0x0004AF5B
		public object GetService(Type serviceType)
		{
			return null;
		}
	}
}
