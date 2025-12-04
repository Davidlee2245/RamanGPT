using System;

namespace MS.Internal.PresentationCore
{
	// Token: 0x0200038D RID: 909
	internal class WeakRefKey : WeakReference
	{
		// Token: 0x06002523 RID: 9507 RVA: 0x00107895 File Offset: 0x00105E95
		public WeakRefKey(object target) : base(target)
		{
			this._hashCode = target.GetHashCode();
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x001078AA File Offset: 0x00105EAA
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x001078B4 File Offset: 0x00105EB4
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

		// Token: 0x06002526 RID: 9510 RVA: 0x001078F1 File Offset: 0x00105EF1
		public static bool operator ==(WeakRefKey left, WeakRefKey right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x06002527 RID: 9511 RVA: 0x00107902 File Offset: 0x00105F02
		public static bool operator !=(WeakRefKey left, WeakRefKey right)
		{
			return !(left == right);
		}

		// Token: 0x04001BC1 RID: 7105
		private readonly int _hashCode;
	}
}
