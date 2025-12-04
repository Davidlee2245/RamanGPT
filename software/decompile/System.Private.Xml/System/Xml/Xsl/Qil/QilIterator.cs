using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000538 RID: 1336
	internal class QilIterator : QilReference
	{
		// Token: 0x06003510 RID: 13584 RVA: 0x001788FD File Offset: 0x001774FD
		public QilIterator(QilNodeType nodeType, QilNode binding) : base(nodeType)
		{
			this.Binding = binding;
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06003511 RID: 13585 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override int Count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000DEE RID: 3566
		public override QilNode this[int index]
		{
			get
			{
				if (index != 0)
				{
					throw new IndexOutOfRangeException();
				}
				return this._binding;
			}
			set
			{
				if (index != 0)
				{
					throw new IndexOutOfRangeException();
				}
				this._binding = value;
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06003514 RID: 13588 RVA: 0x00178930 File Offset: 0x00177530
		// (set) Token: 0x06003515 RID: 13589 RVA: 0x00178938 File Offset: 0x00177538
		public QilNode Binding
		{
			get
			{
				return this._binding;
			}
			set
			{
				this._binding = value;
			}
		}

		// Token: 0x04001D83 RID: 7555
		private QilNode _binding;
	}
}
