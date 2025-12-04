using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x020005B9 RID: 1465
	internal class MemberMapping : AccessorMapping
	{
		// Token: 0x06003C68 RID: 15464 RVA: 0x001980C2 File Offset: 0x00196CC2
		internal MemberMapping()
		{
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x001980D4 File Offset: 0x00196CD4
		private MemberMapping(MemberMapping mapping) : base(mapping)
		{
			this._name = mapping._name;
			this._checkShouldPersist = mapping._checkShouldPersist;
			this._checkSpecified = mapping._checkSpecified;
			this._isReturnValue = mapping._isReturnValue;
			this._readOnly = mapping._readOnly;
			this._sequenceId = mapping._sequenceId;
			this._memberInfo = mapping._memberInfo;
			this._checkSpecifiedMemberInfo = mapping._checkSpecifiedMemberInfo;
			this._checkShouldPersistMethodInfo = mapping._checkShouldPersistMethodInfo;
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06003C6A RID: 15466 RVA: 0x0019815B File Offset: 0x00196D5B
		// (set) Token: 0x06003C6B RID: 15467 RVA: 0x00198163 File Offset: 0x00196D63
		internal bool CheckShouldPersist
		{
			get
			{
				return this._checkShouldPersist;
			}
			set
			{
				this._checkShouldPersist = value;
			}
		}

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06003C6C RID: 15468 RVA: 0x0019816C File Offset: 0x00196D6C
		// (set) Token: 0x06003C6D RID: 15469 RVA: 0x00198174 File Offset: 0x00196D74
		internal SpecifiedAccessor CheckSpecified
		{
			get
			{
				return this._checkSpecified;
			}
			set
			{
				this._checkSpecified = value;
			}
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06003C6E RID: 15470 RVA: 0x0019817D File Offset: 0x00196D7D
		// (set) Token: 0x06003C6F RID: 15471 RVA: 0x00198193 File Offset: 0x00196D93
		internal string Name
		{
			get
			{
				if (this._name != null)
				{
					return this._name;
				}
				return string.Empty;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06003C70 RID: 15472 RVA: 0x0019819C File Offset: 0x00196D9C
		// (set) Token: 0x06003C71 RID: 15473 RVA: 0x001981A4 File Offset: 0x00196DA4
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

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06003C72 RID: 15474 RVA: 0x001981AD File Offset: 0x00196DAD
		// (set) Token: 0x06003C73 RID: 15475 RVA: 0x001981B5 File Offset: 0x00196DB5
		internal MemberInfo CheckSpecifiedMemberInfo
		{
			get
			{
				return this._checkSpecifiedMemberInfo;
			}
			set
			{
				this._checkSpecifiedMemberInfo = value;
			}
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06003C74 RID: 15476 RVA: 0x001981BE File Offset: 0x00196DBE
		// (set) Token: 0x06003C75 RID: 15477 RVA: 0x001981C6 File Offset: 0x00196DC6
		internal MethodInfo CheckShouldPersistMethodInfo
		{
			get
			{
				return this._checkShouldPersistMethodInfo;
			}
			set
			{
				this._checkShouldPersistMethodInfo = value;
			}
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06003C76 RID: 15478 RVA: 0x001981CF File Offset: 0x00196DCF
		// (set) Token: 0x06003C77 RID: 15479 RVA: 0x001981D7 File Offset: 0x00196DD7
		internal bool IsReturnValue
		{
			get
			{
				return this._isReturnValue;
			}
			set
			{
				this._isReturnValue = value;
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06003C78 RID: 15480 RVA: 0x001981E0 File Offset: 0x00196DE0
		// (set) Token: 0x06003C79 RID: 15481 RVA: 0x001981E8 File Offset: 0x00196DE8
		internal bool ReadOnly
		{
			get
			{
				return this._readOnly;
			}
			set
			{
				this._readOnly = value;
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06003C7A RID: 15482 RVA: 0x001981F1 File Offset: 0x00196DF1
		internal bool IsSequence
		{
			get
			{
				return this._sequenceId >= 0;
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06003C7B RID: 15483 RVA: 0x001981FF File Offset: 0x00196DFF
		// (set) Token: 0x06003C7C RID: 15484 RVA: 0x00198207 File Offset: 0x00196E07
		internal int SequenceId
		{
			get
			{
				return this._sequenceId;
			}
			set
			{
				this._sequenceId = value;
			}
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x00198210 File Offset: 0x00196E10
		internal MemberMapping Clone()
		{
			return new MemberMapping(this);
		}

		// Token: 0x04002135 RID: 8501
		private string _name;

		// Token: 0x04002136 RID: 8502
		private bool _checkShouldPersist;

		// Token: 0x04002137 RID: 8503
		private SpecifiedAccessor _checkSpecified;

		// Token: 0x04002138 RID: 8504
		private bool _isReturnValue;

		// Token: 0x04002139 RID: 8505
		private bool _readOnly;

		// Token: 0x0400213A RID: 8506
		private int _sequenceId = -1;

		// Token: 0x0400213B RID: 8507
		private MemberInfo _memberInfo;

		// Token: 0x0400213C RID: 8508
		private MemberInfo _checkSpecifiedMemberInfo;

		// Token: 0x0400213D RID: 8509
		private MethodInfo _checkShouldPersistMethodInfo;
	}
}
