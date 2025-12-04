using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal.Media3D;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001D1 RID: 465
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class Geometry3D : Animatable, DUCE.IResource
	{
		// Token: 0x06001705 RID: 5893 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal Geometry3D()
		{
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001706 RID: 5894
		public abstract Rect3D Bounds { get; }

		// Token: 0x06001707 RID: 5895 RVA: 0x000C8498 File Offset: 0x000C6A98
		internal void RayHitTest(RayHitTestParameters rayParams, FaceType facesToHit)
		{
			Rect3D bounds = this.Bounds;
			if (bounds.IsEmpty)
			{
				return;
			}
			Point3D point3D;
			Vector3D vector3D;
			rayParams.GetLocalLine(out point3D, out vector3D);
			if (LineUtil.ComputeLineBoxIntersection(ref point3D, ref vector3D, ref bounds, rayParams.IsRay))
			{
				this.RayHitTestCore(rayParams, facesToHit);
			}
		}

		// Token: 0x06001708 RID: 5896
		internal abstract void RayHitTestCore(RayHitTestParameters rayParams, FaceType hitTestableFaces);

		// Token: 0x06001709 RID: 5897 RVA: 0x000C84DB File Offset: 0x000C6ADB
		public new Geometry3D Clone()
		{
			return (Geometry3D)base.Clone();
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x000C84E8 File Offset: 0x000C6AE8
		public new Geometry3D CloneCurrentValue()
		{
			return (Geometry3D)base.CloneCurrentValue();
		}

		// Token: 0x0600170B RID: 5899
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x0600170C RID: 5900 RVA: 0x000C84F8 File Offset: 0x000C6AF8
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x0600170D RID: 5901
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x0600170E RID: 5902 RVA: 0x000C8534 File Offset: 0x000C6B34
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x0600170F RID: 5903
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x06001710 RID: 5904 RVA: 0x000C8570 File Offset: 0x000C6B70
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x06001711 RID: 5905
		internal abstract int GetChannelCountCore();

		// Token: 0x06001712 RID: 5906 RVA: 0x000C85AC File Offset: 0x000C6BAC
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x06001713 RID: 5907
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x06001714 RID: 5908 RVA: 0x000C85B4 File Offset: 0x000C6BB4
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}
	}
}
