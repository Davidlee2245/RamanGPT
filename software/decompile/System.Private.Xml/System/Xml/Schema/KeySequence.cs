using System;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x020002C1 RID: 705
	internal class KeySequence
	{
		// Token: 0x06001DC7 RID: 7623 RVA: 0x00108C8F File Offset: 0x0010788F
		internal KeySequence(int dim, int line, int col)
		{
			this._dim = dim;
			this._ks = new TypedObject[dim];
			this._posline = line;
			this._poscol = col;
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x00108CBF File Offset: 0x001078BF
		public int PosLine
		{
			get
			{
				return this._posline;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x00108CC7 File Offset: 0x001078C7
		public int PosCol
		{
			get
			{
				return this._poscol;
			}
		}

		// Token: 0x17000908 RID: 2312
		public object this[int index]
		{
			get
			{
				return this._ks[index];
			}
			set
			{
				this._ks[index] = (TypedObject)value;
			}
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x00108CF8 File Offset: 0x001078F8
		internal bool IsQualified()
		{
			for (int i = 0; i < this._ks.Length; i++)
			{
				if (this._ks[i] == null || this._ks[i].Value == null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x00108D34 File Offset: 0x00107934
		public override int GetHashCode()
		{
			if (this._hashcode != -1)
			{
				return this._hashcode;
			}
			this._hashcode = 0;
			for (int i = 0; i < this._ks.Length; i++)
			{
				this._ks[i].SetDecimal();
				if (this._ks[i].IsDecimal)
				{
					for (int j = 0; j < this._ks[i].Dim; j++)
					{
						this._hashcode += this._ks[i].Dvalue[j].GetHashCode();
					}
				}
				else
				{
					Array array = this._ks[i].Value as Array;
					if (array != null)
					{
						XmlAtomicValue[] array2 = array as XmlAtomicValue[];
						if (array2 != null)
						{
							for (int k = 0; k < array2.Length; k++)
							{
								this._hashcode += ((XmlAtomicValue)array2.GetValue(k)).TypedValue.GetHashCode();
							}
						}
						else
						{
							for (int l = 0; l < ((Array)this._ks[i].Value).Length; l++)
							{
								this._hashcode += ((Array)this._ks[i].Value).GetValue(l).GetHashCode();
							}
						}
					}
					else
					{
						this._hashcode += this._ks[i].Value.GetHashCode();
					}
				}
			}
			return this._hashcode;
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x00108EA4 File Offset: 0x00107AA4
		public override bool Equals(object other)
		{
			KeySequence keySequence = other as KeySequence;
			if (keySequence != null)
			{
				for (int i = 0; i < this._ks.Length; i++)
				{
					if (!this._ks[i].Equals(keySequence._ks[i]))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x00108EEC File Offset: 0x00107AEC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this._ks[0].ToString());
			for (int i = 1; i < this._ks.Length; i++)
			{
				stringBuilder.Append(' ');
				stringBuilder.Append(this._ks[i].ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000FE6 RID: 4070
		private readonly TypedObject[] _ks;

		// Token: 0x04000FE7 RID: 4071
		private readonly int _dim;

		// Token: 0x04000FE8 RID: 4072
		private int _hashcode = -1;

		// Token: 0x04000FE9 RID: 4073
		private readonly int _posline;

		// Token: 0x04000FEA RID: 4074
		private readonly int _poscol;
	}
}
