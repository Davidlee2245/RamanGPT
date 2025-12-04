using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200084D RID: 2125
	public class Vector3DKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06005396 RID: 21398 RVA: 0x00199376 File Offset: 0x00197976
		public Vector3DKeyFrameCollection()
		{
			this._keyFrames = new List<Vector3DKeyFrame>(2);
		}

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06005397 RID: 21399 RVA: 0x0019938A File Offset: 0x0019798A
		public static Vector3DKeyFrameCollection Empty
		{
			get
			{
				if (Vector3DKeyFrameCollection.s_emptyCollection == null)
				{
					Vector3DKeyFrameCollection vector3DKeyFrameCollection = new Vector3DKeyFrameCollection();
					vector3DKeyFrameCollection._keyFrames = new List<Vector3DKeyFrame>(0);
					vector3DKeyFrameCollection.Freeze();
					Vector3DKeyFrameCollection.s_emptyCollection = vector3DKeyFrameCollection;
				}
				return Vector3DKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06005398 RID: 21400 RVA: 0x001993B4 File Offset: 0x001979B4
		public new Vector3DKeyFrameCollection Clone()
		{
			return (Vector3DKeyFrameCollection)base.Clone();
		}

		// Token: 0x06005399 RID: 21401 RVA: 0x001993C1 File Offset: 0x001979C1
		protected override Freezable CreateInstanceCore()
		{
			return new Vector3DKeyFrameCollection();
		}

		// Token: 0x0600539A RID: 21402 RVA: 0x001993C8 File Offset: 0x001979C8
		protected override void CloneCore(Freezable sourceFreezable)
		{
			Vector3DKeyFrameCollection vector3DKeyFrameCollection = (Vector3DKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = vector3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Vector3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Vector3DKeyFrame vector3DKeyFrame = (Vector3DKeyFrame)vector3DKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(vector3DKeyFrame);
				base.OnFreezablePropertyChanged(null, vector3DKeyFrame);
			}
		}

		// Token: 0x0600539B RID: 21403 RVA: 0x00199434 File Offset: 0x00197A34
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			Vector3DKeyFrameCollection vector3DKeyFrameCollection = (Vector3DKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = vector3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Vector3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Vector3DKeyFrame vector3DKeyFrame = (Vector3DKeyFrame)vector3DKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(vector3DKeyFrame);
				base.OnFreezablePropertyChanged(null, vector3DKeyFrame);
			}
		}

		// Token: 0x0600539C RID: 21404 RVA: 0x001994A0 File Offset: 0x00197AA0
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			Vector3DKeyFrameCollection vector3DKeyFrameCollection = (Vector3DKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = vector3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Vector3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Vector3DKeyFrame vector3DKeyFrame = (Vector3DKeyFrame)vector3DKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(vector3DKeyFrame);
				base.OnFreezablePropertyChanged(null, vector3DKeyFrame);
			}
		}

		// Token: 0x0600539D RID: 21405 RVA: 0x0019950C File Offset: 0x00197B0C
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			Vector3DKeyFrameCollection vector3DKeyFrameCollection = (Vector3DKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = vector3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Vector3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Vector3DKeyFrame vector3DKeyFrame = (Vector3DKeyFrame)vector3DKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(vector3DKeyFrame);
				base.OnFreezablePropertyChanged(null, vector3DKeyFrame);
			}
		}

		// Token: 0x0600539E RID: 21406 RVA: 0x00199578 File Offset: 0x00197B78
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

		// Token: 0x0600539F RID: 21407 RVA: 0x001995BD File Offset: 0x00197BBD
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x060053A0 RID: 21408 RVA: 0x001995D5 File Offset: 0x00197BD5
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x060053A1 RID: 21409 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x060053A2 RID: 21410 RVA: 0x001995E8 File Offset: 0x00197BE8
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x060053A3 RID: 21411 RVA: 0x001995FB File Offset: 0x00197BFB
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x060053A4 RID: 21412 RVA: 0x00199610 File Offset: 0x00197C10
		public void CopyTo(Vector3DKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x060053A5 RID: 21413 RVA: 0x00199625 File Offset: 0x00197C25
		int IList.Add(object keyFrame)
		{
			return this.Add((Vector3DKeyFrame)keyFrame);
		}

		// Token: 0x060053A6 RID: 21414 RVA: 0x00199633 File Offset: 0x00197C33
		public int Add(Vector3DKeyFrame keyFrame)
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

		// Token: 0x060053A7 RID: 21415 RVA: 0x00199670 File Offset: 0x00197C70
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

		// Token: 0x060053A8 RID: 21416 RVA: 0x001996CB File Offset: 0x00197CCB
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((Vector3DKeyFrame)keyFrame);
		}

		// Token: 0x060053A9 RID: 21417 RVA: 0x001996D9 File Offset: 0x00197CD9
		public bool Contains(Vector3DKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x060053AA RID: 21418 RVA: 0x001996ED File Offset: 0x00197CED
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((Vector3DKeyFrame)keyFrame);
		}

		// Token: 0x060053AB RID: 21419 RVA: 0x001996FB File Offset: 0x00197CFB
		public int IndexOf(Vector3DKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x060053AC RID: 21420 RVA: 0x0019970F File Offset: 0x00197D0F
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (Vector3DKeyFrame)keyFrame);
		}

		// Token: 0x060053AD RID: 21421 RVA: 0x0019971E File Offset: 0x00197D1E
		public void Insert(int index, Vector3DKeyFrame keyFrame)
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

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x060053AE RID: 21422 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x060053AF RID: 21423 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x060053B0 RID: 21424 RVA: 0x0019974F File Offset: 0x00197D4F
		void IList.Remove(object keyFrame)
		{
			this.Remove((Vector3DKeyFrame)keyFrame);
		}

		// Token: 0x060053B1 RID: 21425 RVA: 0x0019975D File Offset: 0x00197D5D
		public void Remove(Vector3DKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x060053B2 RID: 21426 RVA: 0x0019978E File Offset: 0x00197D8E
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17001199 RID: 4505
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (Vector3DKeyFrame)value;
			}
		}

		// Token: 0x1700119A RID: 4506
		public Vector3DKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "Vector3DKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002F1A RID: 12058
		private List<Vector3DKeyFrame> _keyFrames;

		// Token: 0x04002F1B RID: 12059
		private static Vector3DKeyFrameCollection s_emptyCollection;
	}
}
