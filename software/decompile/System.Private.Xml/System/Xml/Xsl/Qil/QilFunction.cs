using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000534 RID: 1332
	internal class QilFunction : QilReference
	{
		// Token: 0x060034FE RID: 13566 RVA: 0x001787CE File Offset: 0x001773CE
		public QilFunction(QilNodeType nodeType, QilNode arguments, QilNode definition, QilNode sideEffects, XmlQueryType resultType) : base(nodeType)
		{
			this._arguments = arguments;
			this._definition = definition;
			this._sideEffects = sideEffects;
			this.xmlType = resultType;
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060034FF RID: 13567 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override int Count
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		public override QilNode this[int index]
		{
			get
			{
				QilNode result;
				switch (index)
				{
				case 0:
					result = this._arguments;
					break;
				case 1:
					result = this._definition;
					break;
				case 2:
					result = this._sideEffects;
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
					this._arguments = value;
					return;
				case 1:
					this._definition = value;
					return;
				case 2:
					this._sideEffects = value;
					return;
				default:
					throw new IndexOutOfRangeException();
				}
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06003502 RID: 13570 RVA: 0x0017886E File Offset: 0x0017746E
		public QilList Arguments
		{
			get
			{
				return (QilList)this._arguments;
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06003503 RID: 13571 RVA: 0x0017887B File Offset: 0x0017747B
		// (set) Token: 0x06003504 RID: 13572 RVA: 0x00178883 File Offset: 0x00177483
		public QilNode Definition
		{
			get
			{
				return this._definition;
			}
			set
			{
				this._definition = value;
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06003505 RID: 13573 RVA: 0x0017888C File Offset: 0x0017748C
		public bool MaybeSideEffects
		{
			get
			{
				return this._sideEffects.NodeType == QilNodeType.True;
			}
		}

		// Token: 0x04001D80 RID: 7552
		private QilNode _arguments;

		// Token: 0x04001D81 RID: 7553
		private QilNode _definition;

		// Token: 0x04001D82 RID: 7554
		private QilNode _sideEffects;
	}
}
