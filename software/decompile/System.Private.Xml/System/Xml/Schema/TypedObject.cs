using System;
using System.Globalization;

namespace System.Xml.Schema
{
	// Token: 0x020002BF RID: 703
	internal class TypedObject
	{
		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06001DB7 RID: 7607 RVA: 0x0010893E File Offset: 0x0010753E
		public int Dim
		{
			get
			{
				return this._dim;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06001DB8 RID: 7608 RVA: 0x00108946 File Offset: 0x00107546
		public bool IsList
		{
			get
			{
				return this._isList;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06001DB9 RID: 7609 RVA: 0x0010894E File Offset: 0x0010754E
		public bool IsDecimal
		{
			get
			{
				return this._dstruct.IsDecimal;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06001DBA RID: 7610 RVA: 0x0010895B File Offset: 0x0010755B
		public decimal[] Dvalue
		{
			get
			{
				return this._dstruct.Dvalue;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x00108968 File Offset: 0x00107568
		public object Value
		{
			get
			{
				return this._ovalue;
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06001DBC RID: 7612 RVA: 0x00108970 File Offset: 0x00107570
		public XmlSchemaDatatype Type
		{
			get
			{
				return this._xsdtype;
			}
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x00108978 File Offset: 0x00107578
		public TypedObject(object obj, string svalue, XmlSchemaDatatype xsdtype)
		{
			this._ovalue = obj;
			this._svalue = svalue;
			this._xsdtype = xsdtype;
			if (xsdtype.Variety == XmlSchemaDatatypeVariety.List || xsdtype is Datatype_base64Binary || xsdtype is Datatype_hexBinary)
			{
				this._isList = true;
				this._dim = ((Array)obj).Length;
			}
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x001089D8 File Offset: 0x001075D8
		public override string ToString()
		{
			return this._svalue;
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x001089E0 File Offset: 0x001075E0
		public void SetDecimal()
		{
			if (this._dstruct != null)
			{
				return;
			}
			XmlTypeCode typeCode = this._xsdtype.TypeCode;
			if (typeCode == XmlTypeCode.Decimal || typeCode - XmlTypeCode.Integer <= 12)
			{
				if (this._isList)
				{
					this._dstruct = new TypedObject.DecimalStruct(this._dim);
					for (int i = 0; i < this._dim; i++)
					{
						this._dstruct.Dvalue[i] = Convert.ToDecimal(((Array)this._ovalue).GetValue(i), NumberFormatInfo.InvariantInfo);
					}
				}
				else
				{
					this._dstruct = new TypedObject.DecimalStruct();
					this._dstruct.Dvalue[0] = Convert.ToDecimal(this._ovalue, NumberFormatInfo.InvariantInfo);
				}
				this._dstruct.IsDecimal = true;
				return;
			}
			if (this._isList)
			{
				this._dstruct = new TypedObject.DecimalStruct(this._dim);
				return;
			}
			this._dstruct = new TypedObject.DecimalStruct();
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x00108AC8 File Offset: 0x001076C8
		private bool ListDValueEquals(TypedObject other)
		{
			for (int i = 0; i < this.Dim; i++)
			{
				if (this.Dvalue[i] != other.Dvalue[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x00108B08 File Offset: 0x00107708
		public bool Equals(TypedObject other)
		{
			if (this.Dim != other.Dim)
			{
				return false;
			}
			if (this.Type != other.Type)
			{
				if (!this.Type.IsComparable(other.Type))
				{
					return false;
				}
				other.SetDecimal();
				this.SetDecimal();
				if (this.IsDecimal && other.IsDecimal)
				{
					return this.ListDValueEquals(other);
				}
			}
			if (this.IsList)
			{
				if (other.IsList)
				{
					return this.Type.Compare(this.Value, other.Value) == 0;
				}
				Array array = this.Value as Array;
				XmlAtomicValue[] array2 = array as XmlAtomicValue[];
				if (array2 != null)
				{
					return array2.Length == 1 && array2.GetValue(0).Equals(other.Value);
				}
				return array.Length == 1 && array.GetValue(0).Equals(other.Value);
			}
			else
			{
				if (!other.IsList)
				{
					return this.Value.Equals(other.Value);
				}
				Array array3 = other.Value as Array;
				XmlAtomicValue[] array4 = array3 as XmlAtomicValue[];
				if (array4 != null)
				{
					return array4.Length == 1 && array4.GetValue(0).Equals(this.Value);
				}
				return array3.Length == 1 && array3.GetValue(0).Equals(this.Value);
			}
		}

		// Token: 0x04000FDE RID: 4062
		private TypedObject.DecimalStruct _dstruct;

		// Token: 0x04000FDF RID: 4063
		private object _ovalue;

		// Token: 0x04000FE0 RID: 4064
		private readonly string _svalue;

		// Token: 0x04000FE1 RID: 4065
		private XmlSchemaDatatype _xsdtype;

		// Token: 0x04000FE2 RID: 4066
		private readonly int _dim = 1;

		// Token: 0x04000FE3 RID: 4067
		private readonly bool _isList;

		// Token: 0x020002C0 RID: 704
		private class DecimalStruct
		{
			// Token: 0x17000904 RID: 2308
			// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x00108C4E File Offset: 0x0010784E
			// (set) Token: 0x06001DC3 RID: 7619 RVA: 0x00108C56 File Offset: 0x00107856
			public bool IsDecimal
			{
				get
				{
					return this._isDecimal;
				}
				set
				{
					this._isDecimal = value;
				}
			}

			// Token: 0x17000905 RID: 2309
			// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x00108C5F File Offset: 0x0010785F
			public decimal[] Dvalue
			{
				get
				{
					return this._dvalue;
				}
			}

			// Token: 0x06001DC5 RID: 7621 RVA: 0x00108C67 File Offset: 0x00107867
			public DecimalStruct()
			{
				this._dvalue = new decimal[1];
			}

			// Token: 0x06001DC6 RID: 7622 RVA: 0x00108C7B File Offset: 0x0010787B
			public DecimalStruct(int dim)
			{
				this._dvalue = new decimal[dim];
			}

			// Token: 0x04000FE4 RID: 4068
			private bool _isDecimal;

			// Token: 0x04000FE5 RID: 4069
			private readonly decimal[] _dvalue;
		}
	}
}
