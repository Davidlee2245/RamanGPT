using System;

namespace System.Xml.Schema
{
	// Token: 0x020002C2 RID: 706
	internal class UpaException : Exception
	{
		// Token: 0x06001DD0 RID: 7632 RVA: 0x00108F49 File Offset: 0x00107B49
		public UpaException(object particle1, object particle2)
		{
			this._particle1 = particle1;
			this._particle2 = particle2;
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06001DD1 RID: 7633 RVA: 0x00108F5F File Offset: 0x00107B5F
		public object Particle1
		{
			get
			{
				return this._particle1;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x00108F67 File Offset: 0x00107B67
		public object Particle2
		{
			get
			{
				return this._particle2;
			}
		}

		// Token: 0x04000FEB RID: 4075
		private readonly object _particle1;

		// Token: 0x04000FEC RID: 4076
		private readonly object _particle2;
	}
}
