using System;

namespace MS.Internal.WindowsBase
{
	// Token: 0x020000F8 RID: 248
	internal class WeakRefKey : WeakReference
	{
		// Token: 0x06000805 RID: 2053 RVA: 0x0004173D File Offset: 0x0003FD3D
		public WeakRefKey(object target) : base(target)
		{
			this._hashCode = target.GetHashCode();
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00041752 File Offset: 0x0003FD52
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0004175C File Offset: 0x0003FD5C
		public override bool Equals(object o)
		{
			WeakRefKey weakRefKey = o as WeakRefKey;
			if (weakRefKey != null)
			{
				object target = this.Target;
				object target2 = weakRefKey.Target;
				if (target != null && target2 != null)
				{
					return target == target2;
				}
			}
			return base.Equals(o);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00041799 File Offset: 0x0003FD99
		public static bool operator ==(WeakRefKey left, WeakRefKey right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x000417AA File Offset: 0x0003FDAA
		public static bool operator !=(WeakRefKey left, WeakRefKey right)
		{
			return !(left == right);
		}

		// Token: 0x04000D9C RID: 3484
		private readonly int _hashCode;
	}
}
