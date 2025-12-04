using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000549 RID: 1353
	internal class QilTernary : QilNode
	{
		// Token: 0x0600365E RID: 13918 RVA: 0x00179E4F File Offset: 0x00178A4F
		public QilTernary(QilNodeType nodeType, QilNode left, QilNode center, QilNode right) : base(nodeType)
		{
			this._left = left;
			this._center = center;
			this._right = right;
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x0600365F RID: 13919 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override int Count
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000E13 RID: 3603
		public override QilNode this[int index]
		{
			get
			{
				QilNode result;
				switch (index)
				{
				case 0:
					result = this._left;
					break;
				case 1:
					result = this._center;
					break;
				case 2:
					result = this._right;
					break;
				default:
					throw new IndexOutOfRangeException();
				}
				return result;
			}
			set
			{
				switch (index)
				{
				case 0:
					this._left = value;
					return;
				case 1:
					this._center = value;
					return;
				case 2:
					this._right = value;
					return;
				default:
					throw new IndexOutOfRangeException();
				}
			}
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06003662 RID: 13922 RVA: 0x00179EE6 File Offset: 0x00178AE6
		public QilNode Left
		{
			get
			{
				return this._left;
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06003663 RID: 13923 RVA: 0x00179EEE File Offset: 0x00178AEE
		// (set) Token: 0x06003664 RID: 13924 RVA: 0x00179EF6 File Offset: 0x00178AF6
		public QilNode Center
		{
			get
			{
				return this._center;
			}
			set
			{
				this._center = value;
			}
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06003665 RID: 13925 RVA: 0x00179EFF File Offset: 0x00178AFF
		// (set) Token: 0x06003666 RID: 13926 RVA: 0x00179F07 File Offset: 0x00178B07
		public QilNode Right
		{
			get
			{
				return this._right;
			}
			set
			{
				this._right = value;
			}
		}

		// Token: 0x04001E04 RID: 7684
		private QilNode _left;

		// Token: 0x04001E05 RID: 7685
		private QilNode _center;

		// Token: 0x04001E06 RID: 7686
		private QilNode _right;
	}
}
