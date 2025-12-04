using System;

namespace dnlib.DotNet
{
	// Token: 0x0200010B RID: 267
	internal struct RecursionCounter
	{
		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x000234A5 File Offset: 0x000216A5
		public int Counter
		{
			get
			{
				return this.counter;
			}
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x000234AD File Offset: 0x000216AD
		public bool Increment()
		{
			if (this.counter >= 100)
			{
				return false;
			}
			this.counter++;
			return true;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x000234CA File Offset: 0x000216CA
		public void Decrement()
		{
			this.counter--;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x000234DA File Offset: 0x000216DA
		public override string ToString()
		{
			return this.counter.ToString();
		}

		// Token: 0x0400045C RID: 1116
		public const int MAX_RECURSION_COUNT = 100;

		// Token: 0x0400045D RID: 1117
		private int counter;
	}
}
