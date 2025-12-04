using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200053B RID: 1339
	internal class QilLoop : QilBinary
	{
		// Token: 0x06003527 RID: 13607 RVA: 0x00177141 File Offset: 0x00175D41
		public QilLoop(QilNodeType nodeType, QilNode variable, QilNode body) : base(nodeType, variable, body)
		{
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06003528 RID: 13608 RVA: 0x00178BF8 File Offset: 0x001777F8
		public QilIterator Variable
		{
			get
			{
				return (QilIterator)base.Left;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06003529 RID: 13609 RVA: 0x00177287 File Offset: 0x00175E87
		// (set) Token: 0x0600352A RID: 13610 RVA: 0x00178C05 File Offset: 0x00177805
		public QilNode Body
		{
			get
			{
				return base.Right;
			}
			set
			{
				base.Right = value;
			}
		}
	}
}
