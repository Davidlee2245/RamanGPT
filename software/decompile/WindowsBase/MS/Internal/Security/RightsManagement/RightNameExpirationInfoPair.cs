using System;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000081 RID: 129
	internal class RightNameExpirationInfoPair
	{
		// Token: 0x06000517 RID: 1303 RVA: 0x00035B0D File Offset: 0x0003410D
		internal RightNameExpirationInfoPair(string rightName, DateTime validFrom, DateTime validUntil)
		{
			this._rightName = rightName;
			this._validFrom = validFrom;
			this._validUntil = validUntil;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00035B2A File Offset: 0x0003412A
		internal string RightName
		{
			get
			{
				return this._rightName;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00035B32 File Offset: 0x00034132
		internal DateTime ValidFrom
		{
			get
			{
				return this._validFrom;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00035B3A File Offset: 0x0003413A
		internal DateTime ValidUntil
		{
			get
			{
				return this._validUntil;
			}
		}

		// Token: 0x0400097B RID: 2427
		private string _rightName;

		// Token: 0x0400097C RID: 2428
		private DateTime _validFrom;

		// Token: 0x0400097D RID: 2429
		private DateTime _validUntil;
	}
}
