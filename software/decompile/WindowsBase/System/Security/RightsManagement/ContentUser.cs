using System;
using System.Collections.Generic;
using System.Text;
using MS.Internal;
using MS.Internal.Security.RightsManagement;

namespace System.Security.RightsManagement
{
	// Token: 0x02000107 RID: 263
	public class ContentUser
	{
		// Token: 0x060008BD RID: 2237 RVA: 0x00042FC8 File Offset: 0x000415C8
		public ContentUser(string name, AuthenticationType authenticationType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Trim().Length == 0)
			{
				throw new ArgumentOutOfRangeException("name");
			}
			if (authenticationType != AuthenticationType.Windows && authenticationType != AuthenticationType.Passport && authenticationType != AuthenticationType.WindowsPassport && authenticationType != AuthenticationType.Internal)
			{
				throw new ArgumentOutOfRangeException("authenticationType");
			}
			if (authenticationType == AuthenticationType.Internal && !ContentUser.CompareToAnyone(name) && !ContentUser.CompareToOwner(name))
			{
				throw new ArgumentOutOfRangeException("name");
			}
			this._name = name;
			this._authenticationType = authenticationType;
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x00043048 File Offset: 0x00041648
		public AuthenticationType AuthenticationType
		{
			get
			{
				return this._authenticationType;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x00043050 File Offset: 0x00041650
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00043058 File Offset: 0x00041658
		public bool IsAuthenticated()
		{
			if (this._authenticationType != AuthenticationType.Windows && this._authenticationType != AuthenticationType.Passport)
			{
				return false;
			}
			bool result;
			using (ClientSession clientSession = new ClientSession(this))
			{
				result = (clientSession.IsMachineActivated() && clientSession.IsUserActivated());
			}
			return result;
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x000430B0 File Offset: 0x000416B0
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (base.GetType() != obj.GetType())
			{
				return false;
			}
			ContentUser contentUser = (ContentUser)obj;
			return string.CompareOrdinal(this._name.ToUpperInvariant(), contentUser._name.ToUpperInvariant()) == 0 && this._authenticationType.Equals(contentUser._authenticationType);
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x00043119 File Offset: 0x00041719
		public static ContentUser AnyoneUser
		{
			get
			{
				if (ContentUser._anyoneUser == null)
				{
					ContentUser._anyoneUser = new ContentUser("Anyone", AuthenticationType.Internal);
				}
				return ContentUser._anyoneUser;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00043137 File Offset: 0x00041737
		public static ContentUser OwnerUser
		{
			get
			{
				if (ContentUser._ownerUser == null)
				{
					ContentUser._ownerUser = new ContentUser("Owner", AuthenticationType.Internal);
				}
				return ContentUser._ownerUser;
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00043158 File Offset: 0x00041758
		public override int GetHashCode()
		{
			if (!this.hashCalcIsDone)
			{
				StringBuilder stringBuilder = new StringBuilder(this._name.ToUpperInvariant());
				stringBuilder.Append(this._authenticationType.ToString());
				this.hashValue = stringBuilder.ToString().GetHashCode();
				this.hashCalcIsDone = true;
			}
			return this.hashValue;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x000431B4 File Offset: 0x000417B4
		internal string AuthenticationProviderType
		{
			get
			{
				if (this._authenticationType == AuthenticationType.Windows)
				{
					return "WindowsAuthProvider";
				}
				if (this._authenticationType == AuthenticationType.Passport)
				{
					return "PassportAuthProvider";
				}
				Invariant.Assert(false, "AuthenticationProviderType can only be queried for Windows or Passport authentication");
				return null;
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x000431E0 File Offset: 0x000417E0
		internal bool GenericEquals(ContentUser userObj)
		{
			return userObj != null && string.CompareOrdinal(this._name.ToUpperInvariant(), userObj._name.ToUpperInvariant()) == 0 && this._authenticationType.Equals(userObj._authenticationType);
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0004322D File Offset: 0x0004182D
		internal static bool CompareToAnyone(string name)
		{
			return string.CompareOrdinal("Anyone".ToUpperInvariant(), name.ToUpperInvariant()) == 0;
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00043247 File Offset: 0x00041847
		internal static bool CompareToOwner(string name)
		{
			return string.CompareOrdinal("Owner".ToUpperInvariant(), name.ToUpperInvariant()) == 0;
		}

		// Token: 0x04001022 RID: 4130
		internal static readonly ContentUser.ContentUserComparer _contentUserComparer = new ContentUser.ContentUserComparer();

		// Token: 0x04001023 RID: 4131
		private const string WindowsAuthProvider = "WindowsAuthProvider";

		// Token: 0x04001024 RID: 4132
		private const string PassportAuthProvider = "PassportAuthProvider";

		// Token: 0x04001025 RID: 4133
		private const string OwnerUserName = "Owner";

		// Token: 0x04001026 RID: 4134
		private static ContentUser _ownerUser;

		// Token: 0x04001027 RID: 4135
		private const string AnyoneUserName = "Anyone";

		// Token: 0x04001028 RID: 4136
		private static ContentUser _anyoneUser;

		// Token: 0x04001029 RID: 4137
		private string _name;

		// Token: 0x0400102A RID: 4138
		private AuthenticationType _authenticationType;

		// Token: 0x0400102B RID: 4139
		private int hashValue;

		// Token: 0x0400102C RID: 4140
		private bool hashCalcIsDone;

		// Token: 0x020002FE RID: 766
		internal sealed class ContentUserComparer : IEqualityComparer<ContentUser>
		{
			// Token: 0x0600165D RID: 5725 RVA: 0x00061246 File Offset: 0x0005F846
			bool IEqualityComparer<ContentUser>.Equals(ContentUser user1, ContentUser user2)
			{
				Invariant.Assert(user1 != null, "user1 should not be null");
				return user1.GenericEquals(user2);
			}

			// Token: 0x0600165E RID: 5726 RVA: 0x0006125D File Offset: 0x0005F85D
			int IEqualityComparer<ContentUser>.GetHashCode(ContentUser user)
			{
				Invariant.Assert(user != null, "user should not be null");
				return user.GetHashCode();
			}
		}
	}
}
