using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000040 RID: 64
	internal abstract class ResetableIterator : XPathNodeIterator
	{
		// Token: 0x0600019A RID: 410 RVA: 0x00074707 File Offset: 0x00073307
		public ResetableIterator()
		{
			this.count = -1;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00074716 File Offset: 0x00073316
		protected ResetableIterator(ResetableIterator other)
		{
			this.count = other.count;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0007472A File Offset: 0x0007332A
		protected void ResetCount()
		{
			this.count = -1;
		}

		// Token: 0x0600019D RID: 413
		public abstract void Reset();

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600019E RID: 414
		public abstract override int CurrentPosition { get; }
	}
}
