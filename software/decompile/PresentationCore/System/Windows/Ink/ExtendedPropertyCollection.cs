using System;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace System.Windows.Ink
{
	// Token: 0x0200035F RID: 863
	internal sealed class ExtendedPropertyCollection
	{
		// Token: 0x06002449 RID: 9289 RVA: 0x00101C33 File Offset: 0x00100233
		internal ExtendedPropertyCollection()
		{
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x00101C50 File Offset: 0x00100250
		public override bool Equals(object o)
		{
			if (o == null || o.GetType() != base.GetType())
			{
				return false;
			}
			ExtendedPropertyCollection extendedPropertyCollection = (ExtendedPropertyCollection)o;
			if (extendedPropertyCollection.Count != this.Count)
			{
				return false;
			}
			for (int i = 0; i < extendedPropertyCollection.Count; i++)
			{
				bool flag = false;
				for (int j = 0; j < this._extendedProperties.Count; j++)
				{
					if (this._extendedProperties[j].Equals(extendedPropertyCollection[i]))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x000FC600 File Offset: 0x000FAC00
		public static bool operator ==(ExtendedPropertyCollection first, ExtendedPropertyCollection second)
		{
			return (first == null && second == null) || first == second || (first != null && second != null && first.Equals(second));
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x00101CD9 File Offset: 0x001002D9
		public static bool operator !=(ExtendedPropertyCollection first, ExtendedPropertyCollection second)
		{
			return !(first == second);
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x000FC5B0 File Offset: 0x000FABB0
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x00101CE8 File Offset: 0x001002E8
		internal bool Contains(Guid attributeId)
		{
			for (int i = 0; i < this._extendedProperties.Count; i++)
			{
				if (this._extendedProperties[i].Id == attributeId)
				{
					this._optimisticIndex = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x00101D30 File Offset: 0x00100330
		internal ExtendedPropertyCollection Clone()
		{
			ExtendedPropertyCollection extendedPropertyCollection = new ExtendedPropertyCollection();
			for (int i = 0; i < this._extendedProperties.Count; i++)
			{
				extendedPropertyCollection.Add(this._extendedProperties[i].Clone());
			}
			return extendedPropertyCollection;
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x00101D74 File Offset: 0x00100374
		internal void Add(Guid id, object value)
		{
			if (this.Contains(id))
			{
				throw new ArgumentException(SR.Get("EPExists"), "id");
			}
			ExtendedProperty extendedProperty = new ExtendedProperty(id, value);
			this.Add(extendedProperty);
		}

		// Token: 0x06002451 RID: 9297 RVA: 0x00101DB0 File Offset: 0x001003B0
		internal void Remove(Guid id)
		{
			if (!this.Contains(id))
			{
				throw new ArgumentException(SR.Get("EPGuidNotFound"), "id");
			}
			ExtendedProperty extendedPropertyById = this.GetExtendedPropertyById(id);
			this._extendedProperties.Remove(extendedPropertyById);
			this._optimisticIndex = -1;
			if (this.Changed != null)
			{
				ExtendedPropertiesChangedEventArgs e = new ExtendedPropertiesChangedEventArgs(extendedPropertyById, null);
				this.Changed(this, e);
			}
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x00101E14 File Offset: 0x00100414
		internal Guid[] GetGuidArray()
		{
			if (this._extendedProperties.Count > 0)
			{
				Guid[] array = new Guid[this._extendedProperties.Count];
				for (int i = 0; i < this._extendedProperties.Count; i++)
				{
					array[i] = this[i].Id;
				}
				return array;
			}
			return Array.Empty<Guid>();
		}

		// Token: 0x1700071F RID: 1823
		internal object this[Guid attributeId]
		{
			get
			{
				ExtendedProperty extendedPropertyById = this.GetExtendedPropertyById(attributeId);
				if (extendedPropertyById == null)
				{
					throw new ArgumentException(SR.Get("EPNotFound"), "attributeId");
				}
				return extendedPropertyById.Value;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				for (int i = 0; i < this._extendedProperties.Count; i++)
				{
					ExtendedProperty extendedProperty = this._extendedProperties[i];
					if (extendedProperty.Id == attributeId)
					{
						object value2 = extendedProperty.Value;
						extendedProperty.Value = value;
						if (this.Changed != null)
						{
							ExtendedPropertiesChangedEventArgs e = new ExtendedPropertiesChangedEventArgs(new ExtendedProperty(extendedProperty.Id, value2), extendedProperty);
							this.Changed(this, e);
						}
						return;
					}
				}
				ExtendedProperty extendedProperty2 = new ExtendedProperty(attributeId, value);
				this.Add(extendedProperty2);
			}
		}

		// Token: 0x17000720 RID: 1824
		internal ExtendedProperty this[int index]
		{
			get
			{
				return this._extendedProperties[index];
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06002456 RID: 9302 RVA: 0x00101F3E File Offset: 0x0010053E
		internal int Count
		{
			get
			{
				return this._extendedProperties.Count;
			}
		}

		// Token: 0x14000164 RID: 356
		// (add) Token: 0x06002457 RID: 9303 RVA: 0x00101F4C File Offset: 0x0010054C
		// (remove) Token: 0x06002458 RID: 9304 RVA: 0x00101F84 File Offset: 0x00100584
		internal event ExtendedPropertiesChangedEventHandler Changed;

		// Token: 0x06002459 RID: 9305 RVA: 0x00101FBC File Offset: 0x001005BC
		private void Add(ExtendedProperty extendedProperty)
		{
			this._extendedProperties.Add(extendedProperty);
			if (this.Changed != null)
			{
				ExtendedPropertiesChangedEventArgs e = new ExtendedPropertiesChangedEventArgs(null, extendedProperty);
				this.Changed(this, e);
			}
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x00101FF4 File Offset: 0x001005F4
		private ExtendedProperty GetExtendedPropertyById(Guid id)
		{
			if (this._optimisticIndex != -1 && this._optimisticIndex < this._extendedProperties.Count && this._extendedProperties[this._optimisticIndex].Id == id)
			{
				return this._extendedProperties[this._optimisticIndex];
			}
			for (int i = 0; i < this._extendedProperties.Count; i++)
			{
				if (this._extendedProperties[i].Id == id)
				{
					return this._extendedProperties[i];
				}
			}
			return null;
		}

		// Token: 0x04001748 RID: 5960
		private List<ExtendedProperty> _extendedProperties = new List<ExtendedProperty>();

		// Token: 0x04001749 RID: 5961
		private int _optimisticIndex = -1;
	}
}
