using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001CC RID: 460
	public sealed class PdbUnknownCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x0004D84F File Offset: 0x0004BA4F
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return this.kind;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x0004D857 File Offset: 0x0004BA57
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x0004D85F File Offset: 0x0004BA5F
		public byte[] Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x0004D867 File Offset: 0x0004BA67
		public PdbUnknownCustomDebugInfo(PdbCustomDebugInfoKind kind, byte[] data)
		{
			this.kind = kind;
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this.data = data;
			this.guid = Guid.Empty;
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x0004D897 File Offset: 0x0004BA97
		public PdbUnknownCustomDebugInfo(Guid guid, byte[] data)
		{
			this.kind = PdbCustomDebugInfoKind.Unknown;
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this.data = data;
			this.guid = guid;
		}

		// Token: 0x040008D0 RID: 2256
		private readonly PdbCustomDebugInfoKind kind;

		// Token: 0x040008D1 RID: 2257
		private readonly Guid guid;

		// Token: 0x040008D2 RID: 2258
		private readonly byte[] data;
	}
}
