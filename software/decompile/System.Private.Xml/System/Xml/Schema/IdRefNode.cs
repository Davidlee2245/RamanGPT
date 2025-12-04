using System;

namespace System.Xml.Schema
{
	// Token: 0x020003B3 RID: 947
	internal class IdRefNode
	{
		// Token: 0x060025BF RID: 9663 RVA: 0x0012A2B9 File Offset: 0x00128EB9
		internal IdRefNode(IdRefNode next, string id, int lineNo, int linePos)
		{
			this.Id = id;
			this.LineNo = lineNo;
			this.LinePos = linePos;
			this.Next = next;
		}

		// Token: 0x0400148B RID: 5259
		internal string Id;

		// Token: 0x0400148C RID: 5260
		internal int LineNo;

		// Token: 0x0400148D RID: 5261
		internal int LinePos;

		// Token: 0x0400148E RID: 5262
		internal IdRefNode Next;
	}
}
