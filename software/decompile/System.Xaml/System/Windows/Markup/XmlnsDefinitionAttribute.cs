using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x020000AD RID: 173
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class XmlnsDefinitionAttribute : Attribute
	{
		// Token: 0x06000758 RID: 1880 RVA: 0x00033023 File Offset: 0x00031E23
		public XmlnsDefinitionAttribute(string xmlNamespace, string clrNamespace)
		{
			if (xmlNamespace == null)
			{
				throw new ArgumentNullException("xmlNamespace");
			}
			this.XmlNamespace = xmlNamespace;
			if (clrNamespace == null)
			{
				throw new ArgumentNullException("clrNamespace");
			}
			this.ClrNamespace = clrNamespace;
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00033057 File Offset: 0x00031E57
		public string XmlNamespace { get; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x0003305F File Offset: 0x00031E5F
		public string ClrNamespace { get; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00033067 File Offset: 0x00031E67
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x0003306F File Offset: 0x00031E6F
		public string AssemblyName { get; set; }
	}
}
