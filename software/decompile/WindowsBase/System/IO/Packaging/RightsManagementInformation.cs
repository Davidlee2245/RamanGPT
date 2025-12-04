using System;
using System.Collections.Generic;
using System.Security.RightsManagement;
using MS.Internal.IO.Packaging.CompoundFile;

namespace System.IO.Packaging
{
	// Token: 0x0200011A RID: 282
	public class RightsManagementInformation
	{
		// Token: 0x0600099A RID: 2458 RVA: 0x0004711E File Offset: 0x0004571E
		internal RightsManagementInformation(RightsManagementEncryptionTransform rmet)
		{
			this._rmet = rmet;
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x0004712D File Offset: 0x0004572D
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x0004713A File Offset: 0x0004573A
		public CryptoProvider CryptoProvider
		{
			get
			{
				return this._rmet.CryptoProvider;
			}
			set
			{
				this._rmet.CryptoProvider = value;
			}
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00047148 File Offset: 0x00045748
		public PublishLicense LoadPublishLicense()
		{
			return this._rmet.LoadPublishLicense();
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00047155 File Offset: 0x00045755
		public void SavePublishLicense(PublishLicense publishLicense)
		{
			this._rmet.SavePublishLicense(publishLicense);
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00047163 File Offset: 0x00045763
		public UseLicense LoadUseLicense(ContentUser userKey)
		{
			return this._rmet.LoadUseLicense(userKey);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00047171 File Offset: 0x00045771
		public void SaveUseLicense(ContentUser userKey, UseLicense useLicense)
		{
			this._rmet.SaveUseLicense(userKey, useLicense);
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00047180 File Offset: 0x00045780
		public void DeleteUseLicense(ContentUser userKey)
		{
			this._rmet.DeleteUseLicense(userKey);
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0004718E File Offset: 0x0004578E
		public IDictionary<ContentUser, UseLicense> GetEmbeddedUseLicenses()
		{
			return this._rmet.GetEmbeddedUseLicenses();
		}

		// Token: 0x040010FC RID: 4348
		private RightsManagementEncryptionTransform _rmet;
	}
}
