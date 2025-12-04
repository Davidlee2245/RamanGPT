using System;

namespace System.Windows.Input
{
	// Token: 0x02000505 RID: 1285
	internal static class RawStylusActionsHelper
	{
		// Token: 0x0600344F RID: 13391 RVA: 0x00138CA2 File Offset: 0x001372A2
		internal static bool IsValid(RawStylusActions action)
		{
			return action >= RawStylusActions.None && action <= RawStylusActionsHelper.MaxActions;
		}

		// Token: 0x04002227 RID: 8743
		private static readonly RawStylusActions MaxActions = RawStylusActions.Activate | RawStylusActions.Deactivate | RawStylusActions.Down | RawStylusActions.Up | RawStylusActions.Move | RawStylusActions.InAirMove | RawStylusActions.InRange | RawStylusActions.OutOfRange | RawStylusActions.SystemGesture;
	}
}
