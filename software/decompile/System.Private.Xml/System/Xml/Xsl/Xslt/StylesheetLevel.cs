using System;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000427 RID: 1063
	internal class StylesheetLevel
	{
		// Token: 0x04001883 RID: 6275
		public Stylesheet[] Imports;

		// Token: 0x04001884 RID: 6276
		public Dictionary<QilName, XslFlags> ModeFlags = new Dictionary<QilName, XslFlags>();

		// Token: 0x04001885 RID: 6277
		public Dictionary<QilName, List<QilFunction>> ApplyFunctions = new Dictionary<QilName, List<QilFunction>>();
	}
}
