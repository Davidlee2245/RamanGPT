using System;
using System.Xaml;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000E2 RID: 226
	internal class XamlObjectWriterFactory : IXamlObjectWriterFactory
	{
		// Token: 0x06000A89 RID: 2697 RVA: 0x0003C928 File Offset: 0x0003B728
		public XamlObjectWriterFactory(ObjectWriterContext context)
		{
			this._savedContext = context.GetSavedContext(SavedContextType.Template);
			this._parentSettings = context.ServiceProvider_GetSettings();
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0003C949 File Offset: 0x0003B749
		public XamlObjectWriter GetXamlObjectWriter(XamlObjectWriterSettings settings)
		{
			return new XamlObjectWriter(this._savedContext, settings);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0003C957 File Offset: 0x0003B757
		public XamlObjectWriterSettings GetParentSettings()
		{
			return new XamlObjectWriterSettings(this._parentSettings);
		}

		// Token: 0x040004DD RID: 1245
		private XamlSavedContext _savedContext;

		// Token: 0x040004DE RID: 1246
		private XamlObjectWriterSettings _parentSettings;
	}
}
