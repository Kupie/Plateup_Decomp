using System;
using System.Collections.Generic;
using Controllers;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200063F RID: 1599
	public class ModuleSet : IModule
	{
		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060013DB RID: 5083 RVA: 0x00050E14 File Offset: 0x0004F014
		// (remove) Token: 0x060013DC RID: 5084 RVA: 0x00050E4C File Offset: 0x0004F04C
		public event Action<IModule> OnChangeFocus = delegate
		{
		};

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060013DD RID: 5085 RVA: 0x00050E84 File Offset: 0x0004F084
		// (set) Token: 0x060013DE RID: 5086 RVA: 0x00050EC0 File Offset: 0x0004F0C0
		public ModuleInstance Selected
		{
			get
			{
				if (this.Modules.Count == 0)
				{
					return null;
				}
				ModuleInstance moduleInstance;
				if ((moduleInstance = this._Selected) == null)
				{
					moduleInstance = (this._Selected = this.Modules[0]);
				}
				return moduleInstance;
			}
			protected set
			{
				ModuleInstance selected = this._Selected;
				if (selected != null)
				{
					selected.Module.LoseFocus();
				}
				this._Selected = value;
				this._Selected.Module.GainFocus();
				this.OnChangeFocus(this._Selected.Module);
			}
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x00050F10 File Offset: 0x0004F110
		public ModuleSet()
		{
			this.Modules = new List<ModuleInstance>();
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x00050F48 File Offset: 0x0004F148
		public void RefreshFocus()
		{
			ModuleInstance selected = this.Selected;
			if (selected == null)
			{
				return;
			}
			selected.Module.GainFocus();
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x00050F60 File Offset: 0x0004F160
		public void Clear()
		{
			foreach (ModuleInstance moduleInstance in this.Modules)
			{
				if (moduleInstance != null && moduleInstance.Module != null)
				{
					IModule module = moduleInstance.Module;
					if (module != null)
					{
						module.Destroy();
					}
				}
			}
			this.Modules = new List<ModuleInstance>();
			this._Selected = null;
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x00050FDC File Offset: 0x0004F1DC
		public void Destroy()
		{
			foreach (ModuleInstance moduleInstance in this.Modules)
			{
				IModule module = moduleInstance.Module;
				if (module != null)
				{
					module.Destroy();
				}
			}
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x00051038 File Offset: 0x0004F238
		public void AddModule(IModule module, Vector2 position)
		{
			this.Modules.Add(new ModuleInstance
			{
				Module = module,
				Position = position
			});
			if ((this._Selected == null || !this._Selected.Module.IsSelectable) && module.IsSelectable)
			{
				this.Selected = this.Modules[this.Modules.Count - 1];
			}
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x000034D0 File Offset: 0x000016D0
		public void GainFocus()
		{
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x000034D0 File Offset: 0x000016D0
		public void LoseFocus()
		{
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x000510A4 File Offset: 0x0004F2A4
		public bool HandleInteraction(InputState state)
		{
			ModuleInstance selected = this.Selected;
			if (selected != null && selected.Module.HandleInteraction(state))
			{
				return true;
			}
			if (state.MenuDown == ButtonState.Pressed)
			{
				this.MoveDown();
				return true;
			}
			if (state.MenuUp == ButtonState.Pressed)
			{
				this.MoveUp();
				return true;
			}
			if (state.MenuLeft == ButtonState.Pressed)
			{
				this.MoveLeft();
				return true;
			}
			if (state.MenuRight == ButtonState.Pressed)
			{
				this.MoveRight();
				return true;
			}
			return false;
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060013E7 RID: 5095 RVA: 0x000031ED File Offset: 0x000013ED
		public virtual bool IsSelectable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060013E8 RID: 5096 RVA: 0x00051112 File Offset: 0x0004F312
		// (set) Token: 0x060013E9 RID: 5097 RVA: 0x0005111A File Offset: 0x0004F31A
		public Vector2 Position { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x00051124 File Offset: 0x0004F324
		public virtual Bounds BoundingBox
		{
			get
			{
				Bounds bounds = default(Bounds);
				foreach (ModuleInstance moduleInstance in this.Modules)
				{
					bounds.Encapsulate(moduleInstance.Module.BoundingBox);
				}
				return bounds;
			}
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x0005118C File Offset: 0x0004F38C
		public void Select(IModule module)
		{
			foreach (ModuleInstance moduleInstance in this.Modules)
			{
				if (moduleInstance.Module == module)
				{
					this.Selected = moduleInstance;
					break;
				}
			}
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x000511EC File Offset: 0x0004F3EC
		public void MoveUp()
		{
			this.MoveVertical(true, false);
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x000511F6 File Offset: 0x0004F3F6
		public void MoveDown()
		{
			this.MoveVertical(false, false);
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x00051200 File Offset: 0x0004F400
		public void MoveLeft()
		{
			this.MoveHorizontal(false);
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x00051209 File Offset: 0x0004F409
		public void MoveRight()
		{
			this.MoveHorizontal(true);
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x00051214 File Offset: 0x0004F414
		protected virtual void MoveVertical(bool up, bool is_looping = false)
		{
			if (this.Selected == null)
			{
				return;
			}
			Vector2 vector = this.Selected.Position;
			if (is_looping)
			{
				vector += (float)(up ? (-1) : 1) * new Vector2(0f, 20f);
			}
			ModuleInstance moduleInstance = this.Selected;
			float num = 99f;
			foreach (ModuleInstance moduleInstance2 in this.Modules)
			{
				if (moduleInstance2 != this.Selected && moduleInstance2.Module.IsSelectable)
				{
					Vector2 vector2 = moduleInstance2.Position - vector;
					float num2 = Mathf.Abs(vector2.y);
					if (num2 >= 0.25f && vector2.y > 0f == up && num2 < num)
					{
						num = num2;
						moduleInstance = moduleInstance2;
					}
				}
			}
			if (num > 98f && !is_looping)
			{
				this.MoveVertical(up, true);
				return;
			}
			this.Selected = moduleInstance;
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x00051320 File Offset: 0x0004F520
		protected virtual void MoveHorizontal(bool right)
		{
			if (this.Selected == null)
			{
				return;
			}
			Vector2 position = this.Selected.Position;
			ModuleInstance moduleInstance = this.Selected;
			float num = 99f;
			foreach (ModuleInstance moduleInstance2 in this.Modules)
			{
				if (moduleInstance2 != this.Selected && moduleInstance2.Module.IsSelectable)
				{
					Vector2 vector = moduleInstance2.Position - position;
					float num2 = Mathf.Abs(vector.x);
					if (Mathf.Abs(vector.y) <= 0.25f && vector.x > 0f == right && num2 < num)
					{
						num = num2;
						moduleInstance = moduleInstance2;
					}
				}
			}
			this.Selected = moduleInstance;
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x000513FC File Offset: 0x0004F5FC
		public void Move(Vector2 direction)
		{
			if (this.Selected == null)
			{
				return;
			}
			Vector2 position = this.Selected.Position;
			direction = direction.normalized;
			ModuleInstance moduleInstance = this.Selected;
			float num = 99f;
			foreach (ModuleInstance moduleInstance2 in this.Modules)
			{
				if (moduleInstance2 != this.Selected && moduleInstance2.Module.IsSelectable)
				{
					Vector2 vector = moduleInstance2.Position - position;
					float magnitude = vector.magnitude;
					if ((vector.x * direction.x + vector.y * direction.y) / magnitude >= 0.5f)
					{
						float sqrMagnitude = vector.sqrMagnitude;
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
							moduleInstance = moduleInstance2;
						}
					}
				}
			}
			this.Selected = moduleInstance;
		}

		// Token: 0x0400109E RID: 4254
		public List<ModuleInstance> Modules;

		// Token: 0x0400109F RID: 4255
		private ModuleInstance _Selected;
	}
}
