using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x020005AA RID: 1450
	internal class ChoiceIdentifierAccessor : Accessor
	{
		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06003BF3 RID: 15347 RVA: 0x00197464 File Offset: 0x00196064
		// (set) Token: 0x06003BF4 RID: 15348 RVA: 0x0019746C File Offset: 0x0019606C
		internal string MemberName
		{
			get
			{
				return this._memberName;
			}
			set
			{
				this._memberName = value;
			}
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06003BF5 RID: 15349 RVA: 0x00197475 File Offset: 0x00196075
		// (set) Token: 0x06003BF6 RID: 15350 RVA: 0x0019747D File Offset: 0x0019607D
		internal string[] MemberIds
		{
			get
			{
				return this._memberIds;
			}
			set
			{
				this._memberIds = value;
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x00197486 File Offset: 0x00196086
		// (set) Token: 0x06003BF8 RID: 15352 RVA: 0x0019748E File Offset: 0x0019608E
		internal MemberInfo MemberInfo
		{
			get
			{
				return this._memberInfo;
			}
			set
			{
				this._memberInfo = value;
			}
		}

		// Token: 0x0400210A RID: 8458
		private string _memberName;

		// Token: 0x0400210B RID: 8459
		private string[] _memberIds;

		// Token: 0x0400210C RID: 8460
		private MemberInfo _memberInfo;
	}
}
