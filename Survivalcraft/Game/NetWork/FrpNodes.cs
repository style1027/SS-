using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Game.NetWork
{
	// Token: 0x0200045C RID: 1116
	public static class FrpNodes
	{
		// Token: 0x0600260D RID: 9741 RVA: 0x0014382F File Offset: 0x00141A2F
		public static FrpNode[] GetAvailableNodes()
		{
			return (from n in FrpNodes.TestNodes
			where n.IsAvailable
			select n).ToArray<FrpNode>();
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x00143860 File Offset: 0x00141A60
		public static FrpNode GetNodeByName(string name)
		{
			return FrpNodes.TestNodes.FirstOrDefault((FrpNode n) => n.Name == name);
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x00143890 File Offset: 0x00141A90
		public static FrpNode GetBestNode()
		{
			FrpNode[] availableNodes = FrpNodes.GetAvailableNodes();
			if (availableNodes.Length == 0)
			{
				return null;
			}
			FrpNode bestNode = (from n in availableNodes
			where n.Ping > 0
			orderby n.Ping
			select n).FirstOrDefault<FrpNode>();
			return bestNode ?? availableNodes[0];
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x00143900 File Offset: 0x00141B00
		public static Task<int> TestNodePing(FrpNode node)
		{
			FrpNodes.<TestNodePing>d__4 <TestNodePing>d__;
			<TestNodePing>d__.<>t__builder = AsyncTaskMethodBuilder<int>.Create();
			<TestNodePing>d__.node = node;
			<TestNodePing>d__.<>1__state = -1;
			<TestNodePing>d__.<>t__builder.Start<FrpNodes.<TestNodePing>d__4>(ref <TestNodePing>d__);
			return <TestNodePing>d__.<>t__builder.Task;
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x00143944 File Offset: 0x00141B44
		public static Task TestAllNodesPing()
		{
			FrpNodes.<TestAllNodesPing>d__5 <TestAllNodesPing>d__;
			<TestAllNodesPing>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<TestAllNodesPing>d__.<>1__state = -1;
			<TestAllNodesPing>d__.<>t__builder.Start<FrpNodes.<TestAllNodesPing>d__5>(ref <TestAllNodesPing>d__);
			return <TestAllNodesPing>d__.<>t__builder.Task;
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x0014397F File Offset: 0x00141B7F
		public static string[] GetNodeDisplayNames()
		{
			return (from n in FrpNodes.GetAvailableNodes()
			select n.ToString()).ToArray<string>();
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x001439B0 File Offset: 0x00141BB0
		public static FrpNode GetNodeByDisplayName(string displayName)
		{
			return FrpNodes.GetAvailableNodes().FirstOrDefault((FrpNode n) => n.ToString() == displayName);
		}

		// Token: 0x0400197F RID: 6527
		public static readonly FrpNode[] TestNodes = new FrpNode[]
		{
			new FrpNode("测试节点1", "110.41.78.61", 47329, "华北", "test_token_1"),
			new FrpNode("测试节点2", "frp2.example.com", 7000, "华东", "test_token_2"),
			new FrpNode("测试节点3", "frp3.example.com", 7000, "华南", "test_token_3"),
			new FrpNode("本地测试", "127.0.0.1", 7000, "本地", "local_test")
		};
	}
}
