using System;

namespace dnlib.DotNet
{
	// Token: 0x020000C8 RID: 200
	public interface IMemberRefResolver
	{
		// Token: 0x060008D1 RID: 2257
		IMemberForwarded Resolve(MemberRef memberRef);
	}
}
