using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x02000052 RID: 82
	public readonly struct AssemblyNameComparer : IEqualityComparer<IAssembly>
	{
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00009729 File Offset: 0x00007929
		public bool CompareName
		{
			get
			{
				return (this.flags & AssemblyNameComparerFlags.Name) > (AssemblyNameComparerFlags)0;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00009736 File Offset: 0x00007936
		public bool CompareVersion
		{
			get
			{
				return (this.flags & AssemblyNameComparerFlags.Version) > (AssemblyNameComparerFlags)0;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00009743 File Offset: 0x00007943
		public bool ComparePublicKeyToken
		{
			get
			{
				return (this.flags & AssemblyNameComparerFlags.PublicKeyToken) > (AssemblyNameComparerFlags)0;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00009750 File Offset: 0x00007950
		public bool CompareCulture
		{
			get
			{
				return (this.flags & AssemblyNameComparerFlags.Culture) > (AssemblyNameComparerFlags)0;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000975D File Offset: 0x0000795D
		public bool CompareContentType
		{
			get
			{
				return (this.flags & AssemblyNameComparerFlags.ContentType) > (AssemblyNameComparerFlags)0;
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000976B File Offset: 0x0000796B
		public AssemblyNameComparer(AssemblyNameComparerFlags flags)
		{
			this.flags = flags;
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00009774 File Offset: 0x00007974
		public int CompareTo(IAssembly a, IAssembly b)
		{
			if (a == b)
			{
				return 0;
			}
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			int result;
			if (this.CompareName && (result = UTF8String.CaseInsensitiveCompareTo(a.Name, b.Name)) != 0)
			{
				return result;
			}
			if (this.CompareVersion && (result = Utils.CompareTo(a.Version, b.Version)) != 0)
			{
				return result;
			}
			if (this.ComparePublicKeyToken && (result = PublicKeyBase.TokenCompareTo(a.PublicKeyOrToken, b.PublicKeyOrToken)) != 0)
			{
				return result;
			}
			if (this.CompareCulture && (result = Utils.LocaleCompareTo(a.Culture, b.Culture)) != 0)
			{
				return result;
			}
			if (this.CompareContentType && (result = a.ContentType.CompareTo(b.ContentType)) != 0)
			{
				return result;
			}
			return 0;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000983B File Offset: 0x00007A3B
		public bool Equals(IAssembly a, IAssembly b)
		{
			return this.CompareTo(a, b) == 0;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00009848 File Offset: 0x00007A48
		public int CompareClosest(IAssembly requested, IAssembly a, IAssembly b)
		{
			if (a == b)
			{
				return 0;
			}
			if (a == null)
			{
				if (!this.CompareName)
				{
					return 1;
				}
				if (!UTF8String.CaseInsensitiveEquals(requested.Name, b.Name))
				{
					return 0;
				}
				return 1;
			}
			else if (b == null)
			{
				if (!this.CompareName)
				{
					return 0;
				}
				if (!UTF8String.CaseInsensitiveEquals(requested.Name, a.Name))
				{
					return 1;
				}
				return 0;
			}
			else
			{
				if (this.CompareName)
				{
					bool flag = UTF8String.CaseInsensitiveEquals(requested.Name, a.Name);
					bool flag2 = UTF8String.CaseInsensitiveEquals(requested.Name, b.Name);
					if (flag && !flag2)
					{
						return 0;
					}
					if (!flag && flag2)
					{
						return 1;
					}
					if (!flag && !flag2)
					{
						return -1;
					}
				}
				if (this.ComparePublicKeyToken)
				{
					bool flag3;
					bool flag4;
					if (PublicKeyBase.IsNullOrEmpty2(requested.PublicKeyOrToken))
					{
						flag3 = PublicKeyBase.IsNullOrEmpty2(a.PublicKeyOrToken);
						flag4 = PublicKeyBase.IsNullOrEmpty2(b.PublicKeyOrToken);
					}
					else
					{
						flag3 = PublicKeyBase.TokenEquals(requested.PublicKeyOrToken, a.PublicKeyOrToken);
						flag4 = PublicKeyBase.TokenEquals(requested.PublicKeyOrToken, b.PublicKeyOrToken);
					}
					if (flag3 && !flag4)
					{
						return 0;
					}
					if (!flag3 && flag4)
					{
						return 1;
					}
				}
				if (!this.CompareVersion || Utils.Equals(a.Version, b.Version))
				{
					if (this.CompareCulture)
					{
						bool flag5 = Utils.LocaleEquals(requested.Culture, a.Culture);
						bool flag6 = Utils.LocaleEquals(requested.Culture, b.Culture);
						if (flag5 && !flag6)
						{
							return 0;
						}
						if (!flag5 && flag6)
						{
							return 1;
						}
					}
					if (this.CompareContentType)
					{
						bool flag7 = requested.ContentType == a.ContentType;
						bool flag8 = requested.ContentType == b.ContentType;
						if (flag7 && !flag8)
						{
							return 0;
						}
						if (!flag7 && flag8)
						{
							return 1;
						}
					}
					return -1;
				}
				Version version = Utils.CreateVersionWithNoUndefinedValues(requested.Version);
				if (version == new Version(0, 0, 0, 0))
				{
					version = new Version(65535, 65535, 65535, 65535);
				}
				int num = Utils.CompareTo(a.Version, version);
				int num2 = Utils.CompareTo(b.Version, version);
				if (num == 0)
				{
					return 0;
				}
				if (num2 == 0)
				{
					return 1;
				}
				if (num > 0 && num2 < 0)
				{
					return 0;
				}
				if (num < 0 && num2 > 0)
				{
					return 1;
				}
				if (num > 0)
				{
					if (Utils.CompareTo(a.Version, b.Version) >= 0)
					{
						return 1;
					}
					return 0;
				}
				else
				{
					if (Utils.CompareTo(a.Version, b.Version) <= 0)
					{
						return 1;
					}
					return 0;
				}
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00009AA4 File Offset: 0x00007CA4
		public int GetHashCode(IAssembly a)
		{
			if (a == null)
			{
				return 0;
			}
			int num = 0;
			if (this.CompareName)
			{
				num += UTF8String.GetHashCode(a.Name);
			}
			if (this.CompareVersion)
			{
				num += Utils.CreateVersionWithNoUndefinedValues(a.Version).GetHashCode();
			}
			if (this.ComparePublicKeyToken)
			{
				num += PublicKeyBase.GetHashCodeToken(a.PublicKeyOrToken);
			}
			if (this.CompareCulture)
			{
				num += Utils.GetHashCodeLocale(a.Culture);
			}
			if (this.CompareContentType)
			{
				num = (int)((uint)num + a.ContentType);
			}
			return num;
		}

		// Token: 0x04000176 RID: 374
		public static readonly AssemblyNameComparer CompareAll = new AssemblyNameComparer(AssemblyNameComparerFlags.All);

		// Token: 0x04000177 RID: 375
		public static readonly AssemblyNameComparer NameAndPublicKeyTokenOnly = new AssemblyNameComparer(AssemblyNameComparerFlags.Name | AssemblyNameComparerFlags.PublicKeyToken);

		// Token: 0x04000178 RID: 376
		public static readonly AssemblyNameComparer NameOnly = new AssemblyNameComparer(AssemblyNameComparerFlags.Name);

		// Token: 0x04000179 RID: 377
		private readonly AssemblyNameComparerFlags flags;
	}
}
