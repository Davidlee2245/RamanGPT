using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000531 RID: 1329
	internal class QilDataSource : QilBinary
	{
		// Token: 0x06003472 RID: 13426 RVA: 0x00177141 File Offset: 0x00175D41
		public QilDataSource(QilNodeType nodeType, QilNode name, QilNode baseUri) : base(nodeType, name, baseUri)
		{
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06003473 RID: 13427 RVA: 0x0017714C File Offset: 0x00175D4C
		public QilNode Name
		{
			get
			{
				return base.Left;
			}
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06003474 RID: 13428 RVA: 0x00177287 File Offset: 0x00175E87
		public QilNode BaseUri
		{
			get
			{
				return base.Right;
			}
		}
	}
}
