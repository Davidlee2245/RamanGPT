using System;
using System.Text;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000F0 RID: 240
	[FriendAccessAllowed]
	internal class VersionPair : IComparable
	{
		// Token: 0x060007E1 RID: 2017 RVA: 0x00041068 File Offset: 0x0003F668
		internal VersionPair(short major, short minor)
		{
			if (major < 0)
			{
				throw new ArgumentOutOfRangeException("major", SR.Get("VersionNumberComponentNegative"));
			}
			if (minor < 0)
			{
				throw new ArgumentOutOfRangeException("minor", SR.Get("VersionNumberComponentNegative"));
			}
			this._major = major;
			this._minor = minor;
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x000410BB File Offset: 0x0003F6BB
		public short Major
		{
			get
			{
				return this._major;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x000410C3 File Offset: 0x0003F6C3
		public short Minor
		{
			get
			{
				return this._minor;
			}
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x000410CC File Offset: 0x0003F6CC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("(");
			stringBuilder.Append(this._major);
			stringBuilder.Append(",");
			stringBuilder.Append(this._minor);
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0004111C File Offset: 0x0003F71C
		public static bool operator ==(VersionPair v1, VersionPair v2)
		{
			bool result = false;
			if (v1 == null && v2 == null)
			{
				result = true;
			}
			else if (v1 != null && v2 != null && v1.Major == v2.Major && v1.Minor == v2.Minor)
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0004115A File Offset: 0x0003F75A
		public static bool operator !=(VersionPair v1, VersionPair v2)
		{
			return !(v1 == v2);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00041168 File Offset: 0x0003F768
		public static bool operator <(VersionPair v1, VersionPair v2)
		{
			bool result = false;
			if (v1 == null && v2 != null)
			{
				result = true;
			}
			else if (v1 != null && v2 != null && (v1.Major < v2.Major || (v1.Major == v2.Major && v1.Minor < v2.Minor)))
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x000411B4 File Offset: 0x0003F7B4
		public static bool operator >(VersionPair v1, VersionPair v2)
		{
			bool result = false;
			if (v1 != null && v2 == null)
			{
				result = true;
			}
			else if (v1 != null && v2 != null && !(v1 < v2) && v1 != v2)
			{
				return true;
			}
			return result;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x000411E8 File Offset: 0x0003F7E8
		public static bool operator <=(VersionPair v1, VersionPair v2)
		{
			return !(v1 > v2);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x000411F6 File Offset: 0x0003F7F6
		public static bool operator >=(VersionPair v1, VersionPair v2)
		{
			return !(v1 < v2);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00041204 File Offset: 0x0003F804
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj.GetType() != base.GetType())
			{
				return false;
			}
			VersionPair v = (VersionPair)obj;
			return !(this != v);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0004123E File Offset: 0x0003F83E
		public override int GetHashCode()
		{
			return (int)this._major << (int)(16 + this._minor);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00041254 File Offset: 0x0003F854
		public int CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			if (obj.GetType() != base.GetType())
			{
				throw new ArgumentException(SR.Get("ExpectedVersionPairObject"));
			}
			VersionPair v = (VersionPair)obj;
			if (this.Equals(obj))
			{
				return 0;
			}
			if (this < v)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x04000D6A RID: 3434
		private short _major;

		// Token: 0x04000D6B RID: 3435
		private short _minor;
	}
}
