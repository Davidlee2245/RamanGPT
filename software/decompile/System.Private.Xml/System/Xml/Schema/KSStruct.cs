using System;

namespace System.Xml.Schema
{
	// Token: 0x020002BE RID: 702
	internal class KSStruct
	{
		// Token: 0x06001DB6 RID: 7606 RVA: 0x00108923 File Offset: 0x00107523
		public KSStruct(KeySequence ks, int dim)
		{
			this.ks = ks;
			this.fields = new LocatedActiveAxis[dim];
		}

		// Token: 0x04000FDB RID: 4059
		public int depth;

		// Token: 0x04000FDC RID: 4060
		public KeySequence ks;

		// Token: 0x04000FDD RID: 4061
		public LocatedActiveAxis[] fields;
	}
}
