using System;
using System.Reflection;

namespace dnlib.DotNet
{
	// Token: 0x02000055 RID: 85
	public class AssemblyRefUser : AssemblyRef
	{
		// Token: 0x060003BE RID: 958 RVA: 0x0000A28D File Offset: 0x0000848D
		public static AssemblyRefUser CreateMscorlibReferenceCLR10()
		{
			return new AssemblyRefUser("mscorlib", new Version(1, 0, 3300, 0), new PublicKeyToken("b77a5c561934e089"));
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0000A2B5 File Offset: 0x000084B5
		public static AssemblyRefUser CreateMscorlibReferenceCLR11()
		{
			return new AssemblyRefUser("mscorlib", new Version(1, 0, 5000, 0), new PublicKeyToken("b77a5c561934e089"));
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0000A2DD File Offset: 0x000084DD
		public static AssemblyRefUser CreateMscorlibReferenceCLR20()
		{
			return new AssemblyRefUser("mscorlib", new Version(2, 0, 0, 0), new PublicKeyToken("b77a5c561934e089"));
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0000A301 File Offset: 0x00008501
		public static AssemblyRefUser CreateMscorlibReferenceCLR40()
		{
			return new AssemblyRefUser("mscorlib", new Version(4, 0, 0, 0), new PublicKeyToken("b77a5c561934e089"));
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000A325 File Offset: 0x00008525
		public AssemblyRefUser() : this(UTF8String.Empty)
		{
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000A332 File Offset: 0x00008532
		public AssemblyRefUser(UTF8String name) : this(name, new Version(0, 0, 0, 0))
		{
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000A344 File Offset: 0x00008544
		public AssemblyRefUser(UTF8String name, Version version) : this(name, version, new PublicKey())
		{
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000A353 File Offset: 0x00008553
		public AssemblyRefUser(UTF8String name, Version version, PublicKeyBase publicKey) : this(name, version, publicKey, UTF8String.Empty)
		{
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000A364 File Offset: 0x00008564
		public AssemblyRefUser(UTF8String name, Version version, PublicKeyBase publicKey, UTF8String locale)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (locale == null)
			{
				throw new ArgumentNullException("locale");
			}
			this.name = name;
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this.version = version;
			this.publicKeyOrToken = publicKey;
			this.culture = locale;
			this.attributes = ((publicKey is PublicKey) ? 1 : 0);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000A3D2 File Offset: 0x000085D2
		public AssemblyRefUser(AssemblyName asmName) : this(new AssemblyNameInfo(asmName))
		{
			this.attributes = (int)asmName.Flags;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000A3EC File Offset: 0x000085EC
		public AssemblyRefUser(IAssembly assembly)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("asmName");
			}
			this.version = (assembly.Version ?? new Version(0, 0, 0, 0));
			this.publicKeyOrToken = assembly.PublicKeyOrToken;
			this.name = (UTF8String.IsNullOrEmpty(assembly.Name) ? UTF8String.Empty : assembly.Name);
			this.culture = assembly.Culture;
			this.attributes = (int)(((this.publicKeyOrToken is PublicKey) ? AssemblyAttributes.PublicKey : AssemblyAttributes.None) | assembly.ContentType);
		}
	}
}
