using System;
using System.ComponentModel;

namespace System.Windows.Input
{
	// Token: 0x020004D1 RID: 1233
	internal class RawUIStateInputReport : InputReport
	{
		// Token: 0x060032B7 RID: 12983 RVA: 0x00134190 File Offset: 0x00132790
		public RawUIStateInputReport(PresentationSource inputSource, InputMode mode, int timestamp, RawUIStateActions action, RawUIStateTargets targets) : base(inputSource, InputType.Keyboard, mode, timestamp)
		{
			if (!RawUIStateInputReport.IsValidRawUIStateAction(action))
			{
				throw new InvalidEnumArgumentException("action", (int)action, typeof(RawUIStateActions));
			}
			if (!RawUIStateInputReport.IsValidRawUIStateTargets(targets))
			{
				throw new InvalidEnumArgumentException("targets", (int)targets, typeof(RawUIStateTargets));
			}
			this._action = action;
			this._targets = targets;
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060032B8 RID: 12984 RVA: 0x001341F7 File Offset: 0x001327F7
		public RawUIStateActions Action
		{
			get
			{
				return this._action;
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x060032B9 RID: 12985 RVA: 0x001341FF File Offset: 0x001327FF
		public RawUIStateTargets Targets
		{
			get
			{
				return this._targets;
			}
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x00134207 File Offset: 0x00132807
		internal static bool IsValidRawUIStateAction(RawUIStateActions action)
		{
			return action == RawUIStateActions.Set || action == RawUIStateActions.Clear || action == RawUIStateActions.Initialize;
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x00134217 File Offset: 0x00132817
		internal static bool IsValidRawUIStateTargets(RawUIStateTargets targets)
		{
			return (targets & (RawUIStateTargets.HideFocus | RawUIStateTargets.HideAccelerators | RawUIStateTargets.Active)) == targets;
		}

		// Token: 0x040020E8 RID: 8424
		private RawUIStateActions _action;

		// Token: 0x040020E9 RID: 8425
		private RawUIStateTargets _targets;
	}
}
