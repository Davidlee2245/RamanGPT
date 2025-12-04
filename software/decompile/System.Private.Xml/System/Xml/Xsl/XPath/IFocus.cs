using System;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.XPath
{
	// Token: 0x020004B9 RID: 1209
	internal interface IFocus
	{
		// Token: 0x060030C0 RID: 12480
		QilNode GetCurrent();

		// Token: 0x060030C1 RID: 12481
		QilNode GetPosition();

		// Token: 0x060030C2 RID: 12482
		QilNode GetLast();
	}
}
