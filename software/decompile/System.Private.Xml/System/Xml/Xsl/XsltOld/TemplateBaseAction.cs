using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000496 RID: 1174
	internal abstract class TemplateBaseAction : ContainerAction
	{
		// Token: 0x0600301D RID: 12317 RVA: 0x00167100 File Offset: 0x00165D00
		public int AllocateVariableSlot()
		{
			int variableFreeSlot = this._variableFreeSlot;
			this._variableFreeSlot++;
			if (this.variableCount < this._variableFreeSlot)
			{
				this.variableCount = this._variableFreeSlot;
			}
			return variableFreeSlot;
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x00070D8A File Offset: 0x0006F98A
		public void ReleaseVariableSlots(int n)
		{
		}

		// Token: 0x04001AB8 RID: 6840
		protected int variableCount;

		// Token: 0x04001AB9 RID: 6841
		private int _variableFreeSlot;
	}
}
