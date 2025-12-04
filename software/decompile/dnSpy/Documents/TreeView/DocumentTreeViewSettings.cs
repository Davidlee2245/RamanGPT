using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200053F RID: 1343
	internal class DocumentTreeViewSettings : ViewModelBase, IDocumentTreeViewSettings, INotifyPropertyChanged
	{
		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06002AFE RID: 11006 RVA: 0x000B15FE File Offset: 0x000AF7FE
		// (set) Token: 0x06002AFF RID: 11007 RVA: 0x000B1606 File Offset: 0x000AF806
		public bool SyntaxHighlight
		{
			get
			{
				return this.syntaxHighlightDocumentTreeView;
			}
			set
			{
				if (this.syntaxHighlightDocumentTreeView != value)
				{
					this.syntaxHighlightDocumentTreeView = value;
					base.OnPropertyChanged("SyntaxHighlight");
				}
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06002B00 RID: 11008 RVA: 0x000B1623 File Offset: 0x000AF823
		// (set) Token: 0x06002B01 RID: 11009 RVA: 0x000B162B File Offset: 0x000AF82B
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

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06002B02 RID: 11010 RVA: 0x000B1648 File Offset: 0x000AF848
		// (set) Token: 0x06002B03 RID: 11011 RVA: 0x000B1650 File Offset: 0x000AF850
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

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06002B04 RID: 11012 RVA: 0x000B166D File Offset: 0x000AF86D
		// (set) Token: 0x06002B05 RID: 11013 RVA: 0x000B1675 File Offset: 0x000AF875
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

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x06002B06 RID: 11014 RVA: 0x000B1692 File Offset: 0x000AF892
		// (set) Token: 0x06002B07 RID: 11015 RVA: 0x000B169A File Offset: 0x000AF89A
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

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x06002B08 RID: 11016 RVA: 0x000B16B7 File Offset: 0x000AF8B7
		// (set) Token: 0x06002B09 RID: 11017 RVA: 0x000B16BA File Offset: 0x000AF8BA
		public bool DeserializeResources
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x06002B0A RID: 11018 RVA: 0x000B16BC File Offset: 0x000AF8BC
		// (set) Token: 0x06002B0B RID: 11019 RVA: 0x000B16C4 File Offset: 0x000AF8C4
		public DocumentFilterType FilterDraggedItems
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

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x06002B0C RID: 11020 RVA: 0x000B16E1 File Offset: 0x000AF8E1
		// (set) Token: 0x06002B0D RID: 11021 RVA: 0x000B16EB File Offset: 0x000AF8EB
		public MemberKind MemberKind0
		{
			get
			{
				return this.memberKinds[0];
			}
			set
			{
				this.SetMemberKind(0, value);
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x06002B0E RID: 11022 RVA: 0x000B16F5 File Offset: 0x000AF8F5
		// (set) Token: 0x06002B0F RID: 11023 RVA: 0x000B16FF File Offset: 0x000AF8FF
		public MemberKind MemberKind1
		{
			get
			{
				return this.memberKinds[1];
			}
			set
			{
				this.SetMemberKind(1, value);
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x06002B10 RID: 11024 RVA: 0x000B1709 File Offset: 0x000AF909
		// (set) Token: 0x06002B11 RID: 11025 RVA: 0x000B1713 File Offset: 0x000AF913
		public MemberKind MemberKind2
		{
			get
			{
				return this.memberKinds[2];
			}
			set
			{
				this.SetMemberKind(2, value);
			}
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06002B12 RID: 11026 RVA: 0x000B171D File Offset: 0x000AF91D
		// (set) Token: 0x06002B13 RID: 11027 RVA: 0x000B1727 File Offset: 0x000AF927
		public MemberKind MemberKind3
		{
			get
			{
				return this.memberKinds[3];
			}
			set
			{
				this.SetMemberKind(3, value);
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06002B14 RID: 11028 RVA: 0x000B1731 File Offset: 0x000AF931
		// (set) Token: 0x06002B15 RID: 11029 RVA: 0x000B173B File Offset: 0x000AF93B
		public MemberKind MemberKind4
		{
			get
			{
				return this.memberKinds[4];
			}
			set
			{
				this.SetMemberKind(4, value);
			}
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x000B1748 File Offset: 0x000AF948
		private void SetMemberKind(int index, MemberKind newValue)
		{
			if (this.memberKinds[index] == newValue)
			{
				return;
			}
			int otherIndex = Array.IndexOf<MemberKind>(this.memberKinds, newValue);
			if (otherIndex >= 0)
			{
				this.memberKinds[otherIndex] = this.memberKinds[index];
				this.memberKinds[index] = newValue;
				base.OnPropertyChanged(string.Format(DocumentTreeViewSettings.MemberKind_format, otherIndex));
			}
			base.OnPropertyChanged(string.Format(DocumentTreeViewSettings.MemberKind_format, index));
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x000B17B7 File Offset: 0x000AF9B7
		public DocumentTreeViewSettings Clone()
		{
			return this.CopyTo(new DocumentTreeViewSettings());
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x000B17C4 File Offset: 0x000AF9C4
		public DocumentTreeViewSettings CopyTo(DocumentTreeViewSettings other)
		{
			other.SyntaxHighlight = this.SyntaxHighlight;
			other.SingleClickExpandsTreeViewChildren = this.SingleClickExpandsTreeViewChildren;
			other.ShowAssemblyVersion = this.ShowAssemblyVersion;
			other.ShowAssemblyPublicKeyToken = this.ShowAssemblyPublicKeyToken;
			other.ShowToken = this.ShowToken;
			other.DeserializeResources = this.DeserializeResources;
			other.FilterDraggedItems = this.FilterDraggedItems;
			other.MemberKind0 = this.MemberKind0;
			other.MemberKind1 = this.MemberKind1;
			other.MemberKind2 = this.MemberKind2;
			other.MemberKind3 = this.MemberKind3;
			other.MemberKind4 = this.MemberKind4;
			return other;
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x000B1864 File Offset: 0x000AFA64
		public DocumentTreeViewSettings()
		{
			MemberKind[] array = new MemberKind[5];
			RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.A88D6998F275D804149B86803C521775573513EB4DA619F60B48FEFCA9DCDE92).FieldHandle);
			this.memberKinds = array;
			base..ctor();
		}

		// Token: 0x040010B2 RID: 4274
		private bool syntaxHighlightDocumentTreeView = true;

		// Token: 0x040010B3 RID: 4275
		private bool singleClickExpandsTreeViewChildren = true;

		// Token: 0x040010B4 RID: 4276
		private bool showAssemblyVersion = true;

		// Token: 0x040010B5 RID: 4277
		private bool showAssemblyPublicKeyToken;

		// Token: 0x040010B6 RID: 4278
		private bool showToken = true;

		// Token: 0x040010B7 RID: 4279
		private DocumentFilterType filterDraggedItems = DocumentFilterType.AllSupported;

		// Token: 0x040010B8 RID: 4280
		private MemberKind[] memberKinds;

		// Token: 0x040010B9 RID: 4281
		private static string MemberKind_format = "MemberKind0".Substring(0, "MemberKind0".Length - 1) + "{0}";
	}
}
