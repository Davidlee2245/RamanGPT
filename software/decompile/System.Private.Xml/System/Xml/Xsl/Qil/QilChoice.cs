using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200052F RID: 1327
	internal class QilChoice : QilBinary
	{
		// Token: 0x06003466 RID: 13414 RVA: 0x00177141 File Offset: 0x00175D41
		public QilChoice(QilNodeType nodeType, QilNode expression, QilNode branches) : base(nodeType, expression, branches)
		{
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06003467 RID: 13415 RVA: 0x0017714C File Offset: 0x00175D4C
		public QilNode Expression
		{
			get
			{
				return base.Left;
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06003468 RID: 13416 RVA: 0x00177154 File Offset: 0x00175D54
		public QilList Branches
		{
			get
			{
				return (QilList)base.Right;
			}
		}
	}
}
