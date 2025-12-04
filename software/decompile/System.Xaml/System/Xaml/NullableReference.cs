using System;
using System.Threading;

namespace System.Xaml
{
	// Token: 0x02000038 RID: 56
	internal struct NullableReference<T> where T : class
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x000203A9 File Offset: 0x0001F1A9
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x000203B8 File Offset: 0x0001F1B8
		public bool IsNotPresent
		{
			get
			{
				return this._value == NullableReference<T>.s_NotPresentSentinel;
			}
			set
			{
				this._value = (value ? NullableReference<T>.s_NotPresentSentinel : null);
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x000203CB File Offset: 0x0001F1CB
		public bool IsSet
		{
			get
			{
				return this._value != null;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x000203D9 File Offset: 0x0001F1D9
		public bool IsSetVolatile
		{
			get
			{
				return Thread.VolatileRead(ref this._value) != null;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x000203EC File Offset: 0x0001F1EC
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00020418 File Offset: 0x0001F218
		public T Value
		{
			get
			{
				object value = this._value;
				if (value != NullableReference<T>.s_NullSentinel)
				{
					return (T)((object)value);
				}
				return default(T);
			}
			set
			{
				this._value = ((value == null) ? NullableReference<T>.s_NullSentinel : value);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00020438 File Offset: 0x0001F238
		public void SetIfNull(T value)
		{
			object value2 = (value == null) ? NullableReference<T>.s_NullSentinel : value;
			Interlocked.CompareExchange(ref this._value, value2, null);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0002046C File Offset: 0x0001F26C
		public void SetVolatile(T value)
		{
			object value2 = (value == null) ? NullableReference<T>.s_NullSentinel : value;
			Thread.VolatileWrite(ref this._value, value2);
		}

		// Token: 0x040001FD RID: 509
		private static object s_NullSentinel = new object();

		// Token: 0x040001FE RID: 510
		private static object s_NotPresentSentinel = new object();

		// Token: 0x040001FF RID: 511
		private object _value;
	}
}
