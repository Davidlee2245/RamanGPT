using System;

namespace System.Xaml
{
	// Token: 0x02000056 RID: 86
	internal class WeakRefKey : WeakReference
	{
		// Token: 0x06000426 RID: 1062 RVA: 0x00028F21 File Offset: 0x00027D21
		public WeakRefKey(object target) : base(target)
		{
			this._hashCode = target.GetHashCode();
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00028F36 File Offset: 0x00027D36
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00028F40 File Offset: 0x00027D40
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

		// Token: 0x06000429 RID: 1065 RVA: 0x00028F7D File Offset: 0x00027D7D
		public static bool operator ==(WeakRefKey left, WeakRefKey right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00028F8E File Offset: 0x00027D8E
		public static bool operator !=(WeakRefKey left, WeakRefKey right)
		{
			return !(left == right);
		}

		// Token: 0x040002A8 RID: 680
		private readonly int _hashCode;
	}
}
