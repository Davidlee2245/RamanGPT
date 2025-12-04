using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Markup;
using System.Xaml;
using System.Xaml.MS.Impl;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000E0 RID: 224
	[DebuggerDisplay("{ToString()}")]
	internal class ObjectWriterFrame : XamlCommonFrame
	{
		// Token: 0x06000A57 RID: 2647 RVA: 0x0003C41C File Offset: 0x0003B21C
		public ObjectWriterFrame()
		{
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0003C424 File Offset: 0x0003B224
		public ObjectWriterFrame(ObjectWriterFrame source) : base(source)
		{
			if (source._preconstructionPropertyValues != null)
			{
				this._preconstructionPropertyValues = new Dictionary<XamlMember, object>(source.PreconstructionPropertyValues);
			}
			if (source._assignedProperties != null)
			{
				this._assignedProperties = new HashSet<XamlMember>(source.AssignedProperties);
			}
			this._key = source._key;
			this._flags = source._flags;
			this.Instance = source.Instance;
			this.Collection = source.Collection;
			this.NameScopeDictionary = source.NameScopeDictionary;
			this.PositionalCtorArgs = source.PositionalCtorArgs;
			this.InstanceRegisteredName = source.InstanceRegisteredName;
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0003C4C0 File Offset: 0x0003B2C0
		public override void Reset()
		{
			base.Reset();
			this._preconstructionPropertyValues = null;
			this._assignedProperties = null;
			this.Instance = null;
			this.Collection = null;
			this.NameScopeDictionary = null;
			this.PositionalCtorArgs = null;
			this.InstanceRegisteredName = null;
			this._flags = ObjectWriterFrame.ObjectWriterFrameFlags.None;
			this._key = null;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0003C512 File Offset: 0x0003B312
		public override XamlFrame Clone()
		{
			return new ObjectWriterFrame(this);
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0003C51C File Offset: 0x0003B31C
		public override string ToString()
		{
			string text = (base.XamlType == null) ? string.Empty : base.XamlType.Name;
			string text2 = (base.Member == null) ? "-" : base.Member.Name;
			string text3 = (this.Instance == null) ? "-" : ((this.Instance is string) ? this.Instance.ToString() : "*");
			string text4 = (this.Collection == null) ? "-" : "*";
			return KS.Fmt("{0}.{1} inst={2} coll={3}", new object[]
			{
				text,
				text2,
				text3,
				text4
			});
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0003C5CF File Offset: 0x0003B3CF
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0003C5D7 File Offset: 0x0003B3D7
		public object Instance { get; set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0003C5E0 File Offset: 0x0003B3E0
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x0003C5E8 File Offset: 0x0003B3E8
		public object Collection { get; set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x0003C5F1 File Offset: 0x0003B3F1
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x0003C5FA File Offset: 0x0003B3FA
		public bool WasAssignedAtCreation
		{
			get
			{
				return this.GetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.WasAssignedAtCreation);
			}
			set
			{
				this.SetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.WasAssignedAtCreation, value);
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0003C604 File Offset: 0x0003B404
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x0003C60D File Offset: 0x0003B40D
		public bool IsObjectFromMember
		{
			get
			{
				return this.GetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.IsObjectFromMember);
			}
			set
			{
				this.SetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.IsObjectFromMember, value);
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0003C617 File Offset: 0x0003B417
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x0003C620 File Offset: 0x0003B420
		public bool IsPropertyValueSet
		{
			get
			{
				return this.GetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.IsPropertyValueSet);
			}
			set
			{
				this.SetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.IsPropertyValueSet, value);
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x0003C62A File Offset: 0x0003B42A
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x0003C633 File Offset: 0x0003B433
		public bool IsKeySet
		{
			get
			{
				return this.GetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.IsKeySet);
			}
			private set
			{
				this.SetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.IsKeySet, value);
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x0003C63D File Offset: 0x0003B43D
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x0003C647 File Offset: 0x0003B447
		public bool IsTypeConvertedObject
		{
			get
			{
				return this.GetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.IsTypeConvertedObject);
			}
			set
			{
				this.SetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.IsTypeConvertedObject, value);
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x0003C652 File Offset: 0x0003B452
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x0003C65C File Offset: 0x0003B45C
		public bool KeyIsUnconverted
		{
			get
			{
				return this.GetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.KeyIsUnconverted);
			}
			set
			{
				this.SetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.KeyIsUnconverted, value);
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x0003C667 File Offset: 0x0003B467
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x0003C671 File Offset: 0x0003B471
		public bool ShouldConvertChildKeys
		{
			get
			{
				return this.GetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.ShouldConvertChildKeys);
			}
			set
			{
				this.SetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.ShouldConvertChildKeys, value);
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x0003C67C File Offset: 0x0003B47C
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x0003C689 File Offset: 0x0003B489
		public bool ShouldNotConvertChildKeys
		{
			get
			{
				return this.GetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.ShouldNotConvertChildKeys);
			}
			set
			{
				this.SetFlag(ObjectWriterFrame.ObjectWriterFrameFlags.ShouldNotConvertChildKeys, value);
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x0003C697 File Offset: 0x0003B497
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x0003C69F File Offset: 0x0003B49F
		public INameScopeDictionary NameScopeDictionary { get; set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x0003C6A8 File Offset: 0x0003B4A8
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x0003C6B0 File Offset: 0x0003B4B0
		public object[] PositionalCtorArgs { get; set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x0003C6BC File Offset: 0x0003B4BC
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x0003C6E5 File Offset: 0x0003B4E5
		public object Key
		{
			get
			{
				FixupTargetKeyHolder fixupTargetKeyHolder = this._key as FixupTargetKeyHolder;
				if (fixupTargetKeyHolder != null)
				{
					return fixupTargetKeyHolder.Key;
				}
				return this._key;
			}
			set
			{
				this._key = value;
				this.IsKeySet = true;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x0003C6F5 File Offset: 0x0003B4F5
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x0003C6FD File Offset: 0x0003B4FD
		public string InstanceRegisteredName { get; set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x0003C706 File Offset: 0x0003B506
		public Dictionary<XamlMember, object> PreconstructionPropertyValues
		{
			get
			{
				if (this._preconstructionPropertyValues == null)
				{
					this._preconstructionPropertyValues = new Dictionary<XamlMember, object>();
				}
				return this._preconstructionPropertyValues;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x0003C721 File Offset: 0x0003B521
		public bool HasPreconstructionPropertyValuesDictionary
		{
			get
			{
				return this._preconstructionPropertyValues != null;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x0003C72C File Offset: 0x0003B52C
		public HashSet<XamlMember> AssignedProperties
		{
			get
			{
				if (this._assignedProperties == null)
				{
					this._assignedProperties = new HashSet<XamlMember>();
				}
				return this._assignedProperties;
			}
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0003C747 File Offset: 0x0003B547
		private bool GetFlag(ObjectWriterFrame.ObjectWriterFrameFlags flag)
		{
			return (this._flags & flag) > ObjectWriterFrame.ObjectWriterFrameFlags.None;
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0003C754 File Offset: 0x0003B554
		private void SetFlag(ObjectWriterFrame.ObjectWriterFrameFlags flag, bool value)
		{
			if (value)
			{
				this._flags |= flag;
				return;
			}
			this._flags &= ~flag;
		}

		// Token: 0x040004D1 RID: 1233
		private ObjectWriterFrame.ObjectWriterFrameFlags _flags;

		// Token: 0x040004D2 RID: 1234
		private Dictionary<XamlMember, object> _preconstructionPropertyValues;

		// Token: 0x040004D3 RID: 1235
		private HashSet<XamlMember> _assignedProperties;

		// Token: 0x040004D4 RID: 1236
		private object _key;

		// Token: 0x02000163 RID: 355
		[Flags]
		private enum ObjectWriterFrameFlags : byte
		{
			// Token: 0x0400069C RID: 1692
			None = 0,
			// Token: 0x0400069D RID: 1693
			WasAssignedAtCreation = 1,
			// Token: 0x0400069E RID: 1694
			IsObjectFromMember = 2,
			// Token: 0x0400069F RID: 1695
			IsPropertyValueSet = 4,
			// Token: 0x040006A0 RID: 1696
			IsKeySet = 8,
			// Token: 0x040006A1 RID: 1697
			IsTypeConvertedObject = 16,
			// Token: 0x040006A2 RID: 1698
			KeyIsUnconverted = 32,
			// Token: 0x040006A3 RID: 1699
			ShouldConvertChildKeys = 64,
			// Token: 0x040006A4 RID: 1700
			ShouldNotConvertChildKeys = 128
		}
	}
}
