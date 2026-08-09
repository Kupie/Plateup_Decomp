using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004F6 RID: 1270
	public class QueryHelper : IEquatable<QueryHelper>
	{
		// Token: 0x06000EE5 RID: 3813 RVA: 0x0003F9CC File Offset: 0x0003DBCC
		public bool Equals(QueryHelper other)
		{
			return other != null && (this == other || (object.Equals(this.AllTypes, other.AllTypes) && object.Equals(this.AnyTypes, other.AnyTypes) && object.Equals(this.NoneTypes, other.NoneTypes)));
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0003FA1D File Offset: 0x0003DC1D
		public override bool Equals(object obj)
		{
			return obj != null && (this == obj || (!(obj.GetType() != base.GetType()) && this.Equals((QueryHelper)obj)));
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x0003FA4C File Offset: 0x0003DC4C
		public override int GetHashCode()
		{
			return (((((this.AllTypes != null) ? this.AllTypes.GetHashCode() : 0) * 397) ^ ((this.AnyTypes != null) ? this.AnyTypes.GetHashCode() : 0)) * 397) ^ ((this.NoneTypes != null) ? this.NoneTypes.GetHashCode() : 0);
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x0003FAA9 File Offset: 0x0003DCA9
		public static bool operator ==(QueryHelper left, QueryHelper right)
		{
			return object.Equals(left, right);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0003FAB2 File Offset: 0x0003DCB2
		public static bool operator !=(QueryHelper left, QueryHelper right)
		{
			return !object.Equals(left, right);
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0003FABE File Offset: 0x0003DCBE
		public static implicit operator EntityQueryDesc(QueryHelper q)
		{
			return q.Build();
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0003FAC8 File Offset: 0x0003DCC8
		public EntityQueryDesc Build()
		{
			return new EntityQueryDesc
			{
				All = (this.AllTypes ?? new ComponentType[0]),
				Any = (this.AnyTypes ?? new ComponentType[0]),
				None = (this.NoneTypes ?? new ComponentType[0])
			};
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0003FB1C File Offset: 0x0003DD1C
		public QueryHelper All(params ComponentType[] arr)
		{
			this.AllTypes = arr;
			return this;
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0003FB26 File Offset: 0x0003DD26
		public QueryHelper Any(params ComponentType[] arr)
		{
			this.AnyTypes = arr;
			return this;
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0003FB30 File Offset: 0x0003DD30
		public QueryHelper None(params ComponentType[] arr)
		{
			this.NoneTypes = arr;
			return this;
		}

		// Token: 0x04000CB0 RID: 3248
		private ComponentType[] AllTypes;

		// Token: 0x04000CB1 RID: 3249
		private ComponentType[] AnyTypes;

		// Token: 0x04000CB2 RID: 3250
		private ComponentType[] NoneTypes;
	}
}
