using System;
using System.Reflection;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x0200004C RID: 76
	public class AssemblyDefUser : AssemblyDef
	{
		// Token: 0x060002AB RID: 683 RVA: 0x0000749C File Offset: 0x0000569C
		public AssemblyDefUser() : this(UTF8String.Empty, new Version(0, 0, 0, 0))
		{
		}

		// Token: 0x060002AC RID: 684 RVA: 0x000074B2 File Offset: 0x000056B2
		public AssemblyDefUser(UTF8String name) : this(name, new Version(0, 0, 0, 0), new PublicKey())
		{
		}

		// Token: 0x060002AD RID: 685 RVA: 0x000074C9 File Offset: 0x000056C9
		public AssemblyDefUser(UTF8String name, Version version) : this(name, version, new PublicKey())
		{
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000074D8 File Offset: 0x000056D8
		public AssemblyDefUser(UTF8String name, Version version, PublicKey publicKey) : this(name, version, publicKey, UTF8String.Empty)
		{
		}

		// Token: 0x060002AF RID: 687 RVA: 0x000074E8 File Offset: 0x000056E8
		public AssemblyDefUser(UTF8String name, Version version, PublicKey publicKey, UTF8String locale)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (locale == null)
			{
				throw new ArgumentNullException("locale");
			}
			this.modules = new LazyList<ModuleDef>(this);
			this.name = name;
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this.version = version;
			this.publicKey = (publicKey ?? new PublicKey());
			this.culture = locale;
			this.attributes = 0;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00007560 File Offset: 0x00005760
		public AssemblyDefUser(AssemblyName asmName) : this(new AssemblyNameInfo(asmName))
		{
			this.hashAlgorithm = (AssemblyHashAlgorithm)asmName.HashAlgorithm;
			this.attributes = (int)asmName.Flags;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00007588 File Offset: 0x00005788
		public AssemblyDefUser(IAssembly asmName)
		{
			if (asmName == null)
			{
				throw new ArgumentNullException("asmName");
			}
			this.modules = new LazyList<ModuleDef>(this);
			this.name = asmName.Name;
			this.version = (asmName.Version ?? new Version(0, 0, 0, 0));
			this.publicKey = ((asmName.PublicKeyOrToken as PublicKey) ?? new PublicKey());
			this.culture = asmName.Culture;
			this.attributes = 0;
			this.hashAlgorithm = AssemblyHashAlgorithm.SHA1;
		}
	}
}
