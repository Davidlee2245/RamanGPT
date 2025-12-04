using System;
using MS.Internal.Ink.InkSerializedFormat;
using MS.Internal.PresentationCore;

namespace System.Windows.Ink
{
	// Token: 0x02000359 RID: 857
	internal sealed class ExtendedProperty
	{
		// Token: 0x06002429 RID: 9257 RVA: 0x00100D99 File Offset: 0x000FF399
		internal ExtendedProperty(Guid id, object value)
		{
			if (id == Guid.Empty)
			{
				throw new ArgumentException(SR.Get("InvalidGuid"));
			}
			this._id = id;
			this.Value = value;
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x00100DCC File Offset: 0x000FF3CC
		public override int GetHashCode()
		{
			return this.Id.GetHashCode() ^ this.Value.GetHashCode();
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x00100DFC File Offset: 0x000FF3FC
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != base.GetType())
			{
				return false;
			}
			ExtendedProperty extendedProperty = (ExtendedProperty)obj;
			if (extendedProperty.Id == this.Id)
			{
				Type type = this.Value.GetType();
				Type type2 = extendedProperty.Value.GetType();
				if (!type.IsArray || !type2.IsArray)
				{
					return extendedProperty.Value.Equals(this.Value);
				}
				Type elementType = type.GetElementType();
				Type elementType2 = type2.GetElementType();
				if (elementType == elementType2 && elementType.IsValueType && type.GetArrayRank() == 1 && elementType2.IsValueType && type2.GetArrayRank() == 1)
				{
					Array array = (Array)this.Value;
					Array array2 = (Array)extendedProperty.Value;
					if (array.Length == array2.Length)
					{
						for (int i = 0; i < array.Length; i++)
						{
							if (!array.GetValue(i).Equals(array2.GetValue(i)))
							{
								return false;
							}
						}
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x00100F21 File Offset: 0x000FF521
		public static bool operator ==(ExtendedProperty first, ExtendedProperty second)
		{
			return (first == null && second == null) || (first != null && second != null && first.Equals(second));
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x00100F3A File Offset: 0x000FF53A
		public static bool operator !=(ExtendedProperty first, ExtendedProperty second)
		{
			return !(first == second);
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x00100F48 File Offset: 0x000FF548
		public override string ToString()
		{
			string str;
			if (this.Value == null)
			{
				str = "<undefined value>";
			}
			else if (this.Value is string)
			{
				str = "\"" + this.Value.ToString() + "\"";
			}
			else
			{
				str = this.Value.ToString();
			}
			return KnownIds.ConvertToString(this.Id) + "," + str;
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x0600242F RID: 9263 RVA: 0x00100FB1 File Offset: 0x000FF5B1
		internal Guid Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06002430 RID: 9264 RVA: 0x00100FB9 File Offset: 0x000FF5B9
		// (set) Token: 0x06002431 RID: 9265 RVA: 0x00100FC1 File Offset: 0x000FF5C1
		internal object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				ExtendedPropertySerializer.Validate(this._id, value);
				this._value = value;
			}
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x00100FE4 File Offset: 0x000FF5E4
		internal ExtendedProperty Clone()
		{
			Guid id = this._id;
			Type type = this._value.GetType();
			if (type.IsValueType || type == typeof(string))
			{
				return new ExtendedProperty(id, this._value);
			}
			if (type.IsArray)
			{
				Type elementType = type.GetElementType();
				if (elementType.IsValueType && type.GetArrayRank() == 1)
				{
					Array array = Array.CreateInstance(elementType, ((Array)this._value).Length);
					Array.Copy((Array)this._value, array, ((Array)this._value).Length);
					return new ExtendedProperty(id, array);
				}
			}
			throw new InvalidOperationException(SR.Get("InvalidDataTypeForExtendedProperty"));
		}

		// Token: 0x040016EE RID: 5870
		private Guid _id;

		// Token: 0x040016EF RID: 5871
		private object _value;
	}
}
