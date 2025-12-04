using System;
using dnlib.DotNet;

namespace dnSpy.Documents
{
	// Token: 0x02000511 RID: 1297
	internal readonly struct TargetFrameworkAttributeInfo
	{
		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x060029D0 RID: 10704 RVA: 0x000AD8AB File Offset: 0x000ABAAB
		public bool IsDotNet
		{
			get
			{
				return this.Framework == ".NETCoreApp";
			}
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x000AD8BD File Offset: 0x000ABABD
		public TargetFrameworkAttributeInfo(string framework, Version version, string profile)
		{
			if (framework == null)
			{
				throw new ArgumentNullException("framework");
			}
			this.Framework = framework;
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this.Version = version;
			this.Profile = profile;
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x000AD8F4 File Offset: 0x000ABAF4
		public static bool TryCreateTargetFrameworkInfo(ModuleDef module, out TargetFrameworkAttributeInfo info)
		{
			AssemblyDef asm = (module != null) ? module.Assembly : null;
			string framework;
			Version version;
			string profile;
			if (asm != null && asm.TryGetOriginalTargetFrameworkAttribute(out framework, out version, out profile))
			{
				info = new TargetFrameworkAttributeInfo(framework, version, profile);
				return true;
			}
			info = default(TargetFrameworkAttributeInfo);
			return false;
		}

		// Token: 0x0400102A RID: 4138
		public readonly string Framework;

		// Token: 0x0400102B RID: 4139
		public readonly Version Version;

		// Token: 0x0400102C RID: 4140
		public readonly string Profile;
	}
}
