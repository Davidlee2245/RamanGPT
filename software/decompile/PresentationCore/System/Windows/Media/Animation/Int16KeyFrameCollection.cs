using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007EE RID: 2030
	public class Int16KeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004E77 RID: 20087 RVA: 0x00188CBE File Offset: 0x001872BE
		public Int16KeyFrameCollection()
		{
			this._keyFrames = new List<Int16KeyFrame>(2);
		}

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x06004E78 RID: 20088 RVA: 0x00188CD2 File Offset: 0x001872D2
		public static Int16KeyFrameCollection Empty
		{
			get
			{
				if (Int16KeyFrameCollection.s_emptyCollection == null)
				{
					Int16KeyFrameCollection int16KeyFrameCollection = new Int16KeyFrameCollection();
					int16KeyFrameCollection._keyFrames = new List<Int16KeyFrame>(0);
					int16KeyFrameCollection.Freeze();
					Int16KeyFrameCollection.s_emptyCollection = int16KeyFrameCollection;
				}
				return Int16KeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004E79 RID: 20089 RVA: 0x00188CFC File Offset: 0x001872FC
		public new Int16KeyFrameCollection Clone()
		{
			return (Int16KeyFrameCollection)base.Clone();
		}

		// Token: 0x06004E7A RID: 20090 RVA: 0x00188D09 File Offset: 0x00187309
		protected override Freezable CreateInstanceCore()
		{
			return new Int16KeyFrameCollection();
		}

		// Token: 0x06004E7B RID: 20091 RVA: 0x00188D10 File Offset: 0x00187310
		protected override void CloneCore(Freezable sourceFreezable)
		{
			Int16KeyFrameCollection int16KeyFrameCollection = (Int16KeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = int16KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int16KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int16KeyFrame int16KeyFrame = (Int16KeyFrame)int16KeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(int16KeyFrame);
				base.OnFreezablePropertyChanged(null, int16KeyFrame);
			}
		}

		// Token: 0x06004E7C RID: 20092 RVA: 0x00188D7C File Offset: 0x0018737C
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			Int16KeyFrameCollection int16KeyFrameCollection = (Int16KeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = int16KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int16KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int16KeyFrame int16KeyFrame = (Int16KeyFrame)int16KeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(int16KeyFrame);
				base.OnFreezablePropertyChanged(null, int16KeyFrame);
			}
		}

		// Token: 0x06004E7D RID: 20093 RVA: 0x00188DE8 File Offset: 0x001873E8
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			Int16KeyFrameCollection int16KeyFrameCollection = (Int16KeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = int16KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int16KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int16KeyFrame int16KeyFrame = (Int16KeyFrame)int16KeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(int16KeyFrame);
				base.OnFreezablePropertyChanged(null, int16KeyFrame);
			}
		}

		// Token: 0x06004E7E RID: 20094 RVA: 0x00188E54 File Offset: 0x00187454
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			Int16KeyFrameCollection int16KeyFrameCollection = (Int16KeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = int16KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int16KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int16KeyFrame int16KeyFrame = (Int16KeyFrame)int16KeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(int16KeyFrame);
				base.OnFreezablePropertyChanged(null, int16KeyFrame);
			}
		}

		// Token: 0x06004E7F RID: 20095 RVA: 0x00188EC0 File Offset: 0x001874C0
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

		// Token: 0x06004E80 RID: 20096 RVA: 0x00188F05 File Offset: 0x00187505
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x06004E81 RID: 20097 RVA: 0x00188F1D File Offset: 0x0018751D
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06004E82 RID: 20098 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06004E83 RID: 20099 RVA: 0x00188F30 File Offset: 0x00187530
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06004E84 RID: 20100 RVA: 0x00188F43 File Offset: 0x00187543
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06004E85 RID: 20101 RVA: 0x00188F58 File Offset: 0x00187558
		public void CopyTo(Int16KeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06004E86 RID: 20102 RVA: 0x00188F6D File Offset: 0x0018756D
		int IList.Add(object keyFrame)
		{
			return this.Add((Int16KeyFrame)keyFrame);
		}

		// Token: 0x06004E87 RID: 20103 RVA: 0x00188F7B File Offset: 0x0018757B
		public int Add(Int16KeyFrame keyFrame)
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

		// Token: 0x06004E88 RID: 20104 RVA: 0x00188FB8 File Offset: 0x001875B8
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

		// Token: 0x06004E89 RID: 20105 RVA: 0x00189013 File Offset: 0x00187613
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((Int16KeyFrame)keyFrame);
		}

		// Token: 0x06004E8A RID: 20106 RVA: 0x00189021 File Offset: 0x00187621
		public bool Contains(Int16KeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06004E8B RID: 20107 RVA: 0x00189035 File Offset: 0x00187635
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((Int16KeyFrame)keyFrame);
		}

		// Token: 0x06004E8C RID: 20108 RVA: 0x00189043 File Offset: 0x00187643
		public int IndexOf(Int16KeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06004E8D RID: 20109 RVA: 0x00189057 File Offset: 0x00187657
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (Int16KeyFrame)keyFrame);
		}

		// Token: 0x06004E8E RID: 20110 RVA: 0x00189066 File Offset: 0x00187666
		public void Insert(int index, Int16KeyFrame keyFrame)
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

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x06004E8F RID: 20111 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x06004E90 RID: 20112 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004E91 RID: 20113 RVA: 0x00189097 File Offset: 0x00187697
		void IList.Remove(object keyFrame)
		{
			this.Remove((Int16KeyFrame)keyFrame);
		}

		// Token: 0x06004E92 RID: 20114 RVA: 0x001890A5 File Offset: 0x001876A5
		public void Remove(Int16KeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06004E93 RID: 20115 RVA: 0x001890D6 File Offset: 0x001876D6
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x170010A5 RID: 4261
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (Int16KeyFrame)value;
			}
		}

		// Token: 0x170010A6 RID: 4262
		public Int16KeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "Int16KeyFrameCollection[{0}]", index));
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

		// Token: 0x04002E5B RID: 11867
		private List<Int16KeyFrame> _keyFrames;

		// Token: 0x04002E5C RID: 11868
		private static Int16KeyFrameCollection s_emptyCollection;
	}
}
