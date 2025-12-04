using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200053D RID: 1341
	internal class QilNode : IList<QilNode>, ICollection<QilNode>, IEnumerable<QilNode>, IEnumerable
	{
		// Token: 0x06003538 RID: 13624 RVA: 0x00178DB4 File Offset: 0x001779B4
		public QilNode(QilNodeType nodeType)
		{
			this.nodeType = nodeType;
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x00178DC3 File Offset: 0x001779C3
		public QilNode(QilNodeType nodeType, XmlQueryType xmlType)
		{
			this.nodeType = nodeType;
			this.xmlType = xmlType;
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x0600353A RID: 13626 RVA: 0x00178DD9 File Offset: 0x001779D9
		// (set) Token: 0x0600353B RID: 13627 RVA: 0x00178DE1 File Offset: 0x001779E1
		public QilNodeType NodeType
		{
			get
			{
				return this.nodeType;
			}
			set
			{
				this.nodeType = value;
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x0600353C RID: 13628 RVA: 0x00178DEA File Offset: 0x001779EA
		// (set) Token: 0x0600353D RID: 13629 RVA: 0x00178DF2 File Offset: 0x001779F2
		public virtual XmlQueryType XmlType
		{
			get
			{
				return this.xmlType;
			}
			set
			{
				this.xmlType = value;
			}
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x0600353E RID: 13630 RVA: 0x00178DFB File Offset: 0x001779FB
		// (set) Token: 0x0600353F RID: 13631 RVA: 0x00178E03 File Offset: 0x00177A03
		public ISourceLineInfo SourceLine
		{
			get
			{
				return this.sourceLine;
			}
			set
			{
				this.sourceLine = value;
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06003540 RID: 13632 RVA: 0x00178E0C File Offset: 0x00177A0C
		// (set) Token: 0x06003541 RID: 13633 RVA: 0x00178E14 File Offset: 0x00177A14
		public object Annotation
		{
			get
			{
				return this.annotation;
			}
			set
			{
				this.annotation = value;
			}
		}

		// Token: 0x06003542 RID: 13634 RVA: 0x00178E1D File Offset: 0x00177A1D
		public virtual QilNode DeepClone(QilFactory f)
		{
			return new QilCloneVisitor(f).Clone(this);
		}

		// Token: 0x06003543 RID: 13635 RVA: 0x00178E2C File Offset: 0x00177A2C
		public virtual QilNode ShallowClone(QilFactory f)
		{
			return (QilNode)base.MemberwiseClone();
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06003544 RID: 13636 RVA: 0x00070238 File Offset: 0x0006EE38
		public virtual int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000DFF RID: 3583
		public virtual QilNode this[int index]
		{
			get
			{
				throw new IndexOutOfRangeException();
			}
			set
			{
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual void Insert(int index, QilNode node)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual void RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x00178E4D File Offset: 0x00177A4D
		public IEnumerator<QilNode> GetEnumerator()
		{
			return new IListEnumerator<QilNode>(this);
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x00178E4D File Offset: 0x00177A4D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new IListEnumerator<QilNode>(this);
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x0600354B RID: 13643 RVA: 0x00070238 File Offset: 0x0006EE38
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x00178E5A File Offset: 0x00177A5A
		public virtual void Add(QilNode node)
		{
			this.Insert(this.Count, node);
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x00178E6C File Offset: 0x00177A6C
		public virtual void Add(IList<QilNode> list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				this.Insert(this.Count, list[i]);
			}
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x00178EA0 File Offset: 0x00177AA0
		public virtual void Clear()
		{
			for (int i = this.Count - 1; i >= 0; i--)
			{
				this.RemoveAt(i);
			}
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x00178EC7 File Offset: 0x00177AC7
		public virtual bool Contains(QilNode node)
		{
			return this.IndexOf(node) != -1;
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x00178ED8 File Offset: 0x00177AD8
		public virtual void CopyTo(QilNode[] array, int index)
		{
			for (int i = 0; i < this.Count; i++)
			{
				array[index + i] = this[i];
			}
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x00178F04 File Offset: 0x00177B04
		public virtual bool Remove(QilNode node)
		{
			int num = this.IndexOf(node);
			if (num >= 0)
			{
				this.RemoveAt(num);
				return true;
			}
			return false;
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x00178F28 File Offset: 0x00177B28
		public virtual int IndexOf(QilNode node)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (node.Equals(this[i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04001D8A RID: 7562
		protected QilNodeType nodeType;

		// Token: 0x04001D8B RID: 7563
		protected XmlQueryType xmlType;

		// Token: 0x04001D8C RID: 7564
		protected ISourceLineInfo sourceLine;

		// Token: 0x04001D8D RID: 7565
		protected object annotation;
	}
}
