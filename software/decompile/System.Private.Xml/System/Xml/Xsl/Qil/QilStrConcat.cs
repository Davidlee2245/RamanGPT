using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000547 RID: 1351
	internal class QilStrConcat : QilBinary
	{
		// Token: 0x06003658 RID: 13912 RVA: 0x00177141 File Offset: 0x00175D41
		public QilStrConcat(QilNodeType nodeType, QilNode delimiter, QilNode values) : base(nodeType, delimiter, values)
		{
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06003659 RID: 13913 RVA: 0x0017714C File Offset: 0x00175D4C
		public QilNode Delimiter
		{
			get
			{
				return base.Left;
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x0600365A RID: 13914 RVA: 0x00177287 File Offset: 0x00175E87
		public QilNode Values
		{
			get
			{
				return base.Right;
			}
		}
	}
}
