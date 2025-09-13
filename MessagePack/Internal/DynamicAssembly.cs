using System;
using System.Reflection;
using System.Reflection.Emit;

namespace MessagePack.Internal
{
	// Token: 0x02000054 RID: 84
	internal class DynamicAssembly
	{
		// Token: 0x06000298 RID: 664 RVA: 0x0000F770 File Offset: 0x0000D970
		public DynamicAssembly(string moduleName)
		{
			AssemblyBuilderAccess access = AssemblyBuilderAccess.RunAndCollect;
			this.assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName(moduleName), access);
			this.moduleBuilder = this.assemblyBuilder.DefineDynamicModule(moduleName + ".dll");
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000F7B4 File Offset: 0x0000D9B4
		public TypeBuilder DefineType(string name, TypeAttributes attr)
		{
			return this.moduleBuilder.DefineType(name, attr);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000F7C3 File Offset: 0x0000D9C3
		public TypeBuilder DefineType(string name, TypeAttributes attr, Type parent)
		{
			return this.moduleBuilder.DefineType(name, attr, parent);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000F7D3 File Offset: 0x0000D9D3
		public TypeBuilder DefineType(string name, TypeAttributes attr, Type parent, Type[] interfaces)
		{
			return this.moduleBuilder.DefineType(name, attr, parent, interfaces);
		}

		// Token: 0x04000156 RID: 342
		private readonly AssemblyBuilder assemblyBuilder;

		// Token: 0x04000157 RID: 343
		private readonly ModuleBuilder moduleBuilder;
	}
}
