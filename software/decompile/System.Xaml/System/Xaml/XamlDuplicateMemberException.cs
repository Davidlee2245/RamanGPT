using System;
using System.Runtime.Serialization;

namespace System.Xaml
{
	// Token: 0x0200003E RID: 62
	[Serializable]
	public class XamlDuplicateMemberException : XamlException
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600020E RID: 526 RVA: 0x000208DD File Offset: 0x0001F6DD
		// (set) Token: 0x0600020F RID: 527 RVA: 0x000208E5 File Offset: 0x0001F6E5
		public XamlMember DuplicateMember { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000210 RID: 528 RVA: 0x000208EE File Offset: 0x0001F6EE
		// (set) Token: 0x06000211 RID: 529 RVA: 0x000208F6 File Offset: 0x0001F6F6
		public XamlType ParentType { get; set; }

		// Token: 0x06000212 RID: 530 RVA: 0x000208B8 File Offset: 0x0001F6B8
		public XamlDuplicateMemberException()
		{
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00020900 File Offset: 0x0001F700
		public XamlDuplicateMemberException(XamlMember member, XamlType type) : base(SR.Get("DuplicateMemberSet", new object[]
		{
			(member != null) ? member.Name : null,
			(type != null) ? type.Name : null
		}))
		{
			this.DuplicateMember = member;
			this.ParentType = type;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x000208C0 File Offset: 0x0001F6C0
		public XamlDuplicateMemberException(string message) : base(message)
		{
		}

		// Token: 0x06000215 RID: 533 RVA: 0x000208C9 File Offset: 0x0001F6C9
		public XamlDuplicateMemberException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0002095C File Offset: 0x0001F75C
		protected XamlDuplicateMemberException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.DuplicateMember = (XamlMember)info.GetValue("DuplicateMember", typeof(XamlMember));
			this.ParentType = (XamlType)info.GetValue("ParentType", typeof(XamlType));
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000209BF File Offset: 0x0001F7BF
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("DuplicateMember", this.DuplicateMember);
			info.AddValue("ParentType", this.ParentType);
			base.GetObjectData(info, context);
		}
	}
}
