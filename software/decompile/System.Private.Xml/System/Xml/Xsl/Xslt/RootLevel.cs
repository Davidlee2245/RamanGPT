using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000403 RID: 1027
	internal class RootLevel : StylesheetLevel
	{
		// Token: 0x06002A5E RID: 10846 RVA: 0x001475A4 File Offset: 0x001461A4
		public RootLevel(Stylesheet principal)
		{
			this.Imports = new Stylesheet[]
			{
				principal
			};
		}
	}
}
