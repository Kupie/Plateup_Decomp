using System;
using System.Diagnostics;
using Sirenix.OdinInspector;

namespace KitchenData
{
	// Token: 0x02000028 RID: 40
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = true)]
	[DontApplyToListElements]
	[Conditional("UNITY_EDITOR")]
	public class DataInfoAttribute : Attribute
	{
		// Token: 0x06000055 RID: 85 RVA: 0x0000402D File Offset: 0x0000222D
		public DataInfoAttribute(string message)
		{
			this.Message = message;
		}

		// Token: 0x040000FF RID: 255
		public string Message;

		// Token: 0x04000100 RID: 256
		public SdfIconType Icon = SdfIconType.InfoCircleFill;
	}
}
