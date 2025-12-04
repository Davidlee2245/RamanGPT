using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x02000094 RID: 148
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public interface IValueSerializerContext : ITypeDescriptorContext, IServiceProvider
	{
		// Token: 0x060006E8 RID: 1768
		ValueSerializer GetValueSerializerFor(Type type);

		// Token: 0x060006E9 RID: 1769
		ValueSerializer GetValueSerializerFor(PropertyDescriptor descriptor);
	}
}
