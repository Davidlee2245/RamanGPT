using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000544 RID: 1348
	internal abstract class QilReplaceVisitor : QilVisitor
	{
		// Token: 0x0600364C RID: 13900 RVA: 0x00179AAA File Offset: 0x001786AA
		public QilReplaceVisitor(QilFactory f)
		{
			this.f = f;
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x00179ABC File Offset: 0x001786BC
		protected override QilNode VisitChildren(QilNode parent)
		{
			XmlQueryType xmlType = parent.XmlType;
			bool flag = false;
			for (int i = 0; i < parent.Count; i++)
			{
				QilNode qilNode = parent[i];
				XmlQueryType xmlQueryType = (qilNode != null) ? qilNode.XmlType : null;
				QilNode qilNode2;
				if (this.IsReference(parent, i))
				{
					qilNode2 = this.VisitReference(qilNode);
				}
				else
				{
					qilNode2 = this.Visit(qilNode);
				}
				if (qilNode != qilNode2 || (qilNode2 != null && xmlQueryType != qilNode2.XmlType))
				{
					flag = true;
					parent[i] = qilNode2;
				}
			}
			if (flag)
			{
				this.RecalculateType(parent, xmlType);
			}
			return parent;
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x00179B44 File Offset: 0x00178744
		protected virtual void RecalculateType(QilNode node, XmlQueryType oldType)
		{
			XmlQueryType xmlType = this.f.TypeChecker.Check(node);
			node.XmlType = xmlType;
		}

		// Token: 0x04001E03 RID: 7683
		protected QilFactory f;
	}
}
