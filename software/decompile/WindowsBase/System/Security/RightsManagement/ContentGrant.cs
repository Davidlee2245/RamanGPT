using System;

namespace System.Security.RightsManagement
{
	// Token: 0x02000101 RID: 257
	public class ContentGrant
	{
		// Token: 0x06000873 RID: 2163 RVA: 0x00042002 File Offset: 0x00040602
		public ContentGrant(ContentUser user, ContentRight right) : this(user, right, DateTime.MinValue, DateTime.MaxValue)
		{
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00042018 File Offset: 0x00040618
		public ContentGrant(ContentUser user, ContentRight right, DateTime validFrom, DateTime validUntil)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (right != ContentRight.View && right != ContentRight.Edit && right != ContentRight.Print && right != ContentRight.Extract && right != ContentRight.ObjectModel && right != ContentRight.Owner && right != ContentRight.ViewRightsData && right != ContentRight.Forward && right != ContentRight.Reply && right != ContentRight.ReplyAll && right != ContentRight.Sign && right != ContentRight.DocumentEdit && right != ContentRight.Export)
			{
				throw new ArgumentOutOfRangeException("right");
			}
			if (validFrom > validUntil)
			{
				throw new ArgumentOutOfRangeException("validFrom");
			}
			this._user = user;
			this._right = right;
			this._validFrom = validFrom;
			this._validUntil = validUntil;
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x000420AD File Offset: 0x000406AD
		public ContentUser User
		{
			get
			{
				return this._user;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x000420B5 File Offset: 0x000406B5
		public ContentRight Right
		{
			get
			{
				return this._right;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x000420BD File Offset: 0x000406BD
		public DateTime ValidFrom
		{
			get
			{
				return this._validFrom;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x000420C5 File Offset: 0x000406C5
		public DateTime ValidUntil
		{
			get
			{
				return this._validUntil;
			}
		}

		// Token: 0x04000FFD RID: 4093
		private ContentUser _user;

		// Token: 0x04000FFE RID: 4094
		private ContentRight _right;

		// Token: 0x04000FFF RID: 4095
		private DateTime _validFrom;

		// Token: 0x04001000 RID: 4096
		private DateTime _validUntil;
	}
}
