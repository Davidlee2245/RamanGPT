using System;
using System.ComponentModel;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004C7 RID: 1223
	[FriendAccessAllowed]
	internal class RawMouseInputReport : InputReport
	{
		// Token: 0x0600322D RID: 12845 RVA: 0x00132C74 File Offset: 0x00131274
		public RawMouseInputReport(InputMode mode, int timestamp, PresentationSource inputSource, RawMouseActions actions, int x, int y, int wheel, IntPtr extraInformation) : base(inputSource, InputType.Mouse, mode, timestamp)
		{
			if (!RawMouseInputReport.IsValidRawMouseActions(actions))
			{
				throw new InvalidEnumArgumentException("actions", (int)actions, typeof(RawMouseActions));
			}
			this._actions = actions;
			this._x = x;
			this._y = y;
			this._wheel = wheel;
			this._extraInformation = new SecurityCriticalData<IntPtr>(extraInformation);
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x0600322E RID: 12846 RVA: 0x00132CD8 File Offset: 0x001312D8
		public RawMouseActions Actions
		{
			get
			{
				return this._actions;
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x0600322F RID: 12847 RVA: 0x00132CE0 File Offset: 0x001312E0
		public int X
		{
			get
			{
				return this._x;
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06003230 RID: 12848 RVA: 0x00132CE8 File Offset: 0x001312E8
		public int Y
		{
			get
			{
				return this._y;
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06003231 RID: 12849 RVA: 0x00132CF0 File Offset: 0x001312F0
		public int Wheel
		{
			get
			{
				return this._wheel;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06003232 RID: 12850 RVA: 0x00132CF8 File Offset: 0x001312F8
		public IntPtr ExtraInformation
		{
			get
			{
				return this._extraInformation.Value;
			}
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x00132D08 File Offset: 0x00131308
		internal static bool IsValidRawMouseActions(RawMouseActions actions)
		{
			return actions == RawMouseActions.None || (((RawMouseActions.AttributesChanged | RawMouseActions.Activate | RawMouseActions.Deactivate | RawMouseActions.RelativeMove | RawMouseActions.AbsoluteMove | RawMouseActions.VirtualDesktopMove | RawMouseActions.Button1Press | RawMouseActions.Button1Release | RawMouseActions.Button2Press | RawMouseActions.Button2Release | RawMouseActions.Button3Press | RawMouseActions.Button3Release | RawMouseActions.Button4Press | RawMouseActions.Button4Release | RawMouseActions.Button5Press | RawMouseActions.Button5Release | RawMouseActions.VerticalWheelRotate | RawMouseActions.HorizontalWheelRotate | RawMouseActions.QueryCursor | RawMouseActions.CancelCapture) & actions) == actions && ((RawMouseActions.Deactivate & actions) != actions || RawMouseActions.Deactivate == actions) && ((RawMouseActions.Button1Press | RawMouseActions.Button1Release) & actions) != (RawMouseActions.Button1Press | RawMouseActions.Button1Release) && ((RawMouseActions.Button2Press | RawMouseActions.Button2Release) & actions) != (RawMouseActions.Button2Press | RawMouseActions.Button2Release) && ((RawMouseActions.Button3Press | RawMouseActions.Button3Release) & actions) != (RawMouseActions.Button3Press | RawMouseActions.Button3Release) && ((RawMouseActions.Button4Press | RawMouseActions.Button4Release) & actions) != (RawMouseActions.Button4Press | RawMouseActions.Button4Release) && ((RawMouseActions.Button5Press | RawMouseActions.Button5Release) & actions) != (RawMouseActions.Button5Press | RawMouseActions.Button5Release));
		}

		// Token: 0x040020AA RID: 8362
		private RawMouseActions _actions;

		// Token: 0x040020AB RID: 8363
		private int _x;

		// Token: 0x040020AC RID: 8364
		private int _y;

		// Token: 0x040020AD RID: 8365
		private int _wheel;

		// Token: 0x040020AE RID: 8366
		internal bool _isSynchronize;

		// Token: 0x040020AF RID: 8367
		private SecurityCriticalData<IntPtr> _extraInformation;
	}
}
