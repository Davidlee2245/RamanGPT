using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using MS.Internal;
using MS.Internal.Security.RightsManagement;
using MS.Internal.WindowsBase;

namespace System.Security.RightsManagement
{
	// Token: 0x02000102 RID: 258
	public class SecureEnvironment : IDisposable
	{
		// Token: 0x06000879 RID: 2169 RVA: 0x000420CD File Offset: 0x000406CD
		public static SecureEnvironment Create(string applicationManifest, ContentUser user)
		{
			return SecureEnvironment.CriticalCreate(applicationManifest, user);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x000420D6 File Offset: 0x000406D6
		public static SecureEnvironment Create(string applicationManifest, AuthenticationType authentication, UserActivationMode userActivationMode)
		{
			return SecureEnvironment.CriticalCreate(applicationManifest, authentication, userActivationMode);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x000420E0 File Offset: 0x000406E0
		public static bool IsUserActivated(ContentUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (user.AuthenticationType != AuthenticationType.Windows && user.AuthenticationType != AuthenticationType.Passport)
			{
				throw new ArgumentOutOfRangeException("user", SR.Get("OnlyPassportOrWindowsAuthenticatedUsersAreAllowed"));
			}
			bool result;
			using (ClientSession clientSession = new ClientSession(user))
			{
				result = (clientSession.IsMachineActivated() && clientSession.IsUserActivated());
			}
			return result;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00042158 File Offset: 0x00040758
		public static void RemoveActivatedUser(ContentUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (user.AuthenticationType != AuthenticationType.Windows && user.AuthenticationType != AuthenticationType.Passport)
			{
				throw new ArgumentOutOfRangeException("user", SR.Get("OnlyPassportOrWindowsAuthenticatedUsersAreAllowed"));
			}
			using (ClientSession clientSession = new ClientSession(user))
			{
				foreach (string licenseId in clientSession.EnumerateUsersCertificateIds(user, EnumerateLicenseFlags.ClientLicensor))
				{
					clientSession.DeleteLicense(licenseId);
				}
				foreach (string licenseId2 in clientSession.EnumerateUsersCertificateIds(user, EnumerateLicenseFlags.GroupIdentity))
				{
					clientSession.DeleteLicense(licenseId2);
				}
			}
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00042248 File Offset: 0x00040848
		public static ReadOnlyCollection<ContentUser> GetActivatedUsers()
		{
			ReadOnlyCollection<ContentUser> result;
			using (ClientSession clientSession = ClientSession.DefaultUserClientSession(AuthenticationType.Windows))
			{
				List<ContentUser> list = new List<ContentUser>();
				if (clientSession.IsMachineActivated())
				{
					int num = 0;
					for (;;)
					{
						string text = clientSession.EnumerateLicense(EnumerateLicenseFlags.GroupIdentity, num);
						if (text == null)
						{
							break;
						}
						ContentUser contentUser = ClientSession.ExtractUserFromCertificateChain(text);
						using (ClientSession clientSession2 = new ClientSession(contentUser))
						{
							if (clientSession2.IsUserActivated())
							{
								list.Add(contentUser);
							}
						}
						num++;
					}
				}
				result = new ReadOnlyCollection<ContentUser>(list);
			}
			return result;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x000422E0 File Offset: 0x000408E0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x000422EF File Offset: 0x000408EF
		public ContentUser User
		{
			get
			{
				this.CheckDisposed();
				return this._user;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x000422FD File Offset: 0x000408FD
		public string ApplicationManifest
		{
			get
			{
				this.CheckDisposed();
				return this._applicationManifest;
			}
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0004230C File Offset: 0x0004090C
		protected virtual void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this._clientSession != null)
				{
					this._clientSession.Dispose();
				}
			}
			finally
			{
				this._clientSession = null;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x0004234C File Offset: 0x0004094C
		internal ClientSession ClientSession
		{
			get
			{
				Invariant.Assert(this._clientSession != null);
				return this._clientSession;
			}
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00042364 File Offset: 0x00040964
		private static SecureEnvironment CriticalCreate(string applicationManifest, ContentUser user)
		{
			if (applicationManifest == null)
			{
				throw new ArgumentNullException("applicationManifest");
			}
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (user.AuthenticationType != AuthenticationType.Windows && user.AuthenticationType != AuthenticationType.Passport)
			{
				throw new ArgumentOutOfRangeException("user");
			}
			if (!SecureEnvironment.IsUserActivated(user))
			{
				throw new RightsManagementException(RightsManagementFailureCode.NeedsGroupIdentityActivation);
			}
			ClientSession clientSession = new ClientSession(user);
			SecureEnvironment result;
			try
			{
				clientSession.BuildSecureEnvironment(applicationManifest);
				result = new SecureEnvironment(applicationManifest, user, clientSession);
			}
			catch
			{
				clientSession.Dispose();
				throw;
			}
			return result;
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x000423F0 File Offset: 0x000409F0
		private static SecureEnvironment CriticalCreate(string applicationManifest, AuthenticationType authentication, UserActivationMode userActivationMode)
		{
			if (applicationManifest == null)
			{
				throw new ArgumentNullException("applicationManifest");
			}
			if (authentication != AuthenticationType.Windows && authentication != AuthenticationType.Passport)
			{
				throw new ArgumentOutOfRangeException("authentication");
			}
			if (userActivationMode != UserActivationMode.Permanent && userActivationMode != UserActivationMode.Temporary)
			{
				throw new ArgumentOutOfRangeException("userActivationMode");
			}
			ContentUser user;
			using (ClientSession clientSession = ClientSession.DefaultUserClientSession(authentication))
			{
				if (!clientSession.IsMachineActivated())
				{
					clientSession.ActivateMachine(authentication);
				}
				user = clientSession.ActivateUser(authentication, userActivationMode);
			}
			ClientSession clientSession2 = new ClientSession(user, userActivationMode);
			SecureEnvironment result;
			try
			{
				try
				{
					clientSession2.AcquireClientLicensorCertificate();
				}
				catch (RightsManagementException)
				{
				}
				clientSession2.BuildSecureEnvironment(applicationManifest);
				result = new SecureEnvironment(applicationManifest, user, clientSession2);
			}
			catch
			{
				clientSession2.Dispose();
				throw;
			}
			return result;
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x000424B4 File Offset: 0x00040AB4
		private SecureEnvironment(string applicationManifest, ContentUser user, ClientSession clientSession)
		{
			Invariant.Assert(applicationManifest != null);
			Invariant.Assert(user != null);
			Invariant.Assert(clientSession != null);
			this._user = user;
			this._applicationManifest = applicationManifest;
			this._clientSession = clientSession;
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x000424EC File Offset: 0x00040AEC
		private void CheckDisposed()
		{
			if (this._clientSession == null)
			{
				throw new ObjectDisposedException("SecureEnvironment");
			}
		}

		// Token: 0x04001001 RID: 4097
		private ContentUser _user;

		// Token: 0x04001002 RID: 4098
		private string _applicationManifest;

		// Token: 0x04001003 RID: 4099
		private ClientSession _clientSession;
	}
}
