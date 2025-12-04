using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200079E RID: 1950
	public class ByteKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004AEF RID: 19183 RVA: 0x001804C6 File Offset: 0x0017EAC6
		public ByteKeyFrameCollection()
		{
			this._keyFrames = new List<ByteKeyFrame>(2);
		}

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x06004AF0 RID: 19184 RVA: 0x001804DA File Offset: 0x0017EADA
		public static ByteKeyFrameCollection Empty
		{
			get
			{
				if (ByteKeyFrameCollection.s_emptyCollection == null)
				{
					ByteKeyFrameCollection byteKeyFrameCollection = new ByteKeyFrameCollection();
					byteKeyFrameCollection._keyFrames = new List<ByteKeyFrame>(0);
					byteKeyFrameCollection.Freeze();
					ByteKeyFrameCollection.s_emptyCollection = byteKeyFrameCollection;
				}
				return ByteKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004AF1 RID: 19185 RVA: 0x00180504 File Offset: 0x0017EB04
		public new ByteKeyFrameCollection Clone()
		{
			return (ByteKeyFrameCollection)base.Clone();
		}

		// Token: 0x06004AF2 RID: 19186 RVA: 0x00180511 File Offset: 0x0017EB11
		protected override Freezable CreateInstanceCore()
		{
			return new ByteKeyFrameCollection();
		}

		// Token: 0x06004AF3 RID: 19187 RVA: 0x00180518 File Offset: 0x0017EB18
		protected override void CloneCore(Freezable sourceFreezable)
		{
			ByteKeyFrameCollection byteKeyFrameCollection = (ByteKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = byteKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ByteKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ByteKeyFrame byteKeyFrame = (ByteKeyFrame)byteKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(byteKeyFrame);
				base.OnFreezablePropertyChanged(null, byteKeyFrame);
			}
		}

		// Token: 0x06004AF4 RID: 19188 RVA: 0x00180584 File Offset: 0x0017EB84
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			ByteKeyFrameCollection byteKeyFrameCollection = (ByteKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = byteKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ByteKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ByteKeyFrame byteKeyFrame = (ByteKeyFrame)byteKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(byteKeyFrame);
				base.OnFreezablePropertyChanged(null, byteKeyFrame);
			}
		}

		// Token: 0x06004AF5 RID: 19189 RVA: 0x001805F0 File Offset: 0x0017EBF0
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			ByteKeyFrameCollection byteKeyFrameCollection = (ByteKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = byteKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ByteKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ByteKeyFrame byteKeyFrame = (ByteKeyFrame)byteKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(byteKeyFrame);
				base.OnFreezablePropertyChanged(null, byteKeyFrame);
			}
		}

		// Token: 0x06004AF6 RID: 19190 RVA: 0x0018065C File Offset: 0x0017EC5C
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			ByteKeyFrameCollection byteKeyFrameCollection = (ByteKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = byteKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ByteKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ByteKeyFrame byteKeyFrame = (ByteKeyFrame)byteKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(byteKeyFrame);
				base.OnFreezablePropertyChanged(null, byteKeyFrame);
			}
		}

		// Token: 0x06004AF7 RID: 19191 RVA: 0x001806C8 File Offset: 0x0017ECC8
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

		// Token: 0x06004AF8 RID: 19192 RVA: 0x0018070D File Offset: 0x0017ED0D
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06004AF9 RID: 19193 RVA: 0x00180725 File Offset: 0x0017ED25
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06004AFA RID: 19194 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06004AFB RID: 19195 RVA: 0x00180738 File Offset: 0x0017ED38
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06004AFC RID: 19196 RVA: 0x0018074B File Offset: 0x0017ED4B
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06004AFD RID: 19197 RVA: 0x00180760 File Offset: 0x0017ED60
		public void CopyTo(ByteKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06004AFE RID: 19198 RVA: 0x00180775 File Offset: 0x0017ED75
		int IList.Add(object keyFrame)
		{
			return this.Add((ByteKeyFrame)keyFrame);
		}

		// Token: 0x06004AFF RID: 19199 RVA: 0x00180783 File Offset: 0x0017ED83
		public int Add(ByteKeyFrame keyFrame)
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

		// Token: 0x06004B00 RID: 19200 RVA: 0x001807C0 File Offset: 0x0017EDC0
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

		// Token: 0x06004B01 RID: 19201 RVA: 0x0018081B File Offset: 0x0017EE1B
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((ByteKeyFrame)keyFrame);
		}

		// Token: 0x06004B02 RID: 19202 RVA: 0x00180829 File Offset: 0x0017EE29
		public bool Contains(ByteKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06004B03 RID: 19203 RVA: 0x0018083D File Offset: 0x0017EE3D
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((ByteKeyFrame)keyFrame);
		}

		// Token: 0x06004B04 RID: 19204 RVA: 0x0018084B File Offset: 0x0017EE4B
		public int IndexOf(ByteKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06004B05 RID: 19205 RVA: 0x0018085F File Offset: 0x0017EE5F
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (ByteKeyFrame)keyFrame);
		}

		// Token: 0x06004B06 RID: 19206 RVA: 0x0018086E File Offset: 0x0017EE6E
		public void Insert(int index, ByteKeyFrame keyFrame)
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

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06004B07 RID: 19207 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06004B08 RID: 19208 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004B09 RID: 19209 RVA: 0x0018089F File Offset: 0x0017EE9F
		void IList.Remove(object keyFrame)
		{
			this.Remove((ByteKeyFrame)keyFrame);
		}

		// Token: 0x06004B0A RID: 19210 RVA: 0x001808AD File Offset: 0x0017EEAD
		public void Remove(ByteKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06004B0B RID: 19211 RVA: 0x001808DE File Offset: 0x0017EEDE
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17001002 RID: 4098
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (ByteKeyFrame)value;
			}
		}

		// Token: 0x17001003 RID: 4099
		public ByteKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "ByteKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002DE1 RID: 11745
		private List<ByteKeyFrame> _keyFrames;

		// Token: 0x04002DE2 RID: 11746
		private static ByteKeyFrameCollection s_emptyCollection;
	}
}
