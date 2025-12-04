using System;
using System.Linq;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Documents.TreeView;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs.Settings
{
	// Token: 0x020005E2 RID: 1506
	internal sealed class AssemblyExplorerAppSettingsPage : AppSettingsPage, IAppSettingsPage2
	{
		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x000BCE24 File Offset: 0x000BB024
		public override Guid Guid
		{
			get
			{
				return new Guid("F8B8DA74-9318-4BEE-B50A-1139147D3C82");
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x000BCE30 File Offset: 0x000BB030
		public override double Order
		{
			get
			{
				return 7000.0;
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06002EA7 RID: 11943 RVA: 0x000BCE3B File Offset: 0x000BB03B
		public override string Title
		{
			get
			{
				return dnSpy_Resources.AssemblyExplorerTitle;
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06002EA8 RID: 11944 RVA: 0x000BCE42 File Offset: 0x000BB042
		public override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06002EA9 RID: 11945 RVA: 0x000BCE45 File Offset: 0x000BB045
		// (set) Token: 0x06002EAA RID: 11946 RVA: 0x000BCE4D File Offset: 0x000BB04D
		public bool ShowToken
		{
			get
			{
				return this.showToken;
			}
			set
			{
				if (this.showToken != value)
				{
					this.showToken = value;
					base.OnPropertyChanged("ShowToken");
				}
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06002EAB RID: 11947 RVA: 0x000BCE6A File Offset: 0x000BB06A
		// (set) Token: 0x06002EAC RID: 11948 RVA: 0x000BCE72 File Offset: 0x000BB072
		public bool ShowAssemblyVersion
		{
			get
			{
				return this.showAssemblyVersion;
			}
			set
			{
				if (this.showAssemblyVersion != value)
				{
					this.showAssemblyVersion = value;
					base.OnPropertyChanged("ShowAssemblyVersion");
				}
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06002EAD RID: 11949 RVA: 0x000BCE8F File Offset: 0x000BB08F
		// (set) Token: 0x06002EAE RID: 11950 RVA: 0x000BCE97 File Offset: 0x000BB097
		public bool ShowAssemblyPublicKeyToken
		{
			get
			{
				return this.showAssemblyPublicKeyToken;
			}
			set
			{
				if (this.showAssemblyPublicKeyToken != value)
				{
					this.showAssemblyPublicKeyToken = value;
					base.OnPropertyChanged("ShowAssemblyPublicKeyToken");
				}
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06002EAF RID: 11951 RVA: 0x000BCEB4 File Offset: 0x000BB0B4
		// (set) Token: 0x06002EB0 RID: 11952 RVA: 0x000BCEBC File Offset: 0x000BB0BC
		public bool SingleClickExpandsTreeViewChildren
		{
			get
			{
				return this.singleClickExpandsTreeViewChildren;
			}
			set
			{
				if (this.singleClickExpandsTreeViewChildren != value)
				{
					this.singleClickExpandsTreeViewChildren = value;
					base.OnPropertyChanged("SingleClickExpandsTreeViewChildren");
				}
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x000BCED9 File Offset: 0x000BB0D9
		// (set) Token: 0x06002EB2 RID: 11954 RVA: 0x000BCEE1 File Offset: 0x000BB0E1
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

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06002EB3 RID: 11955 RVA: 0x000BCEFE File Offset: 0x000BB0FE
		public DocumentFilterTypeVM[] DocumentFilterTypes { get; }

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x06002EB4 RID: 11956 RVA: 0x000BCF06 File Offset: 0x000BB106
		// (set) Token: 0x06002EB5 RID: 11957 RVA: 0x000BCF0E File Offset: 0x000BB10E
		public DocumentFilterTypeVM FilterDraggedItems
		{
			get
			{
				return this.filterDraggedItems;
			}
			set
			{
				if (this.filterDraggedItems != value)
				{
					this.filterDraggedItems = value;
					base.OnPropertyChanged("FilterDraggedItems");
				}
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06002EB6 RID: 11958 RVA: 0x000BCF2B File Offset: 0x000BB12B
		public MemberKindVM[] MemberKindsArray
		{
			get
			{
				return this.memberKindVMs2;
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x06002EB7 RID: 11959 RVA: 0x000BCF33 File Offset: 0x000BB133
		// (set) Token: 0x06002EB8 RID: 11960 RVA: 0x000BCF3D File Offset: 0x000BB13D
		public MemberKindVM MemberKind0
		{
			get
			{
				return this.memberKindVMs[0];
			}
			set
			{
				this.SetMemberKind(0, value);
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x06002EB9 RID: 11961 RVA: 0x000BCF47 File Offset: 0x000BB147
		// (set) Token: 0x06002EBA RID: 11962 RVA: 0x000BCF51 File Offset: 0x000BB151
		public MemberKindVM MemberKind1
		{
			get
			{
				return this.memberKindVMs[1];
			}
			set
			{
				this.SetMemberKind(1, value);
			}
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06002EBB RID: 11963 RVA: 0x000BCF5B File Offset: 0x000BB15B
		// (set) Token: 0x06002EBC RID: 11964 RVA: 0x000BCF65 File Offset: 0x000BB165
		public MemberKindVM MemberKind2
		{
			get
			{
				return this.memberKindVMs[2];
			}
			set
			{
				this.SetMemberKind(2, value);
			}
		}

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06002EBD RID: 11965 RVA: 0x000BCF6F File Offset: 0x000BB16F
		// (set) Token: 0x06002EBE RID: 11966 RVA: 0x000BCF79 File Offset: 0x000BB179
		public MemberKindVM MemberKind3
		{
			get
			{
				return this.memberKindVMs[3];
			}
			set
			{
				this.SetMemberKind(3, value);
			}
		}

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06002EBF RID: 11967 RVA: 0x000BCF83 File Offset: 0x000BB183
		// (set) Token: 0x06002EC0 RID: 11968 RVA: 0x000BCF8D File Offset: 0x000BB18D
		public MemberKindVM MemberKind4
		{
			get
			{
				return this.memberKindVMs[4];
			}
			set
			{
				this.SetMemberKind(4, value);
			}
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x000BCF98 File Offset: 0x000BB198
		private void SetMemberKind(int index, MemberKindVM newValue)
		{
			if (newValue == null)
			{
				throw new ArgumentNullException("newValue");
			}
			if (this.memberKindVMs[index] == newValue)
			{
				return;
			}
			int otherIndex = Array.IndexOf<MemberKindVM>(this.memberKindVMs, newValue);
			if (otherIndex >= 0)
			{
				this.memberKindVMs[otherIndex] = this.memberKindVMs[index];
				this.memberKindVMs[index] = newValue;
				base.OnPropertyChanged(string.Format("MemberKind{0}", otherIndex));
			}
			base.OnPropertyChanged(string.Format("MemberKind{0}", index));
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x000BD018 File Offset: 0x000BB218
		public AssemblyExplorerAppSettingsPage(DocumentTreeViewSettingsImpl documentTreeViewSettings)
		{
			DocumentTreeViewSettingsImpl documentTreeViewSettingsImpl = documentTreeViewSettings;
			if (documentTreeViewSettingsImpl == null)
			{
				throw new ArgumentNullException("documentTreeViewSettings");
			}
			this.documentTreeViewSettings = documentTreeViewSettingsImpl;
			this.ShowToken = documentTreeViewSettings.ShowToken;
			this.ShowAssemblyVersion = documentTreeViewSettings.ShowAssemblyVersion;
			this.ShowAssemblyPublicKeyToken = documentTreeViewSettings.ShowAssemblyPublicKeyToken;
			this.SingleClickExpandsTreeViewChildren = documentTreeViewSettings.SingleClickExpandsTreeViewChildren;
			this.SyntaxHighlight = documentTreeViewSettings.SyntaxHighlight;
			DocumentFilterType[] filterObjs = typeof(DocumentFilterType).GetEnumValues().Cast<DocumentFilterType>().ToArray<DocumentFilterType>();
			this.DocumentFilterTypes = new DocumentFilterTypeVM[filterObjs.Length];
			for (int i = 0; i < filterObjs.Length; i++)
			{
				this.DocumentFilterTypes[i] = new DocumentFilterTypeVM(filterObjs[i], AssemblyExplorerAppSettingsPage.ToString(filterObjs[i]));
			}
			this.filterDraggedItems = this.DocumentFilterTypes.First((DocumentFilterTypeVM a) => a.FilterType == documentTreeViewSettings.FilterDraggedItems);
			MemberKind[] defObjs = typeof(MemberKind).GetEnumValues().Cast<MemberKind>().ToArray<MemberKind>();
			this.memberKindVMs = new MemberKindVM[defObjs.Length];
			for (int j = 0; j < defObjs.Length; j++)
			{
				this.memberKindVMs[j] = new MemberKindVM(defObjs[j], AssemblyExplorerAppSettingsPage.ToString(defObjs[j]));
			}
			this.memberKindVMs2 = this.memberKindVMs.ToArray<MemberKindVM>();
			this.MemberKind0 = this.memberKindVMs.First((MemberKindVM a) => a.Object == documentTreeViewSettings.MemberKind0);
			this.MemberKind1 = this.memberKindVMs.First((MemberKindVM a) => a.Object == documentTreeViewSettings.MemberKind1);
			this.MemberKind2 = this.memberKindVMs.First((MemberKindVM a) => a.Object == documentTreeViewSettings.MemberKind2);
			this.MemberKind3 = this.memberKindVMs.First((MemberKindVM a) => a.Object == documentTreeViewSettings.MemberKind3);
			this.MemberKind4 = this.memberKindVMs.First((MemberKindVM a) => a.Object == documentTreeViewSettings.MemberKind4);
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x000BD20C File Offset: 0x000BB40C
		private static string ToString(MemberKind o)
		{
			switch (o)
			{
			case MemberKind.NestedTypes:
				return dnSpy_Resources.MemberKind_NestedTypes;
			case MemberKind.Fields:
				return dnSpy_Resources.MemberKind_Fields;
			case MemberKind.Events:
				return dnSpy_Resources.MemberKind_Events;
			case MemberKind.Properties:
				return dnSpy_Resources.MemberKind_Properties;
			case MemberKind.Methods:
				return dnSpy_Resources.MemberKind_Methods;
			default:
				return "???";
			}
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x000BD258 File Offset: 0x000BB458
		private static string ToString(DocumentFilterType o)
		{
			switch (o)
			{
			case DocumentFilterType.All:
				return dnSpy_Resources.DocumentFilterType_All;
			case DocumentFilterType.AllSupported:
				return dnSpy_Resources.DocumentFilterType_AllSupported;
			case DocumentFilterType.DotNetOnly:
				return dnSpy_Resources.DocumentFilterType_DotNetOnly;
			default:
				return "???";
			}
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x000BD285 File Offset: 0x000BB485
		public override void OnApply()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x000BD28C File Offset: 0x000BB48C
		public void OnApply(IAppRefreshSettings appRefreshSettings)
		{
			this.documentTreeViewSettings.ShowToken = this.ShowToken;
			this.documentTreeViewSettings.ShowAssemblyVersion = this.ShowAssemblyVersion;
			this.documentTreeViewSettings.ShowAssemblyPublicKeyToken = this.ShowAssemblyPublicKeyToken;
			this.documentTreeViewSettings.SingleClickExpandsTreeViewChildren = this.SingleClickExpandsTreeViewChildren;
			this.documentTreeViewSettings.SyntaxHighlight = this.SyntaxHighlight;
			this.documentTreeViewSettings.FilterDraggedItems = this.FilterDraggedItems.FilterType;
			if (this.documentTreeViewSettings.MemberKind0 != this.MemberKind0.Object || this.documentTreeViewSettings.MemberKind1 != this.MemberKind1.Object || this.documentTreeViewSettings.MemberKind2 != this.MemberKind2.Object || this.documentTreeViewSettings.MemberKind3 != this.MemberKind3.Object || this.documentTreeViewSettings.MemberKind4 != this.MemberKind4.Object)
			{
				appRefreshSettings.Add(DocumentTreeViewAppSettingsConstants.REFRESH_ASSEMBLY_EXPLORER_MEMBER_ORDER, null);
				this.documentTreeViewSettings.MemberKind0 = this.MemberKind0.Object;
				this.documentTreeViewSettings.MemberKind1 = this.MemberKind1.Object;
				this.documentTreeViewSettings.MemberKind2 = this.MemberKind2.Object;
				this.documentTreeViewSettings.MemberKind3 = this.MemberKind3.Object;
				this.documentTreeViewSettings.MemberKind4 = this.MemberKind4.Object;
			}
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x000BD400 File Offset: 0x000BB600
		public override string[] GetSearchStrings()
		{
			return (from a in this.MemberKindsArray
			select a.Text).Concat(from a in this.DocumentFilterTypes
			select a.Text).ToArray<string>();
		}

		// Token: 0x040011DD RID: 4573
		private readonly DocumentTreeViewSettingsImpl documentTreeViewSettings;

		// Token: 0x040011DE RID: 4574
		private bool showToken;

		// Token: 0x040011DF RID: 4575
		private bool showAssemblyVersion;

		// Token: 0x040011E0 RID: 4576
		private bool showAssemblyPublicKeyToken;

		// Token: 0x040011E1 RID: 4577
		private bool singleClickExpandsTreeViewChildren;

		// Token: 0x040011E2 RID: 4578
		private bool syntaxHighlight;

		// Token: 0x040011E4 RID: 4580
		private DocumentFilterTypeVM filterDraggedItems;

		// Token: 0x040011E5 RID: 4581
		private readonly MemberKindVM[] memberKindVMs;

		// Token: 0x040011E6 RID: 4582
		private readonly MemberKindVM[] memberKindVMs2;
	}
}
