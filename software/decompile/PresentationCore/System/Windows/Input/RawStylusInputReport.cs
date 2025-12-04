using System;
using System.ComponentModel;
using System.Windows.Input.StylusPlugIns;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x02000502 RID: 1282
	internal class RawStylusInputReport : InputReport
	{
		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06003434 RID: 13364 RVA: 0x00138943 File Offset: 0x00136F43
		// (set) Token: 0x06003435 RID: 13365 RVA: 0x00138950 File Offset: 0x00136F50
		internal RawStylusInput RawStylusInput
		{
			get
			{
				return this._rawStylusInput.Value;
			}
			set
			{
				this._rawStylusInput.Value = value;
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06003436 RID: 13366 RVA: 0x0013895E File Offset: 0x00136F5E
		// (set) Token: 0x06003437 RID: 13367 RVA: 0x00138966 File Offset: 0x00136F66
		internal bool Synchronized
		{
			get
			{
				return this._isSynchronize;
			}
			set
			{
				this._isSynchronize = value;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06003438 RID: 13368 RVA: 0x0013896F File Offset: 0x00136F6F
		internal RawStylusActions Actions
		{
			get
			{
				return this._actions;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06003439 RID: 13369 RVA: 0x00138977 File Offset: 0x00136F77
		internal int TabletDeviceId
		{
			get
			{
				return this._tabletDeviceId;
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x0600343A RID: 13370 RVA: 0x0013897F File Offset: 0x00136F7F
		// (set) Token: 0x0600343B RID: 13371 RVA: 0x00138987 File Offset: 0x00136F87
		internal PenContext PenContext { get; private set; }

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x0600343C RID: 13372 RVA: 0x00138990 File Offset: 0x00136F90
		internal StylusPointDescription StylusPointDescription
		{
			get
			{
				return this._stylusPointDescGenerator();
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x0600343D RID: 13373 RVA: 0x0013899D File Offset: 0x00136F9D
		internal int StylusDeviceId
		{
			get
			{
				return this._stylusDeviceId;
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x0600343E RID: 13374 RVA: 0x001389A5 File Offset: 0x00136FA5
		// (set) Token: 0x0600343F RID: 13375 RVA: 0x001389AD File Offset: 0x00136FAD
		internal StylusDevice StylusDevice
		{
			get
			{
				return this._stylusDevice;
			}
			set
			{
				this._stylusDevice = value;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06003440 RID: 13376 RVA: 0x001389B6 File Offset: 0x00136FB6
		// (set) Token: 0x06003441 RID: 13377 RVA: 0x001389BE File Offset: 0x00136FBE
		internal bool IsQueued
		{
			get
			{
				return this._isQueued;
			}
			set
			{
				this._isQueued = value;
			}
		}

		// Token: 0x06003442 RID: 13378 RVA: 0x001389C8 File Offset: 0x00136FC8
		internal RawStylusInputReport(InputMode mode, int timestamp, PresentationSource inputSource, PenContext penContext, RawStylusActions actions, int tabletDeviceId, int stylusDeviceId, int[] data) : this(mode, timestamp, inputSource, actions, () => penContext.StylusPointDescription, tabletDeviceId, stylusDeviceId, data)
		{
			if (!RawStylusActionsHelper.IsValid(actions))
			{
				throw new InvalidEnumArgumentException(SR.Get("Enum_Invalid", new object[]
				{
					"actions"
				}));
			}
			if (data == null && actions != RawStylusActions.InRange)
			{
				throw new ArgumentNullException("data");
			}
			this._actions = actions;
			this._data = data;
			this._isSynchronize = false;
			this._tabletDeviceId = tabletDeviceId;
			this._stylusDeviceId = stylusDeviceId;
			this.PenContext = penContext;
		}

		// Token: 0x06003443 RID: 13379 RVA: 0x00138A70 File Offset: 0x00137070
		internal RawStylusInputReport(InputMode mode, int timestamp, PresentationSource inputSource, RawStylusActions actions, Func<StylusPointDescription> stylusPointDescGenerator, int tabletDeviceId, int stylusDeviceId, int[] data) : base(inputSource, InputType.Stylus, mode, timestamp)
		{
			if (!RawStylusActionsHelper.IsValid(actions))
			{
				throw new InvalidEnumArgumentException(SR.Get("Enum_Invalid", new object[]
				{
					"actions"
				}));
			}
			if (data == null && actions != RawStylusActions.InRange)
			{
				throw new ArgumentNullException("data");
			}
			this._actions = actions;
			this._stylusPointDescGenerator = stylusPointDescGenerator;
			this._data = data;
			this._isSynchronize = false;
			this._tabletDeviceId = tabletDeviceId;
			this._stylusDeviceId = stylusDeviceId;
		}

		// Token: 0x06003444 RID: 13380 RVA: 0x00138AF2 File Offset: 0x001370F2
		internal int[] GetRawPacketData()
		{
			if (this._data == null)
			{
				return null;
			}
			return (int[])this._data.Clone();
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x00138B10 File Offset: 0x00137110
		internal Point GetLastTabletPoint()
		{
			int inputArrayLengthPerPoint = this.StylusPointDescription.GetInputArrayLengthPerPoint();
			int num = this._data.Length - inputArrayLengthPerPoint;
			return new Point((double)this._data[num], (double)this._data[num + 1]);
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06003446 RID: 13382 RVA: 0x00138B4D File Offset: 0x0013714D
		internal int[] Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x0400220D RID: 8717
		private RawStylusActions _actions;

		// Token: 0x0400220E RID: 8718
		private int _tabletDeviceId;

		// Token: 0x0400220F RID: 8719
		private int _stylusDeviceId;

		// Token: 0x04002210 RID: 8720
		private bool _isQueued;

		// Token: 0x04002211 RID: 8721
		private int[] _data;

		// Token: 0x04002212 RID: 8722
		private StylusDevice _stylusDevice;

		// Token: 0x04002213 RID: 8723
		private SecurityCriticalDataForSet<RawStylusInput> _rawStylusInput;

		// Token: 0x04002214 RID: 8724
		private bool _isSynchronize;

		// Token: 0x04002215 RID: 8725
		private Func<StylusPointDescription> _stylusPointDescGenerator;
	}
}
