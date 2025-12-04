using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000450 RID: 1104
	internal abstract class Action
	{
		// Token: 0x06002D2D RID: 11565
		internal abstract void Execute(Processor processor, ActionFrame frame);

		// Token: 0x06002D2E RID: 11566 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void ReplaceNamespaceAlias(Compiler compiler)
		{
		}
	}
}
