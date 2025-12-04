using System;

namespace MS.Internal.PresentationCore
{
	// Token: 0x02000005 RID: 5
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = true)]
	internal sealed class FriendAccessAllowedAttribute : Attribute
	{
	}
}
