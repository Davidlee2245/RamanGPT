using System;
using System.ComponentModel;

namespace dnSpy.Search
{
	// Token: 0x0200022F RID: 559
	internal interface ISearchSettings : INotifyPropertyChanged
	{
		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001296 RID: 4758
		// (set) Token: 0x06001297 RID: 4759
		SearchLocation SearchLocation { get; set; }

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001298 RID: 4760
		// (set) Token: 0x06001299 RID: 4761
		SearchType SearchType { get; set; }

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600129A RID: 4762
		// (set) Token: 0x0600129B RID: 4763
		bool SyntaxHighlight { get; set; }

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600129C RID: 4764
		// (set) Token: 0x0600129D RID: 4765
		bool MatchWholeWords { get; set; }

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x0600129E RID: 4766
		// (set) Token: 0x0600129F RID: 4767
		bool CaseSensitive { get; set; }

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060012A0 RID: 4768
		// (set) Token: 0x060012A1 RID: 4769
		bool MatchAnySearchTerm { get; set; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060012A2 RID: 4770
		// (set) Token: 0x060012A3 RID: 4771
		bool SearchDecompiledData { get; set; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060012A4 RID: 4772
		// (set) Token: 0x060012A5 RID: 4773
		bool SearchFrameworkAssemblies { get; set; }
	}
}
