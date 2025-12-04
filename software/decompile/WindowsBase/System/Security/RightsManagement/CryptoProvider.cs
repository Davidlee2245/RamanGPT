using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using MS.Internal;
using MS.Internal.Security.RightsManagement;
using MS.Internal.WindowsBase;

namespace System.Security.RightsManagement
{
	// Token: 0x02000103 RID: 259
	public class CryptoProvider : IDisposable
	{
		// Token: 0x06000887 RID: 2183 RVA: 0x00042504 File Offset: 0x00040B04
		~CryptoProvider()
		{
			this.Dispose(false);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00042534 File Offset: 0x00040B34
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00042544 File Offset: 0x00040B44
		public byte[] Encrypt(byte[] clearText)
		{
			this.CheckDisposed();
			if (clearText == null)
			{
				throw new ArgumentNullException("clearText");
			}
			if (!this.CanEncrypt)
			{
				throw new RightsManagementException(RightsManagementFailureCode.EncryptionNotPermitted);
			}
			uint num = 0U;
			num = (uint)clearText.Length;
			byte[] array = new byte[num];
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMEncrypt(this.EncryptorHandle, 0U, (uint)clearText.Length, clearText, ref num, array));
			return array;
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x000425A0 File Offset: 0x00040BA0
		public byte[] Decrypt(byte[] cryptoText)
		{
			this.CheckDisposed();
			if (cryptoText == null)
			{
				throw new ArgumentNullException("cryptoText");
			}
			if (!this.CanDecrypt)
			{
				throw new RightsManagementException(RightsManagementFailureCode.RightNotGranted);
			}
			uint num = 0U;
			num = (uint)cryptoText.Length;
			byte[] array = new byte[num];
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMDecrypt(this.DecryptorHandle, 0U, (uint)cryptoText.Length, cryptoText, ref num, array));
			return array;
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000425FC File Offset: 0x00040BFC
		protected virtual void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					if (this._decryptorHandle != null && !this._decryptorHandle.IsInvalid)
					{
						this._decryptorHandle.Close();
					}
					if (this._encryptorHandle != null && !this._encryptorHandle.IsInvalid)
					{
						this._encryptorHandle.Close();
					}
					if (this._boundLicenseOwnerViewRightsHandle != null && !this._boundLicenseOwnerViewRightsHandle.IsInvalid)
					{
						this._boundLicenseOwnerViewRightsHandle.Close();
					}
					if (this._boundLicenseHandleList != null)
					{
						foreach (SafeRightsManagementHandle safeRightsManagementHandle in this._boundLicenseHandleList)
						{
							if (safeRightsManagementHandle != null && !safeRightsManagementHandle.IsInvalid)
							{
								safeRightsManagementHandle.Close();
							}
						}
					}
				}
			}
			finally
			{
				this._disposed = true;
				this._boundLicenseHandleList = null;
				this._boundLicenseOwnerViewRightsHandle = null;
				this._decryptorHandle = null;
				this._encryptorHandle = null;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x000426FC File Offset: 0x00040CFC
		public int BlockSize
		{
			get
			{
				this.CheckDisposed();
				if (this._blockSize == 0)
				{
					this._blockSize = this.QueryBlockSize();
				}
				return this._blockSize;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x0004271E File Offset: 0x00040D1E
		public bool CanMergeBlocks
		{
			get
			{
				this.CheckDisposed();
				return this.BlockSize > 1;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x00042730 File Offset: 0x00040D30
		public ReadOnlyCollection<ContentGrant> BoundGrants
		{
			get
			{
				this.CheckDisposed();
				if (this._boundGrantReadOnlyCollection == null)
				{
					List<ContentGrant> list = new List<ContentGrant>(this._boundRightsInfoList.Count);
					foreach (RightNameExpirationInfoPair rightNameExpirationInfoPair in this._boundRightsInfoList)
					{
						ContentRight? rightFromString = ClientSession.GetRightFromString(rightNameExpirationInfoPair.RightName);
						if (rightFromString != null)
						{
							list.Add(new ContentGrant(this._owner, rightFromString.Value, rightNameExpirationInfoPair.ValidFrom, rightNameExpirationInfoPair.ValidUntil));
						}
					}
					this._boundGrantReadOnlyCollection = new ReadOnlyCollection<ContentGrant>(list);
				}
				return this._boundGrantReadOnlyCollection;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x000427EC File Offset: 0x00040DEC
		public bool CanEncrypt
		{
			get
			{
				this.CheckDisposed();
				return !this.EncryptorHandle.IsInvalid;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x00042802 File Offset: 0x00040E02
		public bool CanDecrypt
		{
			get
			{
				this.CheckDisposed();
				return !this.DecryptorHandle.IsInvalid;
			}
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00042818 File Offset: 0x00040E18
		internal CryptoProvider(List<SafeRightsManagementHandle> boundLicenseHandleList, List<RightNameExpirationInfoPair> rightsInfoList, ContentUser owner)
		{
			Invariant.Assert(boundLicenseHandleList != null);
			Invariant.Assert(boundLicenseHandleList.Count > 0);
			Invariant.Assert(rightsInfoList != null);
			Invariant.Assert(rightsInfoList.Count > 0);
			Invariant.Assert(rightsInfoList.Count == boundLicenseHandleList.Count);
			Invariant.Assert(owner != null);
			this._boundLicenseHandleList = boundLicenseHandleList;
			this._boundRightsInfoList = rightsInfoList;
			this._owner = owner;
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x000428AB File Offset: 0x00040EAB
		internal UnsignedPublishLicense DecryptPublishLicense(string serializedPublishLicense)
		{
			Invariant.Assert(serializedPublishLicense != null);
			if (this.BoundLicenseOwnerViewRightsHandle == null || this.BoundLicenseOwnerViewRightsHandle.IsInvalid)
			{
				throw new RightsManagementException(RightsManagementFailureCode.RightNotGranted);
			}
			return new UnsignedPublishLicense(this.BoundLicenseOwnerViewRightsHandle, serializedPublishLicense);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x000428E2 File Offset: 0x00040EE2
		private void CheckDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException(null, SR.Get("CryptoProviderDisposed"));
			}
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00042900 File Offset: 0x00040F00
		private int QueryBlockSize()
		{
			uint num = 0U;
			uint num2;
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetInfo(this.DecryptorHandle, "block-size", out num2, ref num, null));
			Invariant.Assert(num == 4U);
			byte[] array = new byte[num];
			Errors.ThrowOnErrorCode(SafeNativeMethods.DRMGetInfo(this.DecryptorHandle, "block-size", out num2, ref num, array));
			return BitConverter.ToInt32(array, 0);
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x0004295C File Offset: 0x00040F5C
		private SafeRightsManagementHandle DecryptorHandle
		{
			get
			{
				if (!this._decryptorHandleCalculated)
				{
					for (int i = 0; i < this._boundLicenseHandleList.Count; i++)
					{
						SafeRightsManagementHandle decryptorHandle = null;
						if (SafeNativeMethods.DRMCreateEnablingBitsDecryptor(this._boundLicenseHandleList[i], this._boundRightsInfoList[i].RightName, 0U, null, out decryptorHandle) == 0)
						{
							this._decryptorHandle = decryptorHandle;
							this._decryptorHandleCalculated = true;
							return this._decryptorHandle;
						}
					}
					this._decryptorHandleCalculated = true;
				}
				return this._decryptorHandle;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x000429D4 File Offset: 0x00040FD4
		private SafeRightsManagementHandle EncryptorHandle
		{
			get
			{
				if (!this._encryptorHandleCalculated)
				{
					for (int i = 0; i < this._boundLicenseHandleList.Count; i++)
					{
						SafeRightsManagementHandle encryptorHandle = null;
						if (SafeNativeMethods.DRMCreateEnablingBitsEncryptor(this._boundLicenseHandleList[i], this._boundRightsInfoList[i].RightName, 0U, null, out encryptorHandle) == 0)
						{
							this._encryptorHandle = encryptorHandle;
							this._encryptorHandleCalculated = true;
							return this._encryptorHandle;
						}
					}
					this._encryptorHandleCalculated = true;
				}
				return this._encryptorHandle;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x00042A4C File Offset: 0x0004104C
		private SafeRightsManagementHandle BoundLicenseOwnerViewRightsHandle
		{
			get
			{
				if (!this._boundLicenseOwnerViewRightsHandleCalculated)
				{
					for (int i = 0; i < this._boundLicenseHandleList.Count; i++)
					{
						ContentRight? rightFromString = ClientSession.GetRightFromString(this._boundRightsInfoList[i].RightName);
						if (rightFromString != null && (rightFromString.Value == ContentRight.Owner || rightFromString.Value == ContentRight.ViewRightsData))
						{
							this._boundLicenseOwnerViewRightsHandle = this._boundLicenseHandleList[i];
							this._boundLicenseOwnerViewRightsHandleCalculated = true;
							return this._boundLicenseOwnerViewRightsHandle;
						}
					}
					this._boundLicenseOwnerViewRightsHandleCalculated = true;
				}
				return this._boundLicenseOwnerViewRightsHandle;
			}
		}

		// Token: 0x04001004 RID: 4100
		private int _blockSize;

		// Token: 0x04001005 RID: 4101
		private SafeRightsManagementHandle _decryptorHandle = SafeRightsManagementHandle.InvalidHandle;

		// Token: 0x04001006 RID: 4102
		private bool _decryptorHandleCalculated;

		// Token: 0x04001007 RID: 4103
		private SafeRightsManagementHandle _encryptorHandle = SafeRightsManagementHandle.InvalidHandle;

		// Token: 0x04001008 RID: 4104
		private bool _encryptorHandleCalculated;

		// Token: 0x04001009 RID: 4105
		private SafeRightsManagementHandle _boundLicenseOwnerViewRightsHandle = SafeRightsManagementHandle.InvalidHandle;

		// Token: 0x0400100A RID: 4106
		private bool _boundLicenseOwnerViewRightsHandleCalculated;

		// Token: 0x0400100B RID: 4107
		private List<SafeRightsManagementHandle> _boundLicenseHandleList;

		// Token: 0x0400100C RID: 4108
		private List<RightNameExpirationInfoPair> _boundRightsInfoList;

		// Token: 0x0400100D RID: 4109
		private ReadOnlyCollection<ContentGrant> _boundGrantReadOnlyCollection;

		// Token: 0x0400100E RID: 4110
		private ContentUser _owner;

		// Token: 0x0400100F RID: 4111
		private bool _disposed;
	}
}
