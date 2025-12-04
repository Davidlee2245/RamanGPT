using System;

namespace System.Windows.Markup
{
	// Token: 0x020000A6 RID: 166
	[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
	public sealed class XamlSetMarkupExtensionAttribute : Attribute
	{
		// Token: 0x06000730 RID: 1840 RVA: 0x00032DB9 File Offset: 0x00031BB9
		public XamlSetMarkupExtensionAttribute(string xamlSetMarkupExtensionHandler)
		{
			this.XamlSetMarkupExtensionHandler = xamlSetMarkupExtensionHandler;
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x00032DC8 File Offset: 0x00031BC8
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00032DD0 File Offset: 0x00031BD0
		public string XamlSetMarkupExtensionHandler { get; private set; }
	}
}
