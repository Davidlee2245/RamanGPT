using System;
using dnSpy.Contracts.Bookmarks;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x02000721 RID: 1825
	internal class BookmarkDisplaySettingsBase : BookmarkDisplaySettings
	{
		// Token: 0x0600373C RID: 14140 RVA: 0x000D85B6 File Offset: 0x000D67B6
		protected BookmarkDisplaySettingsBase()
		{
			this.lockObj = new object();
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x0600373D RID: 14141 RVA: 0x000D85F4 File Offset: 0x000D67F4
		// (set) Token: 0x0600373E RID: 14142 RVA: 0x000D8638 File Offset: 0x000D6838
		public override bool ShowTokens
		{
			get
			{
				object obj = this.lockObj;
				bool result;
				lock (obj)
				{
					result = this.showTokens;
				}
				return result;
			}
			set
			{
				object obj = this.lockObj;
				bool modified;
				lock (obj)
				{
					modified = (this.showTokens != value);
					this.showTokens = value;
				}
				if (modified)
				{
					base.OnPropertyChanged("ShowTokens");
				}
			}
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x0600373F RID: 14143 RVA: 0x000D8694 File Offset: 0x000D6894
		// (set) Token: 0x06003740 RID: 14144 RVA: 0x000D86D8 File Offset: 0x000D68D8
		public override bool ShowModuleNames
		{
			get
			{
				object obj = this.lockObj;
				bool result;
				lock (obj)
				{
					result = this.showModuleNames;
				}
				return result;
			}
			set
			{
				object obj = this.lockObj;
				bool modified;
				lock (obj)
				{
					modified = (this.showModuleNames != value);
					this.showModuleNames = value;
				}
				if (modified)
				{
					base.OnPropertyChanged("ShowModuleNames");
				}
			}
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06003741 RID: 14145 RVA: 0x000D8734 File Offset: 0x000D6934
		// (set) Token: 0x06003742 RID: 14146 RVA: 0x000D8778 File Offset: 0x000D6978
		public override bool ShowParameterTypes
		{
			get
			{
				object obj = this.lockObj;
				bool result;
				lock (obj)
				{
					result = this.showParameterTypes;
				}
				return result;
			}
			set
			{
				object obj = this.lockObj;
				bool modified;
				lock (obj)
				{
					modified = (this.showParameterTypes != value);
					this.showParameterTypes = value;
				}
				if (modified)
				{
					base.OnPropertyChanged("ShowParameterTypes");
				}
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06003743 RID: 14147 RVA: 0x000D87D4 File Offset: 0x000D69D4
		// (set) Token: 0x06003744 RID: 14148 RVA: 0x000D8818 File Offset: 0x000D6A18
		public override bool ShowParameterNames
		{
			get
			{
				object obj = this.lockObj;
				bool result;
				lock (obj)
				{
					result = this.showParameterNames;
				}
				return result;
			}
			set
			{
				object obj = this.lockObj;
				bool modified;
				lock (obj)
				{
					modified = (this.showParameterNames != value);
					this.showParameterNames = value;
				}
				if (modified)
				{
					base.OnPropertyChanged("ShowParameterNames");
				}
			}
		}

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06003745 RID: 14149 RVA: 0x000D8874 File Offset: 0x000D6A74
		// (set) Token: 0x06003746 RID: 14150 RVA: 0x000D88B8 File Offset: 0x000D6AB8
		public override bool ShowDeclaringTypes
		{
			get
			{
				object obj = this.lockObj;
				bool result;
				lock (obj)
				{
					result = this.showDeclaringTypes;
				}
				return result;
			}
			set
			{
				object obj = this.lockObj;
				bool modified;
				lock (obj)
				{
					modified = (this.showDeclaringTypes != value);
					this.showDeclaringTypes = value;
				}
				if (modified)
				{
					base.OnPropertyChanged("ShowDeclaringTypes");
				}
			}
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06003747 RID: 14151 RVA: 0x000D8914 File Offset: 0x000D6B14
		// (set) Token: 0x06003748 RID: 14152 RVA: 0x000D8958 File Offset: 0x000D6B58
		public override bool ShowReturnTypes
		{
			get
			{
				object obj = this.lockObj;
				bool result;
				lock (obj)
				{
					result = this.showReturnTypes;
				}
				return result;
			}
			set
			{
				object obj = this.lockObj;
				bool modified;
				lock (obj)
				{
					modified = (this.showReturnTypes != value);
					this.showReturnTypes = value;
				}
				if (modified)
				{
					base.OnPropertyChanged("ShowReturnTypes");
				}
			}
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06003749 RID: 14153 RVA: 0x000D89B4 File Offset: 0x000D6BB4
		// (set) Token: 0x0600374A RID: 14154 RVA: 0x000D89F8 File Offset: 0x000D6BF8
		public override bool ShowNamespaces
		{
			get
			{
				object obj = this.lockObj;
				bool result;
				lock (obj)
				{
					result = this.showNamespaces;
				}
				return result;
			}
			set
			{
				object obj = this.lockObj;
				bool modified;
				lock (obj)
				{
					modified = (this.showNamespaces != value);
					this.showNamespaces = value;
				}
				if (modified)
				{
					base.OnPropertyChanged("ShowNamespaces");
				}
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x0600374B RID: 14155 RVA: 0x000D8A54 File Offset: 0x000D6C54
		// (set) Token: 0x0600374C RID: 14156 RVA: 0x000D8A98 File Offset: 0x000D6C98
		public override bool ShowIntrinsicTypeKeywords
		{
			get
			{
				object obj = this.lockObj;
				bool result;
				lock (obj)
				{
					result = this.showIntrinsicTypeKeywords;
				}
				return result;
			}
			set
			{
				object obj = this.lockObj;
				bool modified;
				lock (obj)
				{
					modified = (this.showIntrinsicTypeKeywords != value);
					this.showIntrinsicTypeKeywords = value;
				}
				if (modified)
				{
					base.OnPropertyChanged("ShowIntrinsicTypeKeywords");
				}
			}
		}

		// Token: 0x04001530 RID: 5424
		private readonly object lockObj;

		// Token: 0x04001531 RID: 5425
		private bool showTokens = true;

		// Token: 0x04001532 RID: 5426
		private bool showModuleNames;

		// Token: 0x04001533 RID: 5427
		private bool showParameterTypes = true;

		// Token: 0x04001534 RID: 5428
		private bool showParameterNames = true;

		// Token: 0x04001535 RID: 5429
		private bool showDeclaringTypes = true;

		// Token: 0x04001536 RID: 5430
		private bool showReturnTypes = true;

		// Token: 0x04001537 RID: 5431
		private bool showNamespaces;

		// Token: 0x04001538 RID: 5432
		private bool showIntrinsicTypeKeywords = true;
	}
}
