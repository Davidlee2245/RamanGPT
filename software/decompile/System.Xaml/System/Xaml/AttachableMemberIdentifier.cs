using System;

namespace System.Xaml
{
	// Token: 0x02000007 RID: 7
	public class AttachableMemberIdentifier : IEquatable<AttachableMemberIdentifier>
	{
		// Token: 0x06000025 RID: 37 RVA: 0x0001A0EA File Offset: 0x00018EEA
		public AttachableMemberIdentifier(Type declaringType, string memberName)
		{
			this.declaringType = declaringType;
			this.memberName = memberName;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000026 RID: 38 RVA: 0x0001A100 File Offset: 0x00018F00
		public string MemberName
		{
			get
			{
				return this.memberName;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0001A108 File Offset: 0x00018F08
		public Type DeclaringType
		{
			get
			{
				return this.declaringType;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0001A110 File Offset: 0x00018F10
		public static bool operator !=(AttachableMemberIdentifier left, AttachableMemberIdentifier right)
		{
			return !(left == right);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0001A11C File Offset: 0x00018F1C
		public static bool operator ==(AttachableMemberIdentifier left, AttachableMemberIdentifier right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0001A12D File Offset: 0x00018F2D
		public override bool Equals(object obj)
		{
			return this.Equals(obj as AttachableMemberIdentifier);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0001A13B File Offset: 0x00018F3B
		public bool Equals(AttachableMemberIdentifier other)
		{
			return !(other == null) && this.declaringType == other.declaringType && this.memberName == other.memberName;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0001A170 File Offset: 0x00018F70
		public override int GetHashCode()
		{
			int num = (this.declaringType == null) ? 0 : this.declaringType.GetHashCode();
			int num2 = (this.memberName == null) ? 0 : this.memberName.GetHashCode();
			return (num << 5) + num ^ num2;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0001A1B8 File Offset: 0x00018FB8
		public override string ToString()
		{
			if (this.declaringType == null)
			{
				return this.memberName;
			}
			return this.declaringType.ToString() + "." + this.memberName;
		}

		// Token: 0x04000150 RID: 336
		private readonly Type declaringType;

		// Token: 0x04000151 RID: 337
		private readonly string memberName;
	}
}
