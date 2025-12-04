using System;

namespace dnlib.DotNet
{
	// Token: 0x0200006F RID: 111
	public sealed class CANamedArgument : ICloneable
	{
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0000CEDB File Offset: 0x0000B0DB
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x0000CEE3 File Offset: 0x0000B0E3
		public bool IsField
		{
			get
			{
				return this.isField;
			}
			set
			{
				this.isField = value;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0000CEEC File Offset: 0x0000B0EC
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0000CEF7 File Offset: 0x0000B0F7
		public bool IsProperty
		{
			get
			{
				return !this.isField;
			}
			set
			{
				this.isField = !value;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0000CF03 File Offset: 0x0000B103
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x0000CF0B File Offset: 0x0000B10B
		public TypeSig Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0000CF14 File Offset: 0x0000B114
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0000CF1C File Offset: 0x0000B11C
		public UTF8String Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0000CF25 File Offset: 0x0000B125
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x0000CF2D File Offset: 0x0000B12D
		public CAArgument Argument
		{
			get
			{
				return this.argument;
			}
			set
			{
				this.argument = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0000CF36 File Offset: 0x0000B136
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x0000CF43 File Offset: 0x0000B143
		public TypeSig ArgumentType
		{
			get
			{
				return this.argument.Type;
			}
			set
			{
				this.argument.Type = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x0000CF51 File Offset: 0x0000B151
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x0000CF5E File Offset: 0x0000B15E
		public object Value
		{
			get
			{
				return this.argument.Value;
			}
			set
			{
				this.argument.Value = value;
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0000CF6C File Offset: 0x0000B16C
		public CANamedArgument()
		{
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0000CF74 File Offset: 0x0000B174
		public CANamedArgument(bool isField)
		{
			this.isField = isField;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0000CF83 File Offset: 0x0000B183
		public CANamedArgument(bool isField, TypeSig type)
		{
			this.isField = isField;
			this.type = type;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0000CF99 File Offset: 0x0000B199
		public CANamedArgument(bool isField, TypeSig type, UTF8String name)
		{
			this.isField = isField;
			this.type = type;
			this.name = name;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0000CFB6 File Offset: 0x0000B1B6
		public CANamedArgument(bool isField, TypeSig type, UTF8String name, CAArgument argument)
		{
			this.isField = isField;
			this.type = type;
			this.name = name;
			this.argument = argument;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0000CFDB File Offset: 0x0000B1DB
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0000CFE3 File Offset: 0x0000B1E3
		public CANamedArgument Clone()
		{
			return new CANamedArgument(this.isField, this.type, this.name, this.argument.Clone());
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0000D008 File Offset: 0x0000B208
		public override string ToString()
		{
			return string.Format("({0}) {1} {2} = {3} ({4})", new object[]
			{
				this.isField ? "field" : "property",
				this.type,
				this.name,
				this.Value ?? "null",
				this.ArgumentType
			});
		}

		// Token: 0x040001E2 RID: 482
		private bool isField;

		// Token: 0x040001E3 RID: 483
		private TypeSig type;

		// Token: 0x040001E4 RID: 484
		private UTF8String name;

		// Token: 0x040001E5 RID: 485
		private CAArgument argument;
	}
}
