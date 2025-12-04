using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000154 RID: 340
	[FriendAccessAllowed]
	internal class ModifiedValue
	{
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x0004F700 File Offset: 0x0004DD00
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x0004F729 File Offset: 0x0004DD29
		internal object BaseValue
		{
			get
			{
				ModifiedValue.BaseValueWeakReference baseValueWeakReference = this._baseValue as ModifiedValue.BaseValueWeakReference;
				if (baseValueWeakReference == null)
				{
					return this._baseValue;
				}
				return baseValueWeakReference.Target;
			}
			set
			{
				this._baseValue = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0004F732 File Offset: 0x0004DD32
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x0004F73A File Offset: 0x0004DD3A
		internal object ExpressionValue
		{
			get
			{
				return this._expressionValue;
			}
			set
			{
				this._expressionValue = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0004F743 File Offset: 0x0004DD43
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x0004F74B File Offset: 0x0004DD4B
		internal object AnimatedValue
		{
			get
			{
				return this._animatedValue;
			}
			set
			{
				this._animatedValue = value;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x0004F754 File Offset: 0x0004DD54
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x0004F75C File Offset: 0x0004DD5C
		internal object CoercedValue
		{
			get
			{
				return this._coercedValue;
			}
			set
			{
				this._coercedValue = value;
			}
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0004F765 File Offset: 0x0004DD65
		internal void SetBaseValue(object value, bool useWeakReference)
		{
			this._baseValue = ((useWeakReference && !value.GetType().IsValueType) ? new ModifiedValue.BaseValueWeakReference(value) : value);
		}

		// Token: 0x040011D6 RID: 4566
		private object _baseValue;

		// Token: 0x040011D7 RID: 4567
		private object _expressionValue;

		// Token: 0x040011D8 RID: 4568
		private object _animatedValue;

		// Token: 0x040011D9 RID: 4569
		private object _coercedValue;

		// Token: 0x02000317 RID: 791
		private class BaseValueWeakReference : WeakReference
		{
			// Token: 0x060016BF RID: 5823 RVA: 0x000619DC File Offset: 0x0005FFDC
			public BaseValueWeakReference(object target) : base(target)
			{
			}
		}
	}
}
