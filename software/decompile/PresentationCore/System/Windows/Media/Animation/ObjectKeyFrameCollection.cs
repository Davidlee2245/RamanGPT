using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200080F RID: 2063
	public class ObjectKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004FFB RID: 20475 RVA: 0x0018D592 File Offset: 0x0018BB92
		public ObjectKeyFrameCollection()
		{
			this._keyFrames = new List<ObjectKeyFrame>(2);
		}

		// Token: 0x170010DE RID: 4318
		// (get) Token: 0x06004FFC RID: 20476 RVA: 0x0018D5A6 File Offset: 0x0018BBA6
		public static ObjectKeyFrameCollection Empty
		{
			get
			{
				if (ObjectKeyFrameCollection.s_emptyCollection == null)
				{
					ObjectKeyFrameCollection objectKeyFrameCollection = new ObjectKeyFrameCollection();
					objectKeyFrameCollection._keyFrames = new List<ObjectKeyFrame>(0);
					objectKeyFrameCollection.Freeze();
					ObjectKeyFrameCollection.s_emptyCollection = objectKeyFrameCollection;
				}
				return ObjectKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004FFD RID: 20477 RVA: 0x0018D5D0 File Offset: 0x0018BBD0
		public new ObjectKeyFrameCollection Clone()
		{
			return (ObjectKeyFrameCollection)base.Clone();
		}

		// Token: 0x06004FFE RID: 20478 RVA: 0x0018D5DD File Offset: 0x0018BBDD
		protected override Freezable CreateInstanceCore()
		{
			return new ObjectKeyFrameCollection();
		}

		// Token: 0x06004FFF RID: 20479 RVA: 0x0018D5E4 File Offset: 0x0018BBE4
		protected override void CloneCore(Freezable sourceFreezable)
		{
			ObjectKeyFrameCollection objectKeyFrameCollection = (ObjectKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = objectKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ObjectKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ObjectKeyFrame objectKeyFrame = (ObjectKeyFrame)objectKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(objectKeyFrame);
				base.OnFreezablePropertyChanged(null, objectKeyFrame);
			}
		}

		// Token: 0x06005000 RID: 20480 RVA: 0x0018D650 File Offset: 0x0018BC50
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			ObjectKeyFrameCollection objectKeyFrameCollection = (ObjectKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = objectKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ObjectKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ObjectKeyFrame objectKeyFrame = (ObjectKeyFrame)objectKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(objectKeyFrame);
				base.OnFreezablePropertyChanged(null, objectKeyFrame);
			}
		}

		// Token: 0x06005001 RID: 20481 RVA: 0x0018D6BC File Offset: 0x0018BCBC
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			ObjectKeyFrameCollection objectKeyFrameCollection = (ObjectKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = objectKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ObjectKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ObjectKeyFrame objectKeyFrame = (ObjectKeyFrame)objectKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(objectKeyFrame);
				base.OnFreezablePropertyChanged(null, objectKeyFrame);
			}
		}

		// Token: 0x06005002 RID: 20482 RVA: 0x0018D728 File Offset: 0x0018BD28
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			ObjectKeyFrameCollection objectKeyFrameCollection = (ObjectKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = objectKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<ObjectKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				ObjectKeyFrame objectKeyFrame = (ObjectKeyFrame)objectKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(objectKeyFrame);
				base.OnFreezablePropertyChanged(null, objectKeyFrame);
			}
		}

		// Token: 0x06005003 RID: 20483 RVA: 0x0018D794 File Offset: 0x0018BD94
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

		// Token: 0x06005004 RID: 20484 RVA: 0x0018D7D9 File Offset: 0x0018BDD9
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x170010DF RID: 4319
		// (get) Token: 0x06005005 RID: 20485 RVA: 0x0018D7F1 File Offset: 0x0018BDF1
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06005006 RID: 20486 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06005007 RID: 20487 RVA: 0x0018D804 File Offset: 0x0018BE04
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06005008 RID: 20488 RVA: 0x0018D817 File Offset: 0x0018BE17
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06005009 RID: 20489 RVA: 0x0018D82C File Offset: 0x0018BE2C
		public void CopyTo(ObjectKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x0600500A RID: 20490 RVA: 0x0018D841 File Offset: 0x0018BE41
		int IList.Add(object keyFrame)
		{
			return this.Add((ObjectKeyFrame)keyFrame);
		}

		// Token: 0x0600500B RID: 20491 RVA: 0x0018D84F File Offset: 0x0018BE4F
		public int Add(ObjectKeyFrame keyFrame)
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

		// Token: 0x0600500C RID: 20492 RVA: 0x0018D88C File Offset: 0x0018BE8C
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

		// Token: 0x0600500D RID: 20493 RVA: 0x0018D8E7 File Offset: 0x0018BEE7
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((ObjectKeyFrame)keyFrame);
		}

		// Token: 0x0600500E RID: 20494 RVA: 0x0018D8F5 File Offset: 0x0018BEF5
		public bool Contains(ObjectKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x0600500F RID: 20495 RVA: 0x0018D909 File Offset: 0x0018BF09
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((ObjectKeyFrame)keyFrame);
		}

		// Token: 0x06005010 RID: 20496 RVA: 0x0018D917 File Offset: 0x0018BF17
		public int IndexOf(ObjectKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06005011 RID: 20497 RVA: 0x0018D92B File Offset: 0x0018BF2B
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (ObjectKeyFrame)keyFrame);
		}

		// Token: 0x06005012 RID: 20498 RVA: 0x0018D93A File Offset: 0x0018BF3A
		public void Insert(int index, ObjectKeyFrame keyFrame)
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

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x06005013 RID: 20499 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x06005014 RID: 20500 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06005015 RID: 20501 RVA: 0x0018D96B File Offset: 0x0018BF6B
		void IList.Remove(object keyFrame)
		{
			this.Remove((ObjectKeyFrame)keyFrame);
		}

		// Token: 0x06005016 RID: 20502 RVA: 0x0018D979 File Offset: 0x0018BF79
		public void Remove(ObjectKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06005017 RID: 20503 RVA: 0x0018D9AA File Offset: 0x0018BFAA
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x170010E4 RID: 4324
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (ObjectKeyFrame)value;
			}
		}

		// Token: 0x170010E5 RID: 4325
		public ObjectKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "ObjectKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002E88 RID: 11912
		private List<ObjectKeyFrame> _keyFrames;

		// Token: 0x04002E89 RID: 11913
		private static ObjectKeyFrameCollection s_emptyCollection;
	}
}
