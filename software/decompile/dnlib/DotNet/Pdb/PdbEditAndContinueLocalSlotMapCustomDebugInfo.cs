using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001D5 RID: 469
	public sealed class PdbEditAndContinueLocalSlotMapCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x0004DABC File Offset: 0x0004BCBC
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.EditAndContinueLocalSlotMap;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x0004DABF File Offset: 0x0004BCBF
		public override Guid Guid
		{
			get
			{
				return CustomDebugInfoGuids.EncLocalSlotMap;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x0004DAC6 File Offset: 0x0004BCC6
		public byte[] Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x0004DACE File Offset: 0x0004BCCE
		public PdbEditAndContinueLocalSlotMapCustomDebugInfo(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this.data = data;
		}

		// Token: 0x040008DE RID: 2270
		private readonly byte[] data;
	}
}
