using System;

namespace dnlib.W32Resources
{
	// Token: 0x0200000B RID: 11
	public readonly struct ResourceName : IComparable<ResourceName>, IEquatable<ResourceName>
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0000259F File Offset: 0x0000079F
		public bool HasId
		{
			get
			{
				return this.name == null;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000025AA File Offset: 0x000007AA
		public bool HasName
		{
			get
			{
				return this.name != null;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000025B8 File Offset: 0x000007B8
		public int Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000025C0 File Offset: 0x000007C0
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000025C8 File Offset: 0x000007C8
		public ResourceName(int id)
		{
			this.id = id;
			this.name = null;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000025D8 File Offset: 0x000007D8
		public ResourceName(string name)
		{
			this.id = 0;
			this.name = name;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000025E8 File Offset: 0x000007E8
		public static implicit operator ResourceName(int id)
		{
			return new ResourceName(id);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000025F0 File Offset: 0x000007F0
		public static implicit operator ResourceName(string name)
		{
			return new ResourceName(name);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000025F8 File Offset: 0x000007F8
		public static bool operator <(ResourceName left, ResourceName right)
		{
			return left.CompareTo(right) < 0;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002605 File Offset: 0x00000805
		public static bool operator <=(ResourceName left, ResourceName right)
		{
			return left.CompareTo(right) <= 0;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002615 File Offset: 0x00000815
		public static bool operator >(ResourceName left, ResourceName right)
		{
			return left.CompareTo(right) > 0;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002622 File Offset: 0x00000822
		public static bool operator >=(ResourceName left, ResourceName right)
		{
			return left.CompareTo(right) >= 0;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002632 File Offset: 0x00000832
		public static bool operator ==(ResourceName left, ResourceName right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000263C File Offset: 0x0000083C
		public static bool operator !=(ResourceName left, ResourceName right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x0000264C File Offset: 0x0000084C
		public int CompareTo(ResourceName other)
		{
			if (this.HasId != other.HasId)
			{
				if (!this.HasName)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				if (this.HasId)
				{
					return this.id.CompareTo(other.id);
				}
				return this.name.ToUpperInvariant().CompareTo(other.name.ToUpperInvariant());
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000026AC File Offset: 0x000008AC
		public bool Equals(ResourceName other)
		{
			return this.CompareTo(other) == 0;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000026B8 File Offset: 0x000008B8
		public override bool Equals(object obj)
		{
			return obj is ResourceName && this.Equals((ResourceName)obj);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000026D0 File Offset: 0x000008D0
		public override int GetHashCode()
		{
			if (this.HasId)
			{
				return this.id;
			}
			return this.name.GetHashCode();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000026EC File Offset: 0x000008EC
		public override string ToString()
		{
			if (!this.HasId)
			{
				return this.name;
			}
			return this.id.ToString();
		}

		// Token: 0x04000012 RID: 18
		private readonly int id;

		// Token: 0x04000013 RID: 19
		private readonly string name;
	}
}
