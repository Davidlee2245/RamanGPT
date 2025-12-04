using System;

namespace dnlib.PE
{
	// Token: 0x0200002F RID: 47
	public static class MachineExtensions
	{
		// Token: 0x06000138 RID: 312 RVA: 0x00004178 File Offset: 0x00002378
		public static bool Is64Bit(this Machine machine)
		{
			if (machine <= Machine.AMD64_Native_NetBSD)
			{
				if (machine <= Machine.ARM64_Native_FreeBSD)
				{
					if (machine != Machine.IA64 && machine != Machine.ARM64_Native_FreeBSD)
					{
						return false;
					}
				}
				else if (machine != Machine.AMD64_Native_FreeBSD && machine != Machine.AMD64 && machine != Machine.AMD64_Native_NetBSD)
				{
					return false;
				}
			}
			else if (machine <= Machine.AMD64_Native_Apple)
			{
				if (machine != Machine.ARM64 && machine != Machine.ARM64_Native_NetBSD && machine != Machine.AMD64_Native_Apple)
				{
					return false;
				}
			}
			else if (machine != Machine.ARM64_Native_Linux && machine != Machine.ARM64_Native_Apple && machine != Machine.AMD64_Native_Linux)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000041FE File Offset: 0x000023FE
		public static bool IsI386(this Machine machine)
		{
			if (machine <= Machine.I386_Native_NetBSD)
			{
				if (machine != Machine.I386 && machine != Machine.I386_Native_NetBSD)
				{
					return false;
				}
			}
			else if (machine != Machine.I386_Native_Apple && machine != Machine.I386_Native_Linux && machine != Machine.I386_Native_FreeBSD)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00004235 File Offset: 0x00002435
		public static bool IsAMD64(this Machine machine)
		{
			if (machine <= Machine.AMD64)
			{
				if (machine != Machine.AMD64_Native_FreeBSD && machine != Machine.AMD64)
				{
					return false;
				}
			}
			else if (machine != Machine.AMD64_Native_NetBSD && machine != Machine.AMD64_Native_Apple && machine != Machine.AMD64_Native_Linux)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000426C File Offset: 0x0000246C
		public static bool IsARMNT(this Machine machine)
		{
			if (machine <= Machine.ARMNT_Native_NetBSD)
			{
				if (machine != Machine.ARMNT && machine != Machine.ARMNT_Native_NetBSD)
				{
					return false;
				}
			}
			else if (machine != Machine.ARMNT_Native_Apple && machine != Machine.ARMNT_Native_Linux && machine != Machine.ARMNT_Native_FreeBSD)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000042A3 File Offset: 0x000024A3
		public static bool IsARM64(this Machine machine)
		{
			if (machine <= Machine.ARM64)
			{
				if (machine != Machine.ARM64_Native_FreeBSD && machine != Machine.ARM64)
				{
					return false;
				}
			}
			else if (machine != Machine.ARM64_Native_NetBSD && machine != Machine.ARM64_Native_Linux && machine != Machine.ARM64_Native_Apple)
			{
				return false;
			}
			return true;
		}
	}
}
