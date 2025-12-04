using System;
using System.Reflection;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000536 RID: 1334
	internal class QilInvokeEarlyBound : QilTernary
	{
		// Token: 0x06003509 RID: 13577 RVA: 0x001788AA File Offset: 0x001774AA
		public QilInvokeEarlyBound(QilNodeType nodeType, QilNode name, QilNode method, QilNode arguments, XmlQueryType resultType) : base(nodeType, name, method, arguments)
		{
			this.xmlType = resultType;
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x0600350A RID: 13578 RVA: 0x001788BF File Offset: 0x001774BF
		public QilName Name
		{
			get
			{
				return (QilName)base.Left;
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x0600350B RID: 13579 RVA: 0x001788CC File Offset: 0x001774CC
		public MethodInfo ClrMethod
		{
			get
			{
				return (MethodInfo)((QilLiteral)base.Center).Value;
			}
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x0600350C RID: 13580 RVA: 0x001788E3 File Offset: 0x001774E3
		public QilList Arguments
		{
			get
			{
				return (QilList)base.Right;
			}
		}
	}
}
