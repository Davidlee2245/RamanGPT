using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200081D RID: 2077
	public class QuaternionKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x060050F1 RID: 20721 RVA: 0x00190D82 File Offset: 0x0018F382
		public QuaternionKeyFrameCollection()
		{
			this._keyFrames = new List<QuaternionKeyFrame>(2);
		}

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x060050F2 RID: 20722 RVA: 0x00190D96 File Offset: 0x0018F396
		public static QuaternionKeyFrameCollection Empty
		{
			get
			{
				if (QuaternionKeyFrameCollection.s_emptyCollection == null)
				{
					QuaternionKeyFrameCollection quaternionKeyFrameCollection = new QuaternionKeyFrameCollection();
					quaternionKeyFrameCollection._keyFrames = new List<QuaternionKeyFrame>(0);
					quaternionKeyFrameCollection.Freeze();
					QuaternionKeyFrameCollection.s_emptyCollection = quaternionKeyFrameCollection;
				}
				return QuaternionKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x060050F3 RID: 20723 RVA: 0x00190DC0 File Offset: 0x0018F3C0
		public new QuaternionKeyFrameCollection Clone()
		{
			return (QuaternionKeyFrameCollection)base.Clone();
		}

		// Token: 0x060050F4 RID: 20724 RVA: 0x00190DCD File Offset: 0x0018F3CD
		protected override Freezable CreateInstanceCore()
		{
			return new QuaternionKeyFrameCollection();
		}

		// Token: 0x060050F5 RID: 20725 RVA: 0x00190DD4 File Offset: 0x0018F3D4
		protected override void CloneCore(Freezable sourceFreezable)
		{
			QuaternionKeyFrameCollection quaternionKeyFrameCollection = (QuaternionKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = quaternionKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<QuaternionKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				QuaternionKeyFrame quaternionKeyFrame = (QuaternionKeyFrame)quaternionKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(quaternionKeyFrame);
				base.OnFreezablePropertyChanged(null, quaternionKeyFrame);
			}
		}

		// Token: 0x060050F6 RID: 20726 RVA: 0x00190E40 File Offset: 0x0018F440
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			QuaternionKeyFrameCollection quaternionKeyFrameCollection = (QuaternionKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = quaternionKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<QuaternionKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				QuaternionKeyFrame quaternionKeyFrame = (QuaternionKeyFrame)quaternionKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(quaternionKeyFrame);
				base.OnFreezablePropertyChanged(null, quaternionKeyFrame);
			}
		}

		// Token: 0x060050F7 RID: 20727 RVA: 0x00190EAC File Offset: 0x0018F4AC
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			QuaternionKeyFrameCollection quaternionKeyFrameCollection = (QuaternionKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = quaternionKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<QuaternionKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				QuaternionKeyFrame quaternionKeyFrame = (QuaternionKeyFrame)quaternionKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(quaternionKeyFrame);
				base.OnFreezablePropertyChanged(null, quaternionKeyFrame);
			}
		}

		// Token: 0x060050F8 RID: 20728 RVA: 0x00190F18 File Offset: 0x0018F518
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			QuaternionKeyFrameCollection quaternionKeyFrameCollection = (QuaternionKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = quaternionKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<QuaternionKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				QuaternionKeyFrame quaternionKeyFrame = (QuaternionKeyFrame)quaternionKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(quaternionKeyFrame);
				base.OnFreezablePropertyChanged(null, quaternionKeyFrame);
			}
		}

		// Token: 0x060050F9 RID: 20729 RVA: 0x00190F84 File Offset: 0x0018F584
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking);
			int num = 0;
			while (num < this._keyFrames.Count && flag)
			{
				flag &= Freezable.Freeze(this._keyFrames[num], isChecking);
				num++;
			}
			return flag;
		}

		// Token: 0x060050FA RID: 20730 RVA: 0x00190FC9 File Offset: 0x0018F5C9
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x060050FB RID: 20731 RVA: 0x00190FE1 File Offset: 0x0018F5E1
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x060050FC RID: 20732 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x060050FD RID: 20733 RVA: 0x00190FF4 File Offset: 0x0018F5F4
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x060050FE RID: 20734 RVA: 0x00191007 File Offset: 0x0018F607
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x060050FF RID: 20735 RVA: 0x0019101C File Offset: 0x0018F61C
		public void CopyTo(QuaternionKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06005100 RID: 20736 RVA: 0x00191031 File Offset: 0x0018F631
		int IList.Add(object keyFrame)
		{
			return this.Add((QuaternionKeyFrame)keyFrame);
		}

		// Token: 0x06005101 RID: 20737 RVA: 0x0019103F File Offset: 0x0018F63F
		public int Add(QuaternionKeyFrame keyFrame)
		{
			if (keyFrame == null)
			{
				throw new ArgumentNullException("keyFrame");
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, keyFrame);
			this._keyFrames.Add(keyFrame);
			base.WritePostscript();
			return this._keyFrames.Count - 1;
		}

		// Token: 0x06005102 RID: 20738 RVA: 0x0019107C File Offset: 0x0018F67C
		public void Clear()
		{
			base.WritePreamble();
			if (this._keyFrames.Count > 0)
			{
				for (int i = 0; i < this._keyFrames.Count; i++)
				{
					base.OnFreezablePropertyChanged(this._keyFrames[i], null);
				}
				this._keyFrames.Clear();
				base.WritePostscript();
			}
		}

		// Token: 0x06005103 RID: 20739 RVA: 0x001910D7 File Offset: 0x0018F6D7
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((QuaternionKeyFrame)keyFrame);
		}

		// Token: 0x06005104 RID: 20740 RVA: 0x001910E5 File Offset: 0x0018F6E5
		public bool Contains(QuaternionKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06005105 RID: 20741 RVA: 0x001910F9 File Offset: 0x0018F6F9
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((QuaternionKeyFrame)keyFrame);
		}

		// Token: 0x06005106 RID: 20742 RVA: 0x00191107 File Offset: 0x0018F707
		public int IndexOf(QuaternionKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06005107 RID: 20743 RVA: 0x0019111B File Offset: 0x0018F71B
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (QuaternionKeyFrame)keyFrame);
		}

		// Token: 0x06005108 RID: 20744 RVA: 0x0019112A File Offset: 0x0018F72A
		public void Insert(int index, QuaternionKeyFrame keyFrame)
		{
			if (keyFrame == null)
			{
				throw new ArgumentNullException("keyFrame");
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, keyFrame);
			this._keyFrames.Insert(index, keyFrame);
			base.WritePostscript();
		}

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x06005109 RID: 20745 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x0600510A RID: 20746 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x0600510B RID: 20747 RVA: 0x0019115B File Offset: 0x0018F75B
		void IList.Remove(object keyFrame)
		{
			this.Remove((QuaternionKeyFrame)keyFrame);
		}

		// Token: 0x0600510C RID: 20748 RVA: 0x00191169 File Offset: 0x0018F769
		public void Remove(QuaternionKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x0600510D RID: 20749 RVA: 0x0019119A File Offset: 0x0018F79A
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17001118 RID: 4376
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (QuaternionKeyFrame)value;
			}
		}

		// Token: 0x17001119 RID: 4377
		public QuaternionKeyFrame this[int index]
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "QuaternionKeyFrameCollection[{0}]", index));
				}
				base.WritePreamble();
				if (value != this._keyFrames[index])
				{
					base.OnFreezablePropertyChanged(this._keyFrames[index], value);
					this._keyFrames[index] = value;
					base.WritePostscript();
				}
			}
		}

		// Token: 0x04002EB1 RID: 11953
		private List<QuaternionKeyFrame> _keyFrames;

		// Token: 0x04002EB2 RID: 11954
		private static QuaternionKeyFrameCollection s_emptyCollection;
	}
}
