using System;
using System.ComponentModel;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004DC RID: 1244
	[EditorBrowsable(EditorBrowsableState.Never)]
	public enum SetIteratorResult
	{
		// Token: 0x04001C13 RID: 7187
		NoMoreNodes,
		// Token: 0x04001C14 RID: 7188
		InitRightIterator,
		// Token: 0x04001C15 RID: 7189
		NeedLeftNode,
		// Token: 0x04001C16 RID: 7190
		NeedRightNode,
		// Token: 0x04001C17 RID: 7191
		HaveCurrentNode
	}
}
