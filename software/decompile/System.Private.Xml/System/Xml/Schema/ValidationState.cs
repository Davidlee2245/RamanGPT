using System;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x0200034A RID: 842
	internal sealed class ValidationState
	{
		// Token: 0x040012BE RID: 4798
		public bool IsNill;

		// Token: 0x040012BF RID: 4799
		public bool IsDefault;

		// Token: 0x040012C0 RID: 4800
		public bool NeedValidateChildren;

		// Token: 0x040012C1 RID: 4801
		public bool CheckRequiredAttribute;

		// Token: 0x040012C2 RID: 4802
		public bool ValidationSkipped;

		// Token: 0x040012C3 RID: 4803
		public XmlSchemaContentProcessing ProcessContents;

		// Token: 0x040012C4 RID: 4804
		public XmlSchemaValidity Validity;

		// Token: 0x040012C5 RID: 4805
		public SchemaElementDecl ElementDecl;

		// Token: 0x040012C6 RID: 4806
		public SchemaElementDecl ElementDeclBeforeXsi;

		// Token: 0x040012C7 RID: 4807
		public string LocalName;

		// Token: 0x040012C8 RID: 4808
		public string Namespace;

		// Token: 0x040012C9 RID: 4809
		public ConstraintStruct[] Constr;

		// Token: 0x040012CA RID: 4810
		public StateUnion CurrentState;

		// Token: 0x040012CB RID: 4811
		public bool HasMatched;

		// Token: 0x040012CC RID: 4812
		public BitSet[] CurPos = new BitSet[2];

		// Token: 0x040012CD RID: 4813
		public BitSet AllElementsSet;

		// Token: 0x040012CE RID: 4814
		public List<RangePositionInfo> RunningPositions;

		// Token: 0x040012CF RID: 4815
		public bool TooComplex;
	}
}
