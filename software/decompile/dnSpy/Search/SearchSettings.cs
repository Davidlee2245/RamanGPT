using System;
using System.ComponentModel;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Search
{
	// Token: 0x02000230 RID: 560
	internal class SearchSettings : ViewModelBase, ISearchSettings, INotifyPropertyChanged
	{
		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x000537AD File Offset: 0x000519AD
		// (set) Token: 0x060012A7 RID: 4775 RVA: 0x000537B5 File Offset: 0x000519B5
		public SearchLocation SearchLocation
		{
			get
			{
				return this.searchLocation;
			}
			set
			{
				if (this.searchLocation != value)
				{
					this.searchLocation = value;
					base.OnPropertyChanged("SearchLocation");
				}
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x000537D2 File Offset: 0x000519D2
		// (set) Token: 0x060012A9 RID: 4777 RVA: 0x000537DA File Offset: 0x000519DA
		public SearchType SearchType
		{
			get
			{
				return this.searchType;
			}
			set
			{
				if (this.searchType != value)
				{
					this.searchType = value;
					base.OnPropertyChanged("SearchType");
				}
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x000537F7 File Offset: 0x000519F7
		// (set) Token: 0x060012AB RID: 4779 RVA: 0x000537FF File Offset: 0x000519FF
		public bool SyntaxHighlight
		{
			get
			{
				return this.syntaxHighlight;
			}
			set
			{
				if (this.syntaxHighlight != value)
				{
					this.syntaxHighlight = value;
					base.OnPropertyChanged("SyntaxHighlight");
				}
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x0005381C File Offset: 0x00051A1C
		// (set) Token: 0x060012AD RID: 4781 RVA: 0x00053824 File Offset: 0x00051A24
		public bool MatchWholeWords
		{
			get
			{
				return this.matchWholeWords;
			}
			set
			{
				if (this.matchWholeWords != value)
				{
					this.matchWholeWords = value;
					base.OnPropertyChanged("MatchWholeWords");
				}
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x00053841 File Offset: 0x00051A41
		// (set) Token: 0x060012AF RID: 4783 RVA: 0x00053849 File Offset: 0x00051A49
		public bool CaseSensitive
		{
			get
			{
				return this.caseSensitive;
			}
			set
			{
				if (this.caseSensitive != value)
				{
					this.caseSensitive = value;
					base.OnPropertyChanged("CaseSensitive");
				}
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x060012B0 RID: 4784 RVA: 0x00053866 File Offset: 0x00051A66
		// (set) Token: 0x060012B1 RID: 4785 RVA: 0x0005386E File Offset: 0x00051A6E
		public bool MatchAnySearchTerm
		{
			get
			{
				return this.matchAnySearchTerm;
			}
			set
			{
				if (this.matchAnySearchTerm != value)
				{
					this.matchAnySearchTerm = value;
					base.OnPropertyChanged("MatchAnySearchTerm");
				}
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x0005388B File Offset: 0x00051A8B
		// (set) Token: 0x060012B3 RID: 4787 RVA: 0x00053893 File Offset: 0x00051A93
		public bool SearchDecompiledData
		{
			get
			{
				return this.searchDecompiledData;
			}
			set
			{
				if (this.searchDecompiledData != value)
				{
					this.searchDecompiledData = value;
					base.OnPropertyChanged("SearchDecompiledData");
				}
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x000538B0 File Offset: 0x00051AB0
		// (set) Token: 0x060012B5 RID: 4789 RVA: 0x000538B8 File Offset: 0x00051AB8
		public bool SearchFrameworkAssemblies
		{
			get
			{
				return this.searchFrameworkAssemblies;
			}
			set
			{
				if (this.searchFrameworkAssemblies != value)
				{
					this.searchFrameworkAssemblies = value;
					base.OnPropertyChanged("SearchFrameworkAssemblies");
				}
			}
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x000538D5 File Offset: 0x00051AD5
		public SearchSettings Clone()
		{
			return this.CopyTo(new SearchSettings());
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x000538E4 File Offset: 0x00051AE4
		public SearchSettings CopyTo(SearchSettings other)
		{
			other.SearchLocation = this.SearchLocation;
			other.SearchType = this.SearchType;
			other.SyntaxHighlight = this.SyntaxHighlight;
			other.MatchWholeWords = this.MatchWholeWords;
			other.CaseSensitive = this.CaseSensitive;
			other.MatchAnySearchTerm = this.MatchAnySearchTerm;
			other.SearchDecompiledData = this.SearchDecompiledData;
			other.SearchFrameworkAssemblies = this.SearchFrameworkAssemblies;
			return other;
		}

		// Token: 0x040007D0 RID: 2000
		private SearchLocation searchLocation;

		// Token: 0x040007D1 RID: 2001
		private SearchType searchType = SearchType.Any;

		// Token: 0x040007D2 RID: 2002
		private bool syntaxHighlight = true;

		// Token: 0x040007D3 RID: 2003
		private bool matchWholeWords;

		// Token: 0x040007D4 RID: 2004
		private bool caseSensitive;

		// Token: 0x040007D5 RID: 2005
		private bool matchAnySearchTerm;

		// Token: 0x040007D6 RID: 2006
		private bool searchDecompiledData = true;

		// Token: 0x040007D7 RID: 2007
		private bool searchFrameworkAssemblies = true;
	}
}
