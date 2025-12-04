using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000535 RID: 1333
	internal class QilInvoke : QilBinary
	{
		// Token: 0x06003506 RID: 13574 RVA: 0x00177141 File Offset: 0x00175D41
		public QilInvoke(QilNodeType nodeType, QilNode function, QilNode arguments) : base(nodeType, function, arguments)
		{
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06003507 RID: 13575 RVA: 0x0017889D File Offset: 0x0017749D
		public QilFunction Function
		{
			get
			{
				return (QilFunction)base.Left;
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06003508 RID: 13576 RVA: 0x00177154 File Offset: 0x00175D54
		public QilList Arguments
		{
			get
			{
				return (QilList)base.Right;
			}
		}
	}
}
