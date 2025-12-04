using System;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x02000082 RID: 130
	internal class RevocationPoint
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00035B42 File Offset: 0x00034142
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x00035B4A File Offset: 0x0003414A
		internal string Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00035B53 File Offset: 0x00034153
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x00035B5B File Offset: 0x0003415B
		internal string IdType
		{
			get
			{
				return this._idType;
			}
			set
			{
				this._idType = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x00035B64 File Offset: 0x00034164
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x00035B6C File Offset: 0x0003416C
		internal Uri Url
		{
			get
			{
				return this._url;
			}
			set
			{
				this._url = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x00035B75 File Offset: 0x00034175
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x00035B7D File Offset: 0x0003417D
		internal SystemTime Frequency
		{
			get
			{
				return this._frequency;
			}
			set
			{
				this._frequency = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00035B86 File Offset: 0x00034186
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x00035B8E File Offset: 0x0003418E
		internal string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x00035B97 File Offset: 0x00034197
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x00035B9F File Offset: 0x0003419F
		internal string PublicKey
		{
			get
			{
				return this._publicKey;
			}
			set
			{
				this._publicKey = value;
			}
		}

		// Token: 0x0400097E RID: 2430
		private string _id;

		// Token: 0x0400097F RID: 2431
		private string _idType;

		// Token: 0x04000980 RID: 2432
		private Uri _url;

		// Token: 0x04000981 RID: 2433
		private SystemTime _frequency;

		// Token: 0x04000982 RID: 2434
		private string _name;

		// Token: 0x04000983 RID: 2435
		private string _publicKey;
	}
}
