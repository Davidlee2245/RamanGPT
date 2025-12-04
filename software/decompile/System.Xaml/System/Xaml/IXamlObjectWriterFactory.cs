using System;

namespace System.Xaml
{
	// Token: 0x02000025 RID: 37
	public interface IXamlObjectWriterFactory
	{
		// Token: 0x06000146 RID: 326
		XamlObjectWriterSettings GetParentSettings();

		// Token: 0x06000147 RID: 327
		XamlObjectWriter GetXamlObjectWriter(XamlObjectWriterSettings settings);
	}
}
