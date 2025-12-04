using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x020000AE RID: 174
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class XmlnsPrefixAttribute : Attribute
	{
		// Token: 0x0600075D RID: 1885 RVA: 0x00033078 File Offset: 0x00031E78
		public XmlnsPrefixAttribute(string xmlNamespace, string prefix)
		{
			if (xmlNamespace == null)
			{
				throw new ArgumentNullException("xmlNamespace");
			}
			this.XmlNamespace = xmlNamespace;
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			this.Prefix = prefix;
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x000330AC File Offset: 0x00031EAC
		public string XmlNamespace { get; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x000330B4 File Offset: 0x00031EB4
		public string Prefix { get; }
	}
}
