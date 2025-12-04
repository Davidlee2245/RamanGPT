using System;

namespace dnlib.DotNet
{
	// Token: 0x020000B6 RID: 182
	public interface ICorLibTypes
	{
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000821 RID: 2081
		CorLibTypeSig Void { get; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000822 RID: 2082
		CorLibTypeSig Boolean { get; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000823 RID: 2083
		CorLibTypeSig Char { get; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000824 RID: 2084
		CorLibTypeSig SByte { get; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000825 RID: 2085
		CorLibTypeSig Byte { get; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000826 RID: 2086
		CorLibTypeSig Int16 { get; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000827 RID: 2087
		CorLibTypeSig UInt16 { get; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000828 RID: 2088
		CorLibTypeSig Int32 { get; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000829 RID: 2089
		CorLibTypeSig UInt32 { get; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600082A RID: 2090
		CorLibTypeSig Int64 { get; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600082B RID: 2091
		CorLibTypeSig UInt64 { get; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600082C RID: 2092
		CorLibTypeSig Single { get; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600082D RID: 2093
		CorLibTypeSig Double { get; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600082E RID: 2094
		CorLibTypeSig String { get; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600082F RID: 2095
		CorLibTypeSig TypedReference { get; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000830 RID: 2096
		CorLibTypeSig IntPtr { get; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000831 RID: 2097
		CorLibTypeSig UIntPtr { get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000832 RID: 2098
		CorLibTypeSig Object { get; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000833 RID: 2099
		AssemblyRef AssemblyRef { get; }

		// Token: 0x06000834 RID: 2100
		TypeRef GetTypeRef(string @namespace, string name);
	}
}
