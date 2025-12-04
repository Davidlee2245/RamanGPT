using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000539 RID: 1337
	internal class QilList : QilNode
	{
		// Token: 0x06003516 RID: 13590 RVA: 0x00178941 File Offset: 0x00177541
		public QilList(QilNodeType nodeType) : base(nodeType)
		{
			this._members = new QilNode[4];
			this.xmlType = null;
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06003517 RID: 13591 RVA: 0x00178960 File Offset: 0x00177560
		public override XmlQueryType XmlType
		{
			get
			{
				if (this.xmlType == null)
				{
					XmlQueryType xmlQueryType = XmlQueryTypeFactory.Empty;
					if (this._count > 0)
					{
						if (this.nodeType == QilNodeType.Sequence)
						{
							for (int i = 0; i < this._count; i++)
							{
								xmlQueryType = XmlQueryTypeFactory.Sequence(xmlQueryType, this._members[i].XmlType);
							}
						}
						else if (this.nodeType == QilNodeType.BranchList)
						{
							xmlQueryType = this._members[0].XmlType;
							for (int j = 1; j < this._count; j++)
							{
								xmlQueryType = XmlQueryTypeFactory.Choice(xmlQueryType, this._members[j].XmlType);
							}
						}
					}
					this.xmlType = xmlQueryType;
				}
				return this.xmlType;
			}
		}

		// Token: 0x06003518 RID: 13592 RVA: 0x00178A08 File Offset: 0x00177608
		public override QilNode ShallowClone(QilFactory f)
		{
			QilList qilList = (QilList)base.MemberwiseClone();
			qilList._members = (QilNode[])this._members.Clone();
			return qilList;
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06003519 RID: 13593 RVA: 0x00178A38 File Offset: 0x00177638
		public override int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		public override QilNode this[int index]
		{
			get
			{
				if (index >= 0 && index < this._count)
				{
					return this._members[index];
				}
				throw new IndexOutOfRangeException();
			}
			set
			{
				if (index >= 0 && index < this._count)
				{
					this._members[index] = value;
					this.xmlType = null;
					return;
				}
				throw new IndexOutOfRangeException();
			}
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x00178A84 File Offset: 0x00177684
		public override void Insert(int index, QilNode node)
		{
			if (index < 0 || index > this._count)
			{
				throw new IndexOutOfRangeException();
			}
			if (this._count == this._members.Length)
			{
				QilNode[] array = new QilNode[this._count * 2];
				Array.Copy(this._members, array, this._count);
				this._members = array;
			}
			if (index < this._count)
			{
				Array.Copy(this._members, index, this._members, index + 1, this._count - index);
			}
			this._count++;
			this._members[index] = node;
			this.xmlType = null;
		}

		// Token: 0x0600351D RID: 13597 RVA: 0x00178B20 File Offset: 0x00177720
		public override void RemoveAt(int index)
		{
			if (index < 0 || index >= this._count)
			{
				throw new IndexOutOfRangeException();
			}
			this._count--;
			if (index < this._count)
			{
				Array.Copy(this._members, index + 1, this._members, index, this._count - index);
			}
			this._members[this._count] = null;
			this.xmlType = null;
		}

		// Token: 0x04001D84 RID: 7556
		private int _count;

		// Token: 0x04001D85 RID: 7557
		private QilNode[] _members;
	}
}
