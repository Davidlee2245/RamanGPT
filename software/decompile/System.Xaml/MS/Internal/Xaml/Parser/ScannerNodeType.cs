using System;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000CA RID: 202
	internal enum ScannerNodeType
	{
		// Token: 0x0400043F RID: 1087
		NONE,
		// Token: 0x04000440 RID: 1088
		ELEMENT,
		// Token: 0x04000441 RID: 1089
		EMPTYELEMENT,
		// Token: 0x04000442 RID: 1090
		ATTRIBUTE,
		// Token: 0x04000443 RID: 1091
		DIRECTIVE,
		// Token: 0x04000444 RID: 1092
		PREFIXDEFINITION,
		// Token: 0x04000445 RID: 1093
		PROPERTYELEMENT,
		// Token: 0x04000446 RID: 1094
		EMPTYPROPERTYELEMENT,
		// Token: 0x04000447 RID: 1095
		TEXT,
		// Token: 0x04000448 RID: 1096
		ENDTAG
	}
}
