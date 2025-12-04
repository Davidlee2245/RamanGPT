using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200033C RID: 828
	internal sealed class HexVersionImpl : HexVersion
	{
		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x00070151 File Offset: 0x0006E351
		public override HexBuffer Buffer { get; }

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001C86 RID: 7302 RVA: 0x00070159 File Offset: 0x0006E359
		public override int VersionNumber { get; }

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001C87 RID: 7303 RVA: 0x00070161 File Offset: 0x0006E361
		public override int ReiteratedVersionNumber { get; }

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001C88 RID: 7304 RVA: 0x00070169 File Offset: 0x0006E369
		public override NormalizedHexChangeCollection Changes
		{
			get
			{
				return this.changes;
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001C89 RID: 7305 RVA: 0x00070171 File Offset: 0x0006E371
		public override HexVersion Next
		{
			get
			{
				return this.next;
			}
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x00070179 File Offset: 0x0006E379
		public HexVersionImpl(HexBuffer buffer, int versionNumber, int reiteratedVersionNumber)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.Buffer = buffer;
			this.VersionNumber = versionNumber;
			this.ReiteratedVersionNumber = reiteratedVersionNumber;
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x000701A8 File Offset: 0x0006E3A8
		public HexVersionImpl SetChanges(IList<HexChange> changes, int? reiteratedVersionNumber = null)
		{
			NormalizedHexChangeCollection normalizedChanges = NormalizedHexChangeCollection.Create(changes);
			if (reiteratedVersionNumber == null)
			{
				reiteratedVersionNumber = new int?((changes.Count == 0) ? this.ReiteratedVersionNumber : (this.VersionNumber + 1));
			}
			HexVersionImpl newVersion = new HexVersionImpl(this.Buffer, this.VersionNumber + 1, reiteratedVersionNumber.Value);
			this.changes = normalizedChanges;
			this.next = newVersion;
			return newVersion;
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x0007020E File Offset: 0x0006E40E
		public override string ToString()
		{
			return string.Format("V{0} (r{1})", this.VersionNumber, this.ReiteratedVersionNumber);
		}

		// Token: 0x04000A8C RID: 2700
		private NormalizedHexChangeCollection changes;

		// Token: 0x04000A8D RID: 2701
		private HexVersion next;
	}
}
