using System;

namespace dnlib.DotNet
{
	// Token: 0x0200009D RID: 157
	public interface IFullName
	{
		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060007EB RID: 2027
		string FullName { get; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060007EC RID: 2028
		// (set) Token: 0x060007ED RID: 2029
		UTF8String Name { get; set; }
	}
}
