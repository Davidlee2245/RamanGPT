using System;
using System.Collections.Generic;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000545 RID: 1349
	internal class QilScopedVisitor : QilVisitor
	{
		// Token: 0x0600364F RID: 13903 RVA: 0x00070D8A File Offset: 0x0006F98A
		protected virtual void BeginScope(QilNode node)
		{
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x00070D8A File Offset: 0x0006F98A
		protected virtual void EndScope(QilNode node)
		{
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x00179B6C File Offset: 0x0017876C
		protected virtual void BeforeVisit(QilNode node)
		{
			QilNodeType nodeType = node.NodeType;
			if (nodeType != QilNodeType.QilExpression)
			{
				if (nodeType - QilNodeType.Loop <= 2)
				{
					goto IL_FE;
				}
				if (nodeType != QilNodeType.Function)
				{
					return;
				}
			}
			else
			{
				QilExpression qilExpression = (QilExpression)node;
				foreach (QilNode node2 in qilExpression.GlobalParameterList)
				{
					this.BeginScope(node2);
				}
				foreach (QilNode node3 in qilExpression.GlobalVariableList)
				{
					this.BeginScope(node3);
				}
				using (IEnumerator<QilNode> enumerator3 = qilExpression.FunctionList.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						QilNode node4 = enumerator3.Current;
						this.BeginScope(node4);
					}
					return;
				}
			}
			using (IEnumerator<QilNode> enumerator4 = ((QilFunction)node).Arguments.GetEnumerator())
			{
				while (enumerator4.MoveNext())
				{
					QilNode node5 = enumerator4.Current;
					this.BeginScope(node5);
				}
				return;
			}
			IL_FE:
			this.BeginScope(((QilLoop)node).Variable);
		}

		// Token: 0x06003652 RID: 13906 RVA: 0x00179CBC File Offset: 0x001788BC
		protected virtual void AfterVisit(QilNode node)
		{
			QilNodeType nodeType = node.NodeType;
			if (nodeType != QilNodeType.QilExpression)
			{
				if (nodeType - QilNodeType.Loop <= 2)
				{
					goto IL_FE;
				}
				if (nodeType != QilNodeType.Function)
				{
					return;
				}
			}
			else
			{
				QilExpression qilExpression = (QilExpression)node;
				foreach (QilNode node2 in qilExpression.FunctionList)
				{
					this.EndScope(node2);
				}
				foreach (QilNode node3 in qilExpression.GlobalVariableList)
				{
					this.EndScope(node3);
				}
				using (IEnumerator<QilNode> enumerator3 = qilExpression.GlobalParameterList.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						QilNode node4 = enumerator3.Current;
						this.EndScope(node4);
					}
					return;
				}
			}
			using (IEnumerator<QilNode> enumerator4 = ((QilFunction)node).Arguments.GetEnumerator())
			{
				while (enumerator4.MoveNext())
				{
					QilNode node5 = enumerator4.Current;
					this.EndScope(node5);
				}
				return;
			}
			IL_FE:
			this.EndScope(((QilLoop)node).Variable);
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x00179E0C File Offset: 0x00178A0C
		protected override QilNode Visit(QilNode n)
		{
			this.BeforeVisit(n);
			QilNode result = base.Visit(n);
			this.AfterVisit(n);
			return result;
		}
	}
}
