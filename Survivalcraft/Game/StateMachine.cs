using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x02000356 RID: 854
	public class StateMachine
	{
		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06001C79 RID: 7289 RVA: 0x001002A0 File Offset: 0x000FE4A0
		// (remove) Token: 0x06001C7A RID: 7290 RVA: 0x001002D8 File Offset: 0x000FE4D8
		public event Action<string> OnTransitionChange;

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001C7B RID: 7291 RVA: 0x0010030D File Offset: 0x000FE50D
		public string PreviousState
		{
			get
			{
				if (this.m_previousState == null)
				{
					return null;
				}
				return this.m_previousState.Name;
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001C7C RID: 7292 RVA: 0x00100324 File Offset: 0x000FE524
		public string CurrentState
		{
			get
			{
				if (this.m_currentState == null)
				{
					return null;
				}
				return this.m_currentState.Name;
			}
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x0010033C File Offset: 0x000FE53C
		public void AddState(string name, Action enter, Action update, Action leave)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new Exception("State name must not be empty or null.");
			}
			this.m_states.Add(name, new StateMachine.State
			{
				Name = name,
				Enter = enter,
				Update = update,
				Leave = leave
			});
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x0010038C File Offset: 0x000FE58C
		public void TransitionTo(string stateName)
		{
			StateMachine.State state = this.FindState(stateName);
			if (state != this.m_currentState)
			{
				Action<string> onTransitionChange = this.OnTransitionChange;
				if (onTransitionChange != null)
				{
					onTransitionChange(stateName);
				}
				if (this.m_currentState != null && this.m_currentState.Leave != null)
				{
					this.m_currentState.Leave();
				}
				this.m_previousState = this.m_currentState;
				this.m_currentState = state;
				if (this.m_currentState != null && this.m_currentState.Enter != null)
				{
					this.m_currentState.Enter();
				}
			}
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x00100419 File Offset: 0x000FE619
		public void Update()
		{
			if (this.m_currentState != null && this.m_currentState.Update != null)
			{
				this.m_currentState.Update();
			}
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x00100440 File Offset: 0x000FE640
		public StateMachine.State FindState(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			StateMachine.State value;
			if (!this.m_states.TryGetValue(name, out value))
			{
				throw new InvalidOperationException("State \"" + name + "\" not found.");
			}
			return value;
		}

		// Token: 0x040013EA RID: 5098
		public Dictionary<string, StateMachine.State> m_states = new Dictionary<string, StateMachine.State>();

		// Token: 0x040013EB RID: 5099
		public StateMachine.State m_currentState;

		// Token: 0x040013EC RID: 5100
		public StateMachine.State m_previousState;

		// Token: 0x020006D5 RID: 1749
		public class State
		{
			// Token: 0x040022CD RID: 8909
			public string Name;

			// Token: 0x040022CE RID: 8910
			public Action Enter;

			// Token: 0x040022CF RID: 8911
			public Action Update;

			// Token: 0x040022D0 RID: 8912
			public Action Leave;
		}
	}
}
