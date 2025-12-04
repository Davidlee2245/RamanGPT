using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x0200008A RID: 138
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public sealed class ContentWrapperAttribute : Attribute
	{
		// Token: 0x060006CF RID: 1743 RVA: 0x00032289 File Offset: 0x00031089
		public ContentWrapperAttribute(Type contentWrapper)
		{
			this.ContentWrapper = contentWrapper;
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x00032298 File Offset: 0x00031098
		public Type ContentWrapper { get; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x000322A0 File Offset: 0x000310A0
		public override object TypeId
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x000322A4 File Offset: 0x000310A4
		public override bool Equals(object obj)
		{
			ContentWrapperAttribute contentWrapperAttribute = obj as ContentWrapperAttribute;
			return contentWrapperAttribute != null && this.ContentWrapper == contentWrapperAttribute.ContentWrapper;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000322CE File Offset: 0x000310CE
		public override int GetHashCode()
		{
			return this.ContentWrapper.GetHashCode();
		}
	}
}
