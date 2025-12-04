using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Security.RightsManagement;
using System.Text;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000EC RID: 236
	internal class UserUseLicenseDictionaryLoader
	{
		// Token: 0x060007A6 RID: 1958 RVA: 0x00040556 File Offset: 0x0003EB56
		internal UserUseLicenseDictionaryLoader(RightsManagementEncryptionTransform rmet)
		{
			this._dict = new Dictionary<ContentUser, UseLicense>(ContentUser._contentUserComparer);
			Invariant.Assert(rmet != null);
			this.Load(rmet);
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00040589 File Offset: 0x0003EB89
		internal Dictionary<ContentUser, UseLicense> LoadedDictionary
		{
			get
			{
				return this._dict;
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00040591 File Offset: 0x0003EB91
		private void Load(RightsManagementEncryptionTransform rmet)
		{
			rmet.EnumUseLicenseStreams(new RightsManagementEncryptionTransform.UseLicenseStreamCallback(this.AddUseLicenseFromStreamToDictionary), null);
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x000405A8 File Offset: 0x0003EBA8
		private void AddUseLicenseFromStreamToDictionary(RightsManagementEncryptionTransform rmet, StreamInfo si, object param, ref bool stop)
		{
			using (Stream stream = si.GetStream(FileMode.Open, FileAccess.Read))
			{
				using (BinaryReader binaryReader = new BinaryReader(stream, this._utf8Encoding))
				{
					ContentUser key;
					UseLicense value = rmet.LoadUseLicenseAndUserFromStream(binaryReader, out key);
					this._dict.Add(key, value);
				}
			}
		}

		// Token: 0x04000D5D RID: 3421
		private Dictionary<ContentUser, UseLicense> _dict;

		// Token: 0x04000D5E RID: 3422
		private UTF8Encoding _utf8Encoding = new UTF8Encoding();
	}
}
