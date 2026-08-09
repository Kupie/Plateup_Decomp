using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200008E RID: 142
	public class HandleFranchiseQuitEvent : FranchiseSystem
	{
		// Token: 0x060001A5 RID: 421 RVA: 0x0000A8D2 File Offset: 0x00008AD2
		protected override void Initialise()
		{
			base.Initialise();
			this.Quits = base.GetEntityQuery(new ComponentType[] { typeof(CRequestQuitEvent) });
			base.RequireForUpdate(this.Quits);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000A910 File Offset: 0x00008B10
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Quits);
			Debug.LogWarning("Quitting: user request");
			Session.SoftExit();
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000161 RID: 353
		private EntityQuery Quits;
	}
}
