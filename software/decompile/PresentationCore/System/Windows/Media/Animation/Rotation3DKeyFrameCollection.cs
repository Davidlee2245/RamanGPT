using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000829 RID: 2089
	public class Rotation3DKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x060051AD RID: 20909 RVA: 0x00193672 File Offset: 0x00191C72
		public Rotation3DKeyFrameCollection()
		{
			this._keyFrames = new List<Rotation3DKeyFrame>(2);
		}

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x060051AE RID: 20910 RVA: 0x00193686 File Offset: 0x00191C86
		public static Rotation3DKeyFrameCollection Empty
		{
			get
			{
				if (Rotation3DKeyFrameCollection.s_emptyCollection == null)
				{
					Rotation3DKeyFrameCollection rotation3DKeyFrameCollection = new Rotation3DKeyFrameCollection();
					rotation3DKeyFrameCollection._keyFrames = new List<Rotation3DKeyFrame>(0);
					rotation3DKeyFrameCollection.Freeze();
					Rotation3DKeyFrameCollection.s_emptyCollection = rotation3DKeyFrameCollection;
				}
				return Rotation3DKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x060051AF RID: 20911 RVA: 0x001936B0 File Offset: 0x00191CB0
		public new Rotation3DKeyFrameCollection Clone()
		{
			return (Rotation3DKeyFrameCollection)base.Clone();
		}

		// Token: 0x060051B0 RID: 20912 RVA: 0x001936BD File Offset: 0x00191CBD
		protected override Freezable CreateInstanceCore()
		{
			return new Rotation3DKeyFrameCollection();
		}

		// Token: 0x060051B1 RID: 20913 RVA: 0x001936C4 File Offset: 0x00191CC4
		protected override void CloneCore(Freezable sourceFreezable)
		{
			Rotation3DKeyFrameCollection rotation3DKeyFrameCollection = (Rotation3DKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = rotation3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Rotation3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Rotation3DKeyFrame rotation3DKeyFrame = (Rotation3DKeyFrame)rotation3DKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(rotation3DKeyFrame);
				base.OnFreezablePropertyChanged(null, rotation3DKeyFrame);
			}
		}

		// Token: 0x060051B2 RID: 20914 RVA: 0x00193730 File Offset: 0x00191D30
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			Rotation3DKeyFrameCollection rotation3DKeyFrameCollection = (Rotation3DKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = rotation3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Rotation3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Rotation3DKeyFrame rotation3DKeyFrame = (Rotation3DKeyFrame)rotation3DKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(rotation3DKeyFrame);
				base.OnFreezablePropertyChanged(null, rotation3DKeyFrame);
			}
		}

		// Token: 0x060051B3 RID: 20915 RVA: 0x0019379C File Offset: 0x00191D9C
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			Rotation3DKeyFrameCollection rotation3DKeyFrameCollection = (Rotation3DKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = rotation3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Rotation3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Rotation3DKeyFrame rotation3DKeyFrame = (Rotation3DKeyFrame)rotation3DKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(rotation3DKeyFrame);
				base.OnFreezablePropertyChanged(null, rotation3DKeyFrame);
			}
		}

		// Token: 0x060051B4 RID: 20916 RVA: 0x00193808 File Offset: 0x00191E08
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			Rotation3DKeyFrameCollection rotation3DKeyFrameCollection = (Rotation3DKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = rotation3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Rotation3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Rotation3DKeyFrame rotation3DKeyFrame = (Rotation3DKeyFrame)rotation3DKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(rotation3DKeyFrame);
				base.OnFreezablePropertyChanged(null, rotation3DKeyFrame);
			}
		}

		// Token: 0x060051B5 RID: 20917 RVA: 0x00193874 File Offset: 0x00191E74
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

		// Token: 0x060051B6 RID: 20918 RVA: 0x001938B9 File Offset: 0x00191EB9
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x060051B7 RID: 20919 RVA: 0x001938D1 File Offset: 0x00191ED1
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x060051B8 RID: 20920 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x060051B9 RID: 20921 RVA: 0x001938E4 File Offset: 0x00191EE4
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x060051BA RID: 20922 RVA: 0x001938F7 File Offset: 0x00191EF7
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x060051BB RID: 20923 RVA: 0x0019390C File Offset: 0x00191F0C
		public void CopyTo(Rotation3DKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x060051BC RID: 20924 RVA: 0x00193921 File Offset: 0x00191F21
		int IList.Add(object keyFrame)
		{
			return this.Add((Rotation3DKeyFrame)keyFrame);
		}

		// Token: 0x060051BD RID: 20925 RVA: 0x0019392F File Offset: 0x00191F2F
		public int Add(Rotation3DKeyFrame keyFrame)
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

		// Token: 0x060051BE RID: 20926 RVA: 0x0019396C File Offset: 0x00191F6C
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

		// Token: 0x060051BF RID: 20927 RVA: 0x001939C7 File Offset: 0x00191FC7
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((Rotation3DKeyFrame)keyFrame);
		}

		// Token: 0x060051C0 RID: 20928 RVA: 0x001939D5 File Offset: 0x00191FD5
		public bool Contains(Rotation3DKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x060051C1 RID: 20929 RVA: 0x001939E9 File Offset: 0x00191FE9
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((Rotation3DKeyFrame)keyFrame);
		}

		// Token: 0x060051C2 RID: 20930 RVA: 0x001939F7 File Offset: 0x00191FF7
		public int IndexOf(Rotation3DKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x060051C3 RID: 20931 RVA: 0x00193A0B File Offset: 0x0019200B
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (Rotation3DKeyFrame)keyFrame);
		}

		// Token: 0x060051C4 RID: 20932 RVA: 0x00193A1A File Offset: 0x0019201A
		public void Insert(int index, Rotation3DKeyFrame keyFrame)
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

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x060051C5 RID: 20933 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x060051C6 RID: 20934 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x060051C7 RID: 20935 RVA: 0x00193A4B File Offset: 0x0019204B
		void IList.Remove(object keyFrame)
		{
			this.Remove((Rotation3DKeyFrame)keyFrame);
		}

		// Token: 0x060051C8 RID: 20936 RVA: 0x00193A59 File Offset: 0x00192059
		public void Remove(Rotation3DKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x060051C9 RID: 20937 RVA: 0x00193A8A File Offset: 0x0019208A
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17001140 RID: 4416
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (Rotation3DKeyFrame)value;
			}
		}

		// Token: 0x17001141 RID: 4417
		public Rotation3DKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "Rotation3DKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002ED3 RID: 11987
		private List<Rotation3DKeyFrame> _keyFrames;

		// Token: 0x04002ED4 RID: 11988
		private static Rotation3DKeyFrameCollection s_emptyCollection;
	}
}
