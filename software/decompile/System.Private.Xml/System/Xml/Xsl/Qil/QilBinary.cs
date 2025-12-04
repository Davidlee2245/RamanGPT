using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200052E RID: 1326
	internal class QilBinary : QilNode
	{
		// Token: 0x0600345E RID: 13406 RVA: 0x001770B8 File Offset: 0x00175CB8
		public QilBinary(QilNodeType nodeType, QilNode left, QilNode right) : base(nodeType)
		{
			this._left = left;
			this._right = right;
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x0600345F RID: 13407 RVA: 0x000705DA File Offset: 0x0006F1DA
		public override int Count
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000DCE RID: 3534
		public override QilNode this[int index]
		{
			get
			{
				QilNode result;
				if (index != 0)
				{
					if (index != 1)
					{
						throw new IndexOutOfRangeException();
					}
					result = this._right;
				}
				else
				{
					result = this._left;
				}
				return result;
			}
			set
			{
				if (index == 0)
				{
					this._left = value;
					return;
				}
				if (index != 1)
				{
					throw new IndexOutOfRangeException();
				}
				this._right = value;
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06003462 RID: 13410 RVA: 0x0017711F File Offset: 0x00175D1F
		// (set) Token: 0x06003463 RID: 13411 RVA: 0x00177127 File Offset: 0x00175D27
		public QilNode Left
		{
			get
			{
				return this._left;
			}
			set
			{
				this._left = value;
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06003464 RID: 13412 RVA: 0x00177130 File Offset: 0x00175D30
		// (set) Token: 0x06003465 RID: 13413 RVA: 0x00177138 File Offset: 0x00175D38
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

		// Token: 0x04001D72 RID: 7538
		private QilNode _left;

		// Token: 0x04001D73 RID: 7539
		private QilNode _right;
	}
}
