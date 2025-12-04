using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200054B RID: 1355
	internal class QilUnary : QilNode
	{
		// Token: 0x060036D6 RID: 14038 RVA: 0x0017AD73 File Offset: 0x00179973
		public QilUnary(QilNodeType nodeType, QilNode child) : base(nodeType)
		{
			this._child = child;
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x060036D7 RID: 14039 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override int Count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000E18 RID: 3608
		public override QilNode this[int index]
		{
			get
			{
				if (index != 0)
				{
					throw new IndexOutOfRangeException();
				}
				return this._child;
			}
			set
			{
				if (index != 0)
				{
					throw new IndexOutOfRangeException();
				}
				this._child = value;
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060036DA RID: 14042 RVA: 0x0017ADA6 File Offset: 0x001799A6
		// (set) Token: 0x060036DB RID: 14043 RVA: 0x0017ADAE File Offset: 0x001799AE
		public QilNode Child
		{
			get
			{
				return this._child;
			}
			set
			{
				this._child = value;
			}
		}

		// Token: 0x04001E07 RID: 7687
		private QilNode _child;
	}
}
