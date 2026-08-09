using System;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000039 RID: 57
	public abstract class Module<T> : Module
	{
		// Token: 0x060000C1 RID: 193
		protected abstract T Generate();

		// Token: 0x060000C2 RID: 194 RVA: 0x00005AF9 File Offset: 0x00003CF9
		protected override void PerformUpdate()
		{
			this.Result = this.Generate();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00005B07 File Offset: 0x00003D07
		public override object GetValue(NodePort port)
		{
			if (port.fieldName == "Output")
			{
				return this.Result;
			}
			return null;
		}

		// Token: 0x04000080 RID: 128
		protected T Result;

		// Token: 0x04000081 RID: 129
		[Node.OutputAttribute(Node.ShowBackingValue.Never, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public LayoutGraphConnection Output;
	}
}
