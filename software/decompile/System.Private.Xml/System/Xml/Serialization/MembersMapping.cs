using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005BA RID: 1466
	internal class MembersMapping : TypeMapping
	{
		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06003C7E RID: 15486 RVA: 0x00198218 File Offset: 0x00196E18
		// (set) Token: 0x06003C7F RID: 15487 RVA: 0x00198220 File Offset: 0x00196E20
		internal MemberMapping[] Members
		{
			get
			{
				return this._members;
			}
			set
			{
				this._members = value;
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06003C80 RID: 15488 RVA: 0x00198229 File Offset: 0x00196E29
		// (set) Token: 0x06003C81 RID: 15489 RVA: 0x00198231 File Offset: 0x00196E31
		internal MemberMapping XmlnsMember
		{
			get
			{
				return this._xmlnsMember;
			}
			set
			{
				this._xmlnsMember = value;
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06003C82 RID: 15490 RVA: 0x0019823A File Offset: 0x00196E3A
		// (set) Token: 0x06003C83 RID: 15491 RVA: 0x00198242 File Offset: 0x00196E42
		internal bool HasWrapperElement
		{
			get
			{
				return this._hasWrapperElement;
			}
			set
			{
				this._hasWrapperElement = value;
			}
		}

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06003C84 RID: 15492 RVA: 0x0019824B File Offset: 0x00196E4B
		// (set) Token: 0x06003C85 RID: 15493 RVA: 0x00198253 File Offset: 0x00196E53
		internal bool ValidateRpcWrapperElement
		{
			get
			{
				return this._validateRpcWrapperElement;
			}
			set
			{
				this._validateRpcWrapperElement = value;
			}
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06003C86 RID: 15494 RVA: 0x0019825C File Offset: 0x00196E5C
		// (set) Token: 0x06003C87 RID: 15495 RVA: 0x00198264 File Offset: 0x00196E64
		internal bool WriteAccessors
		{
			get
			{
				return this._writeAccessors;
			}
			set
			{
				this._writeAccessors = value;
			}
		}

		// Token: 0x0400213E RID: 8510
		private MemberMapping[] _members;

		// Token: 0x0400213F RID: 8511
		private bool _hasWrapperElement = true;

		// Token: 0x04002140 RID: 8512
		private bool _validateRpcWrapperElement;

		// Token: 0x04002141 RID: 8513
		private bool _writeAccessors = true;

		// Token: 0x04002142 RID: 8514
		private MemberMapping _xmlnsMember;
	}
}
