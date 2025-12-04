using System;
using System.Windows;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000B2 RID: 178
	[FriendAccessAllowed]
	internal static class FreezableOperations
	{
		// Token: 0x06000214 RID: 532 RVA: 0x00087F93 File Offset: 0x00086593
		internal static Freezable Clone(Freezable freezable)
		{
			if (freezable == null)
			{
				return null;
			}
			return freezable.Clone();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00087FA0 File Offset: 0x000865A0
		public static Freezable GetAsFrozen(Freezable freezable)
		{
			if (freezable == null)
			{
				return null;
			}
			return freezable.GetAsFrozen();
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00087FAD File Offset: 0x000865AD
		internal static Freezable GetAsFrozenIfPossible(Freezable freezable)
		{
			if (freezable == null)
			{
				return null;
			}
			if (freezable.CanFreeze)
			{
				freezable = freezable.GetAsFrozen();
			}
			return freezable;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00087FC5 File Offset: 0x000865C5
		internal static void PropagateChangedHandlers(Freezable oldValue, Freezable newValue, EventHandler changedHandler)
		{
			if (newValue != null && !newValue.IsFrozen)
			{
				newValue.Changed += changedHandler;
			}
			if (oldValue != null && !oldValue.IsFrozen)
			{
				oldValue.Changed -= changedHandler;
			}
		}
	}
}
