using System;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x02000352 RID: 850
	internal abstract class DataXform
	{
		// Token: 0x0600240B RID: 9227
		internal abstract void Transform(int data, ref int xfData, ref int extra);

		// Token: 0x0600240C RID: 9228
		internal abstract void ResetState();

		// Token: 0x0600240D RID: 9229
		internal abstract int InverseTransform(int xfData, int extra);
	}
}
