using System;

namespace System.Xaml
{
	// Token: 0x0200004B RID: 75
	public class XamlSchemaContextSettings
	{
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00024C40 File Offset: 0x00023A40
		// (set) Token: 0x0600033A RID: 826 RVA: 0x00024C48 File Offset: 0x00023A48
		public bool SupportMarkupExtensionsWithDuplicateArity { get; set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00024C51 File Offset: 0x00023A51
		// (set) Token: 0x0600033C RID: 828 RVA: 0x00024C59 File Offset: 0x00023A59
		public bool FullyQualifyAssemblyNamesInClrNamespaces { get; set; }

		// Token: 0x0600033D RID: 829 RVA: 0x0001A070 File Offset: 0x00018E70
		public XamlSchemaContextSettings()
		{
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00024C62 File Offset: 0x00023A62
		public XamlSchemaContextSettings(XamlSchemaContextSettings settings)
		{
			if (settings != null)
			{
				this.SupportMarkupExtensionsWithDuplicateArity = settings.SupportMarkupExtensionsWithDuplicateArity;
				this.FullyQualifyAssemblyNamesInClrNamespaces = settings.FullyQualifyAssemblyNamesInClrNamespaces;
			}
		}
	}
}
