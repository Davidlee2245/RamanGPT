using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000546 RID: 1350
	internal class QilSortKey : QilBinary
	{
		// Token: 0x06003655 RID: 13909 RVA: 0x00177141 File Offset: 0x00175D41
		public QilSortKey(QilNodeType nodeType, QilNode key, QilNode collation) : base(nodeType, key, collation)
		{
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06003656 RID: 13910 RVA: 0x0017714C File Offset: 0x00175D4C
		public QilNode Key
		{
			get
			{
				return base.Left;
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06003657 RID: 13911 RVA: 0x00177287 File Offset: 0x00175E87
		public QilNode Collation
		{
			get
			{
				return base.Right;
			}
		}
	}
}
