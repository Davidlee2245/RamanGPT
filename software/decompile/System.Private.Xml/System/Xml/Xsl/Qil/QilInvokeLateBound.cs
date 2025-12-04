using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000537 RID: 1335
	internal class QilInvokeLateBound : QilBinary
	{
		// Token: 0x0600350D RID: 13581 RVA: 0x00177141 File Offset: 0x00175D41
		public QilInvokeLateBound(QilNodeType nodeType, QilNode name, QilNode arguments) : base(nodeType, name, arguments)
		{
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x0600350E RID: 13582 RVA: 0x001788F0 File Offset: 0x001774F0
		public QilName Name
		{
			get
			{
				return (QilName)base.Left;
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x0600350F RID: 13583 RVA: 0x00177154 File Offset: 0x00175D54
		public QilList Arguments
		{
			get
			{
				return (QilList)base.Right;
			}
		}
	}
}
