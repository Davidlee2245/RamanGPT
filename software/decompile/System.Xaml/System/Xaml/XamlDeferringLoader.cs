using System;

namespace System.Xaml
{
	// Token: 0x0200003A RID: 58
	public abstract class XamlDeferringLoader
	{
		// Token: 0x060001F4 RID: 500
		public abstract object Load(XamlReader xamlReader, IServiceProvider serviceProvider);

		// Token: 0x060001F5 RID: 501
		public abstract XamlReader Save(object value, IServiceProvider serviceProvider);
	}
}
