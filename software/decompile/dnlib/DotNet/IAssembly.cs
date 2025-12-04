using System;

namespace dnlib.DotNet
{
	// Token: 0x02000098 RID: 152
	public interface IAssembly : IFullName
	{
		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060007C8 RID: 1992
		// (set) Token: 0x060007C9 RID: 1993
		Version Version { get; set; }

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060007CA RID: 1994
		// (set) Token: 0x060007CB RID: 1995
		AssemblyAttributes Attributes { get; set; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060007CC RID: 1996
		PublicKeyBase PublicKeyOrToken { get; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060007CD RID: 1997
		// (set) Token: 0x060007CE RID: 1998
		UTF8String Culture { get; set; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060007CF RID: 1999
		string FullNameToken { get; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060007D0 RID: 2000
		// (set) Token: 0x060007D1 RID: 2001
		bool HasPublicKey { get; set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060007D2 RID: 2002
		// (set) Token: 0x060007D3 RID: 2003
		AssemblyAttributes ProcessorArchitecture { get; set; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060007D4 RID: 2004
		// (set) Token: 0x060007D5 RID: 2005
		AssemblyAttributes ProcessorArchitectureFull { get; set; }

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060007D6 RID: 2006
		bool IsProcessorArchitectureNone { get; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060007D7 RID: 2007
		bool IsProcessorArchitectureMSIL { get; }

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060007D8 RID: 2008
		bool IsProcessorArchitectureX86 { get; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060007D9 RID: 2009
		bool IsProcessorArchitectureIA64 { get; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060007DA RID: 2010
		bool IsProcessorArchitectureX64 { get; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060007DB RID: 2011
		bool IsProcessorArchitectureARM { get; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060007DC RID: 2012
		bool IsProcessorArchitectureNoPlatform { get; }

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060007DD RID: 2013
		// (set) Token: 0x060007DE RID: 2014
		bool IsProcessorArchitectureSpecified { get; set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060007DF RID: 2015
		// (set) Token: 0x060007E0 RID: 2016
		bool EnableJITcompileTracking { get; set; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060007E1 RID: 2017
		// (set) Token: 0x060007E2 RID: 2018
		bool DisableJITcompileOptimizer { get; set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060007E3 RID: 2019
		// (set) Token: 0x060007E4 RID: 2020
		bool IsRetargetable { get; set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060007E5 RID: 2021
		// (set) Token: 0x060007E6 RID: 2022
		AssemblyAttributes ContentType { get; set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060007E7 RID: 2023
		bool IsContentTypeDefault { get; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060007E8 RID: 2024
		bool IsContentTypeWindowsRuntime { get; }
	}
}
