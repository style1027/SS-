using System;

namespace Game.Server.Event
{
	// Token: 0x02000429 RID: 1065
	public interface ICreatureHealthEventHandle
	{
		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x060024AC RID: 9388
		byte FirstLevel { get; }

		// Token: 0x060024AD RID: 9389
		bool Heal(ComponentHealth componentHealth, float amount);

		// Token: 0x060024AE RID: 9390
		bool Injure(ComponentHealth componentHealth, float amount, ComponentCreature attacker, string cause);
	}
}
