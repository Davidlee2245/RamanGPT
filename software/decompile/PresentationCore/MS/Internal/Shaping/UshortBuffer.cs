using System;

namespace MS.Internal.Shaping
{
	// Token: 0x020001AF RID: 431
	internal abstract class UshortBuffer
	{
		// Token: 0x17000334 RID: 820
		public abstract ushort this[int index]
		{
			get;
			set;
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06001442 RID: 5186
		public abstract int Length { get; }

		// Token: 0x06001443 RID: 5187 RVA: 0x000884F9 File Offset: 0x00086AF9
		public virtual ushort[] ToArray()
		{
			return null;
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x000884F9 File Offset: 0x00086AF9
		public virtual ushort[] GetSubsetCopy(int index, int count)
		{
			return null;
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x00087B63 File Offset: 0x00086163
		public virtual void Insert(int index, int count, int length)
		{
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x00087B63 File Offset: 0x00086163
		public virtual void Remove(int index, int count, int length)
		{
		}

		// Token: 0x04000DBF RID: 3519
		protected int _leap;
	}
}
