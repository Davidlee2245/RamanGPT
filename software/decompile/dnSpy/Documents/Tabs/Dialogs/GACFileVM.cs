using System;
using System.Diagnostics;
using System.IO;
using dnlib.DotNet;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000666 RID: 1638
	internal sealed class GACFileVM : ViewModelBase
	{
		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x0600318A RID: 12682 RVA: 0x000C7BEE File Offset: 0x000C5DEE
		public object NameObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x0600318B RID: 12683 RVA: 0x000C7BF1 File Offset: 0x000C5DF1
		public object VersionObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x0600318C RID: 12684 RVA: 0x000C7BF4 File Offset: 0x000C5DF4
		public string Name
		{
			get
			{
				return this.gacFileInfo.Assembly.Name;
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x0600318D RID: 12685 RVA: 0x000C7C0B File Offset: 0x000C5E0B
		public Version Version
		{
			get
			{
				return this.gacFileInfo.Assembly.Version;
			}
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x0600318E RID: 12686 RVA: 0x000C7C1D File Offset: 0x000C5E1D
		public bool IsExe
		{
			get
			{
				return this.gacFileInfo.Path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x0600318F RID: 12687 RVA: 0x000C7C35 File Offset: 0x000C5E35
		public string Path
		{
			get
			{
				return this.gacFileInfo.Path;
			}
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06003190 RID: 12688 RVA: 0x000C7C42 File Offset: 0x000C5E42
		public IAssembly Assembly
		{
			get
			{
				return this.gacFileInfo.Assembly;
			}
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06003191 RID: 12689 RVA: 0x000C7C4F File Offset: 0x000C5E4F
		public OpenFromGACVM Owner { get; }

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06003192 RID: 12690 RVA: 0x000C7C58 File Offset: 0x000C5E58
		public string VersionString
		{
			get
			{
				string result;
				if ((result = this.versionString) == null)
				{
					result = (this.versionString = (this.Version ?? new Version(0, 0, 0, 0)).ToString());
				}
				return result;
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06003193 RID: 12691 RVA: 0x000C7C90 File Offset: 0x000C5E90
		public string CreatedBy
		{
			get
			{
				if (this.createdBy == null)
				{
					this.CalculateInfo();
				}
				return this.createdBy;
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06003194 RID: 12692 RVA: 0x000C7CA6 File Offset: 0x000C5EA6
		public string FileVersion
		{
			get
			{
				if (this.fileVersion == null)
				{
					this.CalculateInfo();
				}
				return this.fileVersion;
			}
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06003195 RID: 12693 RVA: 0x000C7CBC File Offset: 0x000C5EBC
		// (set) Token: 0x06003196 RID: 12694 RVA: 0x000C7CC4 File Offset: 0x000C5EC4
		public bool IsDuplicate
		{
			get
			{
				return this.isDuplicate;
			}
			set
			{
				if (this.isDuplicate != value)
				{
					this.isDuplicate = value;
					base.OnPropertyChanged("IsDuplicate");
				}
			}
		}

		// Token: 0x06003197 RID: 12695 RVA: 0x000C7CE1 File Offset: 0x000C5EE1
		public GACFileVM(OpenFromGACVM owner, GacFileInfo gacFileInfo)
		{
			this.Owner = owner;
			this.gacFileInfo = gacFileInfo;
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x000C7CF8 File Offset: 0x000C5EF8
		private string CalculateCreatedByFromAttribute()
		{
			if (!File.Exists(this.gacFileInfo.Path))
			{
				return string.Empty;
			}
			try
			{
				using (ModuleDefMD mod = ModuleDefMD.Load(this.gacFileInfo.Path, null))
				{
					return this.GetCreatedBy(mod) ?? string.Empty;
				}
			}
			catch (BadImageFormatException)
			{
			}
			catch (IOException)
			{
			}
			return string.Empty;
		}

		// Token: 0x06003199 RID: 12697 RVA: 0x000C7D84 File Offset: 0x000C5F84
		private string GetCreatedBy(ModuleDef mod)
		{
			AssemblyDef asm = mod.Assembly;
			if (asm == null)
			{
				return null;
			}
			CustomAttribute ca = asm.CustomAttributes.Find("System.Reflection.AssemblyCompanyAttribute");
			if (ca == null)
			{
				return null;
			}
			if (ca.ConstructorArguments.Count != 1)
			{
				return null;
			}
			UTF8String s = ca.ConstructorArguments[0].Value as UTF8String;
			if (UTF8String.IsNull(s))
			{
				return null;
			}
			return s;
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x000C7DF0 File Offset: 0x000C5FF0
		private void CalculateInfo()
		{
			this.createdBy = string.Empty;
			this.fileVersion = string.Empty;
			if (!File.Exists(this.gacFileInfo.Path))
			{
				return;
			}
			FileVersionInfo info = FileVersionInfo.GetVersionInfo(this.gacFileInfo.Path);
			this.fileVersion = GACFileVM.Filter(info.FileVersion ?? string.Empty);
			this.createdBy = GACFileVM.Filter(info.CompanyName);
			if (string.IsNullOrWhiteSpace(this.createdBy))
			{
				this.createdBy = (this.CalculateCreatedByFromAttribute() ?? string.Empty);
			}
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x000C7E84 File Offset: 0x000C6084
		private static string Filter(string s)
		{
			if (s == null)
			{
				return string.Empty;
			}
			if (s.Length > 512)
			{
				s = s.Substring(0, 512);
			}
			return s;
		}

		// Token: 0x04001303 RID: 4867
		private string versionString;

		// Token: 0x04001304 RID: 4868
		private string createdBy;

		// Token: 0x04001305 RID: 4869
		private string fileVersion;

		// Token: 0x04001306 RID: 4870
		private bool isDuplicate;

		// Token: 0x04001307 RID: 4871
		private readonly GacFileInfo gacFileInfo;
	}
}
