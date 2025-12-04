using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000548 RID: 1352
	internal class QilTargetType : QilBinary
	{
		// Token: 0x0600365B RID: 13915 RVA: 0x00177141 File Offset: 0x00175D41
		public QilTargetType(QilNodeType nodeType, QilNode expr, QilNode targetType) : base(nodeType, expr, targetType)
		{
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x0600365C RID: 13916 RVA: 0x0017714C File Offset: 0x00175D4C
		public QilNode Source
		{
			get
			{
				return base.Left;
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x0600365D RID: 13917 RVA: 0x00179E38 File Offset: 0x00178A38
		public XmlQueryType TargetType
		{
			get
			{
				return (XmlQueryType)((QilLiteral)base.Right).Value;
			}
		}
	}
}
