using System;

namespace System.Windows.Markup
{
	// Token: 0x020000A8 RID: 168
	[AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = false)]
	public sealed class XamlSetTypeConverterAttribute : Attribute
	{
		// Token: 0x0600073D RID: 1853 RVA: 0x00032E91 File Offset: 0x00031C91
		public XamlSetTypeConverterAttribute(string xamlSetTypeConverterHandler)
		{
			this.XamlSetTypeConverterHandler = xamlSetTypeConverterHandler;
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x00032EA0 File Offset: 0x00031CA0
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x00032EA8 File Offset: 0x00031CA8
		public string XamlSetTypeConverterHandler { get; private set; }
	}
}
