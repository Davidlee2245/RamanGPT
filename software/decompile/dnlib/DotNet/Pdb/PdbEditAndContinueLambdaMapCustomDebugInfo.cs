using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001D6 RID: 470
	public sealed class PdbEditAndContinueLambdaMapCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x0004DAEC File Offset: 0x0004BCEC
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.EditAndContinueLambdaMap;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x0004DAEF File Offset: 0x0004BCEF
		public override Guid Guid
		{
			get
			{
				return CustomDebugInfoGuids.EncLambdaAndClosureMap;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x0004DAF6 File Offset: 0x0004BCF6
		public byte[] Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x0004DAFE File Offset: 0x0004BCFE
		public PdbEditAndContinueLambdaMapCustomDebugInfo(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this.data = data;
		}

		// Token: 0x040008DF RID: 2271
		private readonly byte[] data;
	}
}
