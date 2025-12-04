using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200046E RID: 1134
	internal abstract class Event
	{
		// Token: 0x06002E51 RID: 11857 RVA: 0x00070D8A File Offset: 0x0006F98A
		public virtual void ReplaceNamespaceAlias(Compiler compiler)
		{
		}

		// Token: 0x06002E52 RID: 11858
		public abstract bool Output(Processor processor, ActionFrame frame);
	}
}
