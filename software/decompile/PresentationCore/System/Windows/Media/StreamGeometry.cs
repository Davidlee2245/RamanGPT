using System;
using System.ComponentModel;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.KnownBoxes;

namespace System.Windows.Media
{
	// Token: 0x02000125 RID: 293
	[TypeConverter(typeof(GeometryConverter))]
	public sealed class StreamGeometry : Geometry
	{
		// Token: 0x06000F09 RID: 3849 RVA: 0x000AC83B File Offset: 0x000AAE3B
		public StreamGeometryContext Open()
		{
			base.WritePreamble();
			return new StreamGeometryCallbackContext(this);
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x000AC849 File Offset: 0x000AAE49
		public void Clear()
		{
			base.WritePreamble();
			this._data = null;
			this.SetDirty();
			base.RegisterForAsyncUpdateResource();
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x000AC864 File Offset: 0x000AAE64
		public unsafe override bool IsEmpty()
		{
			base.ReadPreamble();
			if (this._data == null || this._data.Length == 0)
			{
				return true;
			}
			Invariant.Assert(this._data != null && this._data.Length >= sizeof(MIL_PATHGEOMETRY));
			byte[] data;
			byte* ptr;
			if ((data = this._data) == null || data.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &data[0];
			}
			MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
			return ptr2->FigureCount <= 0U;
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x000AC8D8 File Offset: 0x000AAED8
		private unsafe bool AreBoundsValid(ref MilRectD bounds)
		{
			if (this.IsEmpty())
			{
				return false;
			}
			byte[] data;
			byte* ptr;
			if ((data = this._data) == null || data.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &data[0];
			}
			MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
			bool flag = (ptr2->Flags & MilPathGeometryFlags.BoundsValid) > (MilPathGeometryFlags)0;
			if (flag)
			{
				bounds = ptr2->Bounds;
			}
			return flag;
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x000AC928 File Offset: 0x000AAF28
		private unsafe void CacheBounds(ref MilRectD bounds)
		{
			byte[] array;
			byte* ptr;
			if ((array = this._data) == null || array.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &array[0];
			}
			MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
			ptr2->Flags |= MilPathGeometryFlags.BoundsValid;
			ptr2->Bounds = bounds;
			array = null;
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x000AC970 File Offset: 0x000AAF70
		internal unsafe void SetDirty()
		{
			if (!this.IsEmpty())
			{
				byte[] array;
				byte* ptr;
				if ((array = this._data) == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
				ptr2->Flags &= ~MilPathGeometryFlags.BoundsValid;
				array = null;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x000AC9B4 File Offset: 0x000AAFB4
		public override Rect Bounds
		{
			get
			{
				base.ReadPreamble();
				if (this.IsEmpty())
				{
					return Rect.Empty;
				}
				MilRectD milRectD = default(MilRectD);
				if (!this.AreBoundsValid(ref milRectD))
				{
					milRectD = PathGeometry.GetPathBoundsAsRB(this.GetPathGeometryData(), null, Matrix.Identity, Geometry.StandardFlatteningTolerance, ToleranceType.Absolute, false);
					this.CacheBounds(ref milRectD);
				}
				return milRectD.AsRect;
			}
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x000ACA10 File Offset: 0x000AB010
		public unsafe override bool MayHaveCurves()
		{
			if (this.IsEmpty())
			{
				return false;
			}
			Invariant.Assert(this._data != null && this._data.Length >= sizeof(MIL_PATHGEOMETRY));
			byte[] data;
			byte* ptr;
			if ((data = this._data) == null || data.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &data[0];
			}
			MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
			return (ptr2->Flags & MilPathGeometryFlags.HasCurves) > (MilPathGeometryFlags)0;
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x000ACA74 File Offset: 0x000AB074
		internal unsafe bool HasHollows()
		{
			if (this.IsEmpty())
			{
				return false;
			}
			Invariant.Assert(this._data != null && this._data.Length >= sizeof(MIL_PATHGEOMETRY));
			byte[] data;
			byte* ptr;
			if ((data = this._data) == null || data.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &data[0];
			}
			MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
			return (ptr2->Flags & MilPathGeometryFlags.HasHollows) > (MilPathGeometryFlags)0;
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x000ACAD8 File Offset: 0x000AB0D8
		internal unsafe bool HasGaps()
		{
			if (this.IsEmpty())
			{
				return false;
			}
			Invariant.Assert(this._data != null && this._data.Length >= sizeof(MIL_PATHGEOMETRY));
			byte[] data;
			byte* ptr;
			if ((data = this._data) == null || data.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &data[0];
			}
			MIL_PATHGEOMETRY* ptr2 = (MIL_PATHGEOMETRY*)ptr;
			return (ptr2->Flags & MilPathGeometryFlags.HasGaps) > (MilPathGeometryFlags)0;
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x000ACB3C File Offset: 0x000AB13C
		internal void Close(byte[] _buffer)
		{
			this.SetDirty();
			this._data = _buffer;
			base.RegisterForAsyncUpdateResource();
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x000ACB51 File Offset: 0x000AB151
		protected override void OnChanged()
		{
			this.SetDirty();
			base.OnChanged();
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x000ACB60 File Offset: 0x000AB160
		internal override PathGeometry GetAsPathGeometry()
		{
			PathStreamGeometryContext pathStreamGeometryContext = new PathStreamGeometryContext(this.FillRule, base.Transform);
			PathGeometry.ParsePathGeometryData(this.GetPathGeometryData(), pathStreamGeometryContext);
			return pathStreamGeometryContext.GetPathGeometry();
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000ACB94 File Offset: 0x000AB194
		internal override PathFigureCollection GetTransformedFigureCollection(Transform transform)
		{
			PathGeometry asPathGeometry = this.GetAsPathGeometry();
			if (asPathGeometry != null)
			{
				return asPathGeometry.GetTransformedFigureCollection(transform);
			}
			return null;
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x000ACBB4 File Offset: 0x000AB1B4
		internal override bool CanSerializeToString()
		{
			Transform transform = base.Transform;
			return (transform == null || transform.IsIdentity) && !this.HasHollows() && !this.HasGaps();
		}

		// Token: 0x06000F18 RID: 3864 RVA: 0x000ACBE6 File Offset: 0x000AB1E6
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			return this.GetAsPathGeometry().ConvertToString(format, provider);
		}

		// Token: 0x06000F19 RID: 3865 RVA: 0x000ACBF5 File Offset: 0x000AB1F5
		private void InvalidateResourceFigures(object sender, EventArgs args)
		{
			this.SetDirty();
			base.RegisterForAsyncUpdateResource();
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x000ACC04 File Offset: 0x000AB204
		internal override Geometry.PathGeometryData GetPathGeometryData()
		{
			if (this.IsEmpty())
			{
				return Geometry.GetEmptyPathGeometryData();
			}
			return new Geometry.PathGeometryData
			{
				FillRule = this.FillRule,
				Matrix = CompositionResourceManager.TransformToMilMatrix3x2D(base.Transform),
				SerializedData = this._data
			};
		}

		// Token: 0x06000F1B RID: 3867 RVA: 0x000ACC54 File Offset: 0x000AB254
		internal override void TransformPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			this.SetDirty();
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x000ACC5C File Offset: 0x000AB25C
		private unsafe int GetFigureSize(byte* pbPathData)
		{
			if (pbPathData != null)
			{
				return (int)((MIL_PATHGEOMETRY*)pbPathData)->Size;
			}
			return 0;
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x000ACC78 File Offset: 0x000AB278
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			checked
			{
				if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
				{
					Transform transform = base.Transform;
					DUCE.ResourceHandle hTransform;
					if (transform == null || transform == Transform.Identity)
					{
						hTransform = DUCE.ResourceHandle.Null;
					}
					else
					{
						hTransform = ((DUCE.IResource)transform).GetHandle(channel);
					}
					DUCE.MILCMD_PATHGEOMETRY milcmd_PATHGEOMETRY;
					milcmd_PATHGEOMETRY.Type = MILCMD.MilCmdPathGeometry;
					milcmd_PATHGEOMETRY.Handle = this._duceResource.GetHandle(channel);
					milcmd_PATHGEOMETRY.hTransform = hTransform;
					milcmd_PATHGEOMETRY.FillRule = this.FillRule;
					byte[] array;
					byte* ptr;
					if ((array = ((this._data == null) ? Geometry.GetEmptyPathGeometryData().SerializedData : this._data)) == null || array.Length == 0)
					{
						ptr = null;
					}
					else
					{
						ptr = &array[0];
					}
					milcmd_PATHGEOMETRY.FiguresSize = (uint)this.GetFigureSize(ptr);
					channel.BeginCommand(unchecked((byte*)(&milcmd_PATHGEOMETRY)), sizeof(DUCE.MILCMD_PATHGEOMETRY), (int)milcmd_PATHGEOMETRY.FiguresSize);
					channel.AppendCommandData(ptr, (int)milcmd_PATHGEOMETRY.FiguresSize);
					array = null;
					channel.EndCommand();
				}
				base.UpdateResource(channel, skipOnChannelCheck);
			}
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x000ACD64 File Offset: 0x000AB364
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_PATHGEOMETRY))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x000ACDA8 File Offset: 0x000AB3A8
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
			}
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x000ACDD4 File Offset: 0x000AB3D4
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x000ACDE2 File Offset: 0x000AB3E2
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x000ACDEF File Offset: 0x000AB3EF
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x000ACE00 File Offset: 0x000AB400
		protected override void CloneCore(Freezable source)
		{
			base.CloneCore(source);
			StreamGeometry streamGeometry = (StreamGeometry)source;
			if (streamGeometry._data != null && streamGeometry._data.Length != 0)
			{
				this._data = new byte[streamGeometry._data.Length];
				streamGeometry._data.CopyTo(this._data, 0);
			}
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x000ACE54 File Offset: 0x000AB454
		protected override void CloneCurrentValueCore(Freezable source)
		{
			base.CloneCurrentValueCore(source);
			StreamGeometry streamGeometry = (StreamGeometry)source;
			if (streamGeometry._data != null && streamGeometry._data.Length != 0)
			{
				this._data = new byte[streamGeometry._data.Length];
				streamGeometry._data.CopyTo(this._data, 0);
			}
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x000ACEA8 File Offset: 0x000AB4A8
		protected override void GetAsFrozenCore(Freezable source)
		{
			base.GetAsFrozenCore(source);
			StreamGeometry streamGeometry = (StreamGeometry)source;
			if (streamGeometry._data != null && streamGeometry._data.Length != 0)
			{
				this._data = new byte[streamGeometry._data.Length];
				streamGeometry._data.CopyTo(this._data, 0);
			}
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x000ACEFC File Offset: 0x000AB4FC
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			base.GetCurrentValueAsFrozenCore(source);
			StreamGeometry streamGeometry = (StreamGeometry)source;
			if (streamGeometry._data != null && streamGeometry._data.Length != 0)
			{
				this._data = new byte[streamGeometry._data.Length];
				streamGeometry._data.CopyTo(this._data, 0);
			}
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x000ACF4D File Offset: 0x000AB54D
		public new StreamGeometry Clone()
		{
			return (StreamGeometry)base.Clone();
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x000ACF5A File Offset: 0x000AB55A
		public new StreamGeometry CloneCurrentValue()
		{
			return (StreamGeometry)base.CloneCurrentValue();
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x000ACF67 File Offset: 0x000AB567
		private static void FillRulePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((StreamGeometry)d).PropertyChanged(StreamGeometry.FillRuleProperty);
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x000ACF79 File Offset: 0x000AB579
		// (set) Token: 0x06000F2B RID: 3883 RVA: 0x000ACF8B File Offset: 0x000AB58B
		public FillRule FillRule
		{
			get
			{
				return (FillRule)base.GetValue(StreamGeometry.FillRuleProperty);
			}
			set
			{
				base.SetValueInternal(StreamGeometry.FillRuleProperty, FillRuleBoxes.Box(value));
			}
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x000ACF9E File Offset: 0x000AB59E
		protected override Freezable CreateInstanceCore()
		{
			return new StreamGeometry();
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x000ACFA8 File Offset: 0x000AB5A8
		static StreamGeometry()
		{
			Type typeFromHandle = typeof(StreamGeometry);
			StreamGeometry.FillRuleProperty = Animatable.RegisterProperty("FillRule", typeof(FillRule), typeFromHandle, FillRule.EvenOdd, new PropertyChangedCallback(StreamGeometry.FillRulePropertyChanged), new ValidateValueCallback(ValidateEnums.IsFillRuleValid), false, null);
		}

		// Token: 0x04000B2D RID: 2861
		private byte[] _data;

		// Token: 0x04000B2E RID: 2862
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04000B2F RID: 2863
		public static readonly DependencyProperty FillRuleProperty;

		// Token: 0x04000B30 RID: 2864
		internal const FillRule c_FillRule = FillRule.EvenOdd;
	}
}
