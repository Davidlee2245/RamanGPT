using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000530 RID: 1328
	internal class QilCloneVisitor : QilScopedVisitor
	{
		// Token: 0x06003469 RID: 13417 RVA: 0x00177161 File Offset: 0x00175D61
		public QilCloneVisitor(QilFactory fac) : this(fac, new SubstitutionList())
		{
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x0017716F File Offset: 0x00175D6F
		public QilCloneVisitor(QilFactory fac, SubstitutionList subs)
		{
			this._fac = fac;
			this._subs = subs;
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x00177185 File Offset: 0x00175D85
		public QilNode Clone(QilNode node)
		{
			QilDepthChecker.Check(node);
			return this.VisitAssumeReference(node);
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x00177194 File Offset: 0x00175D94
		protected override QilNode Visit(QilNode oldNode)
		{
			QilNode qilNode = null;
			if (oldNode == null)
			{
				return null;
			}
			if (oldNode is QilReference)
			{
				qilNode = this.FindClonedReference(oldNode);
			}
			if (qilNode == null)
			{
				qilNode = oldNode.ShallowClone(this._fac);
			}
			return base.Visit(qilNode);
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x001771D0 File Offset: 0x00175DD0
		protected override QilNode VisitChildren(QilNode parent)
		{
			for (int i = 0; i < parent.Count; i++)
			{
				QilNode qilNode = parent[i];
				if (this.IsReference(parent, i))
				{
					parent[i] = this.VisitReference(qilNode);
					if (parent[i] == null)
					{
						parent[i] = qilNode;
					}
				}
				else
				{
					parent[i] = this.Visit(qilNode);
				}
			}
			return parent;
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x00177230 File Offset: 0x00175E30
		protected override QilNode VisitReference(QilNode oldNode)
		{
			QilNode qilNode = this.FindClonedReference(oldNode);
			return base.VisitReference((qilNode == null) ? oldNode : qilNode);
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x00177252 File Offset: 0x00175E52
		protected override void BeginScope(QilNode node)
		{
			this._subs.AddSubstitutionPair(node, node.ShallowClone(this._fac));
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x0017726C File Offset: 0x00175E6C
		protected override void EndScope(QilNode node)
		{
			this._subs.RemoveLastSubstitutionPair();
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x00177279 File Offset: 0x00175E79
		protected QilNode FindClonedReference(QilNode node)
		{
			return this._subs.FindReplacement(node);
		}

		// Token: 0x04001D74 RID: 7540
		private readonly QilFactory _fac;

		// Token: 0x04001D75 RID: 7541
		private readonly SubstitutionList _subs;
	}
}
