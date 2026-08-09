using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000440 RID: 1088
	[UpdateInGroup(typeof(CustomerAssignmentGroup))]
	public abstract class AssignmentSystem : GenericSystemBase, IAssignmentSystem
	{
		// Token: 0x06000C07 RID: 3079 RVA: 0x00032148 File Offset: 0x00030348
		protected void NewAssignment(CAvailableAssignment assignment)
		{
			assignment.System = this;
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CAvailableAssignment) });
			base.EntityManager.SetComponentData<CAvailableAssignment>(entity, assignment);
		}

		// Token: 0x06000C08 RID: 3080
		public abstract void Accept(CAvailableAssignment assignment, CWaitingGroup group, EntityContext ctx);

		// Token: 0x06000C0A RID: 3082 RVA: 0x00009919 File Offset: 0x00007B19
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
