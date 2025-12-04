using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000853 RID: 2131
	public class VectorKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x060053F4 RID: 21492 RVA: 0x0019A872 File Offset: 0x00198E72
		public VectorKeyFrameCollection()
		{
			this._keyFrames = new List<VectorKeyFrame>(2);
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x060053F5 RID: 21493 RVA: 0x0019A886 File Offset: 0x00198E86
		public static VectorKeyFrameCollection Empty
		{
			get
			{
				if (VectorKeyFrameCollection.s_emptyCollection == null)
				{
					VectorKeyFrameCollection vectorKeyFrameCollection = new VectorKeyFrameCollection();
					vectorKeyFrameCollection._keyFrames = new List<VectorKeyFrame>(0);
					vectorKeyFrameCollection.Freeze();
					VectorKeyFrameCollection.s_emptyCollection = vectorKeyFrameCollection;
				}
				return VectorKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x060053F6 RID: 21494 RVA: 0x0019A8B0 File Offset: 0x00198EB0
		public new VectorKeyFrameCollection Clone()
		{
			return (VectorKeyFrameCollection)base.Clone();
		}

		// Token: 0x060053F7 RID: 21495 RVA: 0x0019A8BD File Offset: 0x00198EBD
		protected override Freezable CreateInstanceCore()
		{
			return new VectorKeyFrameCollection();
		}

		// Token: 0x060053F8 RID: 21496 RVA: 0x0019A8C4 File Offset: 0x00198EC4
		protected override void CloneCore(Freezable sourceFreezable)
		{
			VectorKeyFrameCollection vectorKeyFrameCollection = (VectorKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = vectorKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<VectorKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				VectorKeyFrame vectorKeyFrame = (VectorKeyFrame)vectorKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(vectorKeyFrame);
				base.OnFreezablePropertyChanged(null, vectorKeyFrame);
			}
		}

		// Token: 0x060053F9 RID: 21497 RVA: 0x0019A930 File Offset: 0x00198F30
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			VectorKeyFrameCollection vectorKeyFrameCollection = (VectorKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = vectorKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<VectorKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				VectorKeyFrame vectorKeyFrame = (VectorKeyFrame)vectorKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(vectorKeyFrame);
				base.OnFreezablePropertyChanged(null, vectorKeyFrame);
			}
		}

		// Token: 0x060053FA RID: 21498 RVA: 0x0019A99C File Offset: 0x00198F9C
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			VectorKeyFrameCollection vectorKeyFrameCollection = (VectorKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = vectorKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<VectorKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				VectorKeyFrame vectorKeyFrame = (VectorKeyFrame)vectorKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(vectorKeyFrame);
				base.OnFreezablePropertyChanged(null, vectorKeyFrame);
			}
		}

		// Token: 0x060053FB RID: 21499 RVA: 0x0019AA08 File Offset: 0x00199008
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			VectorKeyFrameCollection vectorKeyFrameCollection = (VectorKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = vectorKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<VectorKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				VectorKeyFrame vectorKeyFrame = (VectorKeyFrame)vectorKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(vectorKeyFrame);
				base.OnFreezablePropertyChanged(null, vectorKeyFrame);
			}
		}

		// Token: 0x060053FC RID: 21500 RVA: 0x0019AA74 File Offset: 0x00199074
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

		// Token: 0x060053FD RID: 21501 RVA: 0x0019AAB9 File Offset: 0x001990B9
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x060053FE RID: 21502 RVA: 0x0019AAD1 File Offset: 0x001990D1
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x060053FF RID: 21503 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x06005400 RID: 21504 RVA: 0x0019AAE4 File Offset: 0x001990E4
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06005401 RID: 21505 RVA: 0x0019AAF7 File Offset: 0x001990F7
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06005402 RID: 21506 RVA: 0x0019AB0C File Offset: 0x0019910C
		public void CopyTo(VectorKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06005403 RID: 21507 RVA: 0x0019AB21 File Offset: 0x00199121
		int IList.Add(object keyFrame)
		{
			return this.Add((VectorKeyFrame)keyFrame);
		}

		// Token: 0x06005404 RID: 21508 RVA: 0x0019AB2F File Offset: 0x0019912F
		public int Add(VectorKeyFrame keyFrame)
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

		// Token: 0x06005405 RID: 21509 RVA: 0x0019AB6C File Offset: 0x0019916C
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

		// Token: 0x06005406 RID: 21510 RVA: 0x0019ABC7 File Offset: 0x001991C7
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((VectorKeyFrame)keyFrame);
		}

		// Token: 0x06005407 RID: 21511 RVA: 0x0019ABD5 File Offset: 0x001991D5
		public bool Contains(VectorKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06005408 RID: 21512 RVA: 0x0019ABE9 File Offset: 0x001991E9
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((VectorKeyFrame)keyFrame);
		}

		// Token: 0x06005409 RID: 21513 RVA: 0x0019ABF7 File Offset: 0x001991F7
		public int IndexOf(VectorKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x0600540A RID: 21514 RVA: 0x0019AC0B File Offset: 0x0019920B
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (VectorKeyFrame)keyFrame);
		}

		// Token: 0x0600540B RID: 21515 RVA: 0x0019AC1A File Offset: 0x0019921A
		public void Insert(int index, VectorKeyFrame keyFrame)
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

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x0600540C RID: 21516 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x0600540D RID: 21517 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x0600540E RID: 21518 RVA: 0x0019AC4B File Offset: 0x0019924B
		void IList.Remove(object keyFrame)
		{
			this.Remove((VectorKeyFrame)keyFrame);
		}

		// Token: 0x0600540F RID: 21519 RVA: 0x0019AC59 File Offset: 0x00199259
		public void Remove(VectorKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06005410 RID: 21520 RVA: 0x0019AC8A File Offset: 0x0019928A
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x170011AD RID: 4525
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (VectorKeyFrame)value;
			}
		}

		// Token: 0x170011AE RID: 4526
		public VectorKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "VectorKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002F2B RID: 12075
		private List<VectorKeyFrame> _keyFrames;

		// Token: 0x04002F2C RID: 12076
		private static VectorKeyFrameCollection s_emptyCollection;
	}
}
