using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200053F RID: 1343
	internal class QilParameter : QilIterator
	{
		// Token: 0x06003553 RID: 13651 RVA: 0x00178F58 File Offset: 0x00177B58
		public QilParameter(QilNodeType nodeType, QilNode defaultValue, QilNode name, XmlQueryType xmlType) : base(nodeType, defaultValue)
		{
			this._name = name;
			this.xmlType = xmlType;
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06003554 RID: 13652 RVA: 0x000705DA File Offset: 0x0006F1DA
		public override int Count
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000E02 RID: 3586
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
					result = this._name;
				}
				else
				{
					result = base.Binding;
				}
				return result;
			}
			set
			{
				if (index == 0)
				{
					base.Binding = value;
					return;
				}
				if (index != 1)
				{
					throw new IndexOutOfRangeException();
				}
				this._name = value;
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06003557 RID: 13655 RVA: 0x00178FC3 File Offset: 0x00177BC3
		// (set) Token: 0x06003558 RID: 13656 RVA: 0x00178FCB File Offset: 0x00177BCB
		public QilNode DefaultValue
		{
			get
			{
				return base.Binding;
			}
			set
			{
				base.Binding = value;
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06003559 RID: 13657 RVA: 0x00178FD4 File Offset: 0x00177BD4
		// (set) Token: 0x0600355A RID: 13658 RVA: 0x00178FE1 File Offset: 0x00177BE1
		public QilName Name
		{
			get
			{
				return (QilName)this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x04001DFA RID: 7674
		private QilNode _name;
	}
}
