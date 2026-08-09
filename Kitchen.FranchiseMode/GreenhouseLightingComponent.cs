using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000044 RID: 68
	public class GreenhouseLightingComponent : MonoBehaviour
	{
		// Token: 0x060000DF RID: 223 RVA: 0x00005E2C File Offset: 0x0000402C
		private void Start()
		{
			try
			{
				this.ApplianceView = base.transform.parent.parent.GetComponent<ApplianceView>();
			}
			catch
			{
			}
			Shader.SetGlobalFloat(GreenhouseLightingComponent.Min, -6f);
			float globalFloat = Shader.GetGlobalFloat(GreenhouseLightingComponent.Max);
			if (globalFloat >= 5.5f || base.transform.position.z > globalFloat)
			{
				Shader.SetGlobalFloat(GreenhouseLightingComponent.Max, base.transform.position.z);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00005EB8 File Offset: 0x000040B8
		private void Update()
		{
			if (this.ApplianceView == null)
			{
				return;
			}
			if (this.ApplianceView.IsBeingDestroyed)
			{
				this.StartDestroy();
				this.ApplianceView = null;
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00005EE3 File Offset: 0x000040E3
		private void OnDestroy()
		{
			this.StartDestroy();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005EEC File Offset: 0x000040EC
		public void StartDestroy()
		{
			Shader.SetGlobalFloat(GreenhouseLightingComponent.Max, 6f);
			float globalFloat = Shader.GetGlobalFloat(GreenhouseLightingComponent.Min);
			if (base.transform.position.z > globalFloat)
			{
				Shader.SetGlobalFloat(GreenhouseLightingComponent.Min, base.transform.position.z);
			}
		}

		// Token: 0x040000A7 RID: 167
		private static readonly int Min = Shader.PropertyToID("GreenhouseYMin");

		// Token: 0x040000A8 RID: 168
		private static readonly int Max = Shader.PropertyToID("GreenhouseYMax");

		// Token: 0x040000A9 RID: 169
		private ApplianceView ApplianceView;
	}
}
