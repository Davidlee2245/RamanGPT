using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using MS.Internal.Security.RightsManagement;

namespace System.Security.RightsManagement
{
	// Token: 0x02000106 RID: 262
	public class UseLicense
	{
		// Token: 0x060008B5 RID: 2229 RVA: 0x00042EBC File Offset: 0x000414BC
		public UseLicense(string useLicense)
		{
			if (useLicense == null)
			{
				throw new ArgumentNullException("useLicense");
			}
			this._serializedUseLicense = useLicense;
			string text;
			string text2;
			ClientSession.GetContentIdFromLicense(this._serializedUseLicense, out text, out text2);
			if (text == null)
			{
				throw new RightsManagementException(RightsManagementFailureCode.InvalidLicense);
			}
			this._contentId = new Guid(text);
			this._owner = ClientSession.ExtractUserFromCertificateChain(this._serializedUseLicense);
			this._applicationSpecificDataDictionary = new ReadOnlyDictionary<string, string>(ClientSession.ExtractApplicationSpecificDataFromLicense(this._serializedUseLicense));
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00042F34 File Offset: 0x00041534
		public ContentUser Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00042F3C File Offset: 0x0004153C
		public Guid ContentId
		{
			get
			{
				return this._contentId;
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00042F44 File Offset: 0x00041544
		public override string ToString()
		{
			return this._serializedUseLicense;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00042F4C File Offset: 0x0004154C
		public CryptoProvider Bind(SecureEnvironment secureEnvironment)
		{
			if (secureEnvironment == null)
			{
				throw new ArgumentNullException("secureEnvironment");
			}
			return secureEnvironment.ClientSession.TryBindUseLicenseToAllIdentites(this._serializedUseLicense);
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x00042F6D File Offset: 0x0004156D
		public IDictionary<string, string> ApplicationData
		{
			get
			{
				return this._applicationSpecificDataDictionary;
			}
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00042F78 File Offset: 0x00041578
		public override bool Equals(object x)
		{
			if (x == null)
			{
				return false;
			}
			if (x.GetType() != base.GetType())
			{
				return false;
			}
			UseLicense useLicense = (UseLicense)x;
			return string.CompareOrdinal(this._serializedUseLicense, useLicense._serializedUseLicense) == 0;
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00042FBA File Offset: 0x000415BA
		public override int GetHashCode()
		{
			return this._serializedUseLicense.GetHashCode();
		}

		// Token: 0x0400101E RID: 4126
		private string _serializedUseLicense;

		// Token: 0x0400101F RID: 4127
		private Guid _contentId;

		// Token: 0x04001020 RID: 4128
		private ContentUser _owner;

		// Token: 0x04001021 RID: 4129
		private IDictionary<string, string> _applicationSpecificDataDictionary;
	}
}
