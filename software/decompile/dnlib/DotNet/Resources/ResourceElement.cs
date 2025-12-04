using System;

namespace dnlib.DotNet.Resources
{
	// Token: 0x020001BC RID: 444
	public sealed class ResourceElement
	{
		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x0004C8E0 File Offset: 0x0004AAE0
		// (set) Token: 0x0600183F RID: 6207 RVA: 0x0004C8E8 File Offset: 0x0004AAE8
		public string Name { get; set; }

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06001840 RID: 6208 RVA: 0x0004C8F1 File Offset: 0x0004AAF1
		// (set) Token: 0x06001841 RID: 6209 RVA: 0x0004C8F9 File Offset: 0x0004AAF9
		public IResourceData ResourceData { get; set; }

		// Token: 0x06001842 RID: 6210 RVA: 0x0004C902 File Offset: 0x0004AB02
		public override string ToString()
		{
			return string.Format("N: {0}, V: {1}", this.Name, this.ResourceData);
		}
	}
}
