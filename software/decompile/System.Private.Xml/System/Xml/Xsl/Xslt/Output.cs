using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000406 RID: 1030
	internal class Output
	{
		// Token: 0x06002A7A RID: 10874 RVA: 0x00147D08 File Offset: 0x00146908
		public Output()
		{
			this.Settings = new XmlWriterSettings();
			this.Settings.OutputMethod = XmlOutputMethod.AutoDetect;
			this.Settings.AutoXmlDeclaration = true;
			this.Settings.ConformanceLevel = ConformanceLevel.Auto;
			this.Settings.MergeCDataSections = true;
		}

		// Token: 0x04001760 RID: 5984
		public XmlWriterSettings Settings;

		// Token: 0x04001761 RID: 5985
		public string Version;

		// Token: 0x04001762 RID: 5986
		public string Encoding;

		// Token: 0x04001763 RID: 5987
		public XmlQualifiedName Method;

		// Token: 0x04001764 RID: 5988
		public int MethodPrec = int.MinValue;

		// Token: 0x04001765 RID: 5989
		public int VersionPrec = int.MinValue;

		// Token: 0x04001766 RID: 5990
		public int EncodingPrec = int.MinValue;

		// Token: 0x04001767 RID: 5991
		public int OmitXmlDeclarationPrec = int.MinValue;

		// Token: 0x04001768 RID: 5992
		public int StandalonePrec = int.MinValue;

		// Token: 0x04001769 RID: 5993
		public int DocTypePublicPrec = int.MinValue;

		// Token: 0x0400176A RID: 5994
		public int DocTypeSystemPrec = int.MinValue;

		// Token: 0x0400176B RID: 5995
		public int IndentPrec = int.MinValue;

		// Token: 0x0400176C RID: 5996
		public int MediaTypePrec = int.MinValue;
	}
}
