using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002BB RID: 699
	internal sealed class ConstraintStruct
	{
		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06001DAC RID: 7596 RVA: 0x001086E4 File Offset: 0x001072E4
		internal int TableDim
		{
			get
			{
				return this._tableDim;
			}
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x001086EC File Offset: 0x001072EC
		internal ConstraintStruct(CompiledIdentityConstraint constraint)
		{
			this.constraint = constraint;
			this._tableDim = constraint.Fields.Length;
			this.axisFields = new ArrayList();
			this.axisSelector = new SelectorActiveAxis(constraint.Selector, this);
			if (this.constraint.Role != CompiledIdentityConstraint.ConstraintRole.Keyref)
			{
				this.qualifiedTable = new Hashtable();
			}
		}

		// Token: 0x04000FCF RID: 4047
		internal CompiledIdentityConstraint constraint;

		// Token: 0x04000FD0 RID: 4048
		internal SelectorActiveAxis axisSelector;

		// Token: 0x04000FD1 RID: 4049
		internal ArrayList axisFields;

		// Token: 0x04000FD2 RID: 4050
		internal Hashtable qualifiedTable;

		// Token: 0x04000FD3 RID: 4051
		internal Hashtable keyrefTable;

		// Token: 0x04000FD4 RID: 4052
		private readonly int _tableDim;
	}
}
