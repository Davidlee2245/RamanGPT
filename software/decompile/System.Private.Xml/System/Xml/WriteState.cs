using System;

namespace System.Xml
{
	// Token: 0x0200020F RID: 527
	public enum WriteState
	{
		// Token: 0x04000BC7 RID: 3015
		Start,
		// Token: 0x04000BC8 RID: 3016
		Prolog,
		// Token: 0x04000BC9 RID: 3017
		Element,
		// Token: 0x04000BCA RID: 3018
		Attribute,
		// Token: 0x04000BCB RID: 3019
		Content,
		// Token: 0x04000BCC RID: 3020
		Closed,
		// Token: 0x04000BCD RID: 3021
		Error
	}
}
