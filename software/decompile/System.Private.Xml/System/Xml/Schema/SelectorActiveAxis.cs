using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002BD RID: 701
	internal class SelectorActiveAxis : ActiveAxis
	{
		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x0010877F File Offset: 0x0010737F
		public int lastDepth
		{
			get
			{
				if (this._KSpointer != 0)
				{
					return ((KSStruct)this._KSs[this._KSpointer - 1]).depth;
				}
				return -1;
			}
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x001087A8 File Offset: 0x001073A8
		public SelectorActiveAxis(Asttree axisTree, ConstraintStruct cs) : base(axisTree)
		{
			this._KSs = new ArrayList();
			this._cs = cs;
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x001087C3 File Offset: 0x001073C3
		public override bool EndElement(string localname, string URN)
		{
			base.EndElement(localname, URN);
			return this._KSpointer > 0 && base.CurrentDepth == this.lastDepth;
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x001087E8 File Offset: 0x001073E8
		public int PushKS(int errline, int errcol)
		{
			KeySequence ks = new KeySequence(this._cs.TableDim, errline, errcol);
			KSStruct ksstruct;
			if (this._KSpointer < this._KSs.Count)
			{
				ksstruct = (KSStruct)this._KSs[this._KSpointer];
				ksstruct.ks = ks;
				for (int i = 0; i < this._cs.TableDim; i++)
				{
					ksstruct.fields[i].Reactivate(ks);
				}
			}
			else
			{
				ksstruct = new KSStruct(ks, this._cs.TableDim);
				for (int j = 0; j < this._cs.TableDim; j++)
				{
					ksstruct.fields[j] = new LocatedActiveAxis(this._cs.constraint.Fields[j], ks, j);
					this._cs.axisFields.Add(ksstruct.fields[j]);
				}
				this._KSs.Add(ksstruct);
			}
			ksstruct.depth = base.CurrentDepth - 1;
			int kspointer = this._KSpointer;
			this._KSpointer = kspointer + 1;
			return kspointer;
		}

		// Token: 0x06001DB5 RID: 7605 RVA: 0x001088F0 File Offset: 0x001074F0
		public KeySequence PopKS()
		{
			ArrayList kss = this._KSs;
			int num = this._KSpointer - 1;
			this._KSpointer = num;
			return ((KSStruct)kss[num]).ks;
		}

		// Token: 0x04000FD8 RID: 4056
		private readonly ConstraintStruct _cs;

		// Token: 0x04000FD9 RID: 4057
		private readonly ArrayList _KSs;

		// Token: 0x04000FDA RID: 4058
		private int _KSpointer;
	}
}
