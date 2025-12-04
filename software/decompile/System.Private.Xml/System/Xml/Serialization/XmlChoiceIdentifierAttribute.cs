using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000615 RID: 1557
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = false)]
	public class XmlChoiceIdentifierAttribute : Attribute
	{
		// Token: 0x06003F20 RID: 16160 RVA: 0x0007002C File Offset: 0x0006EC2C
		public XmlChoiceIdentifierAttribute()
		{
		}

		// Token: 0x06003F21 RID: 16161 RVA: 0x001A6715 File Offset: 0x001A5315
		[NullableContext(2)]
		public XmlChoiceIdentifierAttribute(string name)
		{
			this._name = name;
		}

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06003F22 RID: 16162 RVA: 0x001A6724 File Offset: 0x001A5324
		// (set) Token: 0x06003F23 RID: 16163 RVA: 0x001A673A File Offset: 0x001A533A
		public string MemberName
		{
			get
			{
				if (this._name != null)
				{
					return this._name;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06003F24 RID: 16164 RVA: 0x001A6743 File Offset: 0x001A5343
		// (set) Token: 0x06003F25 RID: 16165 RVA: 0x001A674B File Offset: 0x001A534B
		[Nullable(2)]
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

		// Token: 0x06003F26 RID: 16166 RVA: 0x001A6754 File Offset: 0x001A5354
		internal MemberInfo GetMemberInfo()
		{
			return this.MemberInfo;
		}

		// Token: 0x06003F27 RID: 16167 RVA: 0x001A675C File Offset: 0x001A535C
		internal void SetMemberInfo(MemberInfo memberInfo)
		{
			this.MemberInfo = memberInfo;
		}

		// Token: 0x0400226B RID: 8811
		private string _name;

		// Token: 0x0400226C RID: 8812
		private MemberInfo _memberInfo;
	}
}
