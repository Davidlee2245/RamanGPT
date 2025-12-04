using System;

namespace dnlib.DotNet.Resources
{
	// Token: 0x020001C5 RID: 453
	public sealed class UserResourceType
	{
		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x0600186D RID: 6253 RVA: 0x0004D5FF File Offset: 0x0004B7FF
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x0004D607 File Offset: 0x0004B807
		public ResourceTypeCode Code
		{
			get
			{
				return this.code;
			}
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x0004D60F File Offset: 0x0004B80F
		public UserResourceType(string name, ResourceTypeCode code)
		{
			this.name = name;
			this.code = code;
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x0004D625 File Offset: 0x0004B825
		public override string ToString()
		{
			return string.Format("{0:X2} {1}", (int)this.code, this.name);
		}

		// Token: 0x040008A6 RID: 2214
		private readonly string name;

		// Token: 0x040008A7 RID: 2215
		private readonly ResourceTypeCode code;
	}
}
