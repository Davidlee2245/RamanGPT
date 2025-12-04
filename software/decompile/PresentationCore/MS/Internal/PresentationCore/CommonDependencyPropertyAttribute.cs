using System;
using System.Diagnostics;

namespace MS.Internal.PresentationCore
{
	// Token: 0x0200038F RID: 911
	[AttributeUsage(AttributeTargets.Field)]
	[Conditional("COMMONDPS")]
	internal sealed class CommonDependencyPropertyAttribute : Attribute
	{
	}
}
