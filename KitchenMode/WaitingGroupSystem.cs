using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000454 RID: 1108
	[UpdateInGroup(typeof(CustomerAssignmentGroup))]
	public abstract class WaitingGroupSystem : GenericSystemBase, IWaitingGroupSystem
	{
		// Token: 0x06000C40 RID: 3136 RVA: 0x00033C90 File Offset: 0x00031E90
		protected void NewGroup(CWaitingGroup assignment)
		{
			assignment.System = this;
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CWaitingGroup) });
			base.EntityManager.SetComponentData<CWaitingGroup>(entity, assignment);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0000224F File Offset: 0x0000044F
		public virtual void Accept(CAvailableAssignment assignment, CWaitingGroup group, EntityContext ctx)
		{
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x00009919 File Offset: 0x00007B19
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
