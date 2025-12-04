using System;

namespace MS.Internal.WindowsBase
{
	// Token: 0x020000FA RID: 250
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = false, Inherited = true)]
	internal sealed class FriendAccessAllowedAttribute : Attribute
	{
	}
}
