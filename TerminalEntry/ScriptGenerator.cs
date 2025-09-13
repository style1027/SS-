using System;
using System.IO;
using System.Text;

namespace TerminalEntry
{
	// Token: 0x0200000E RID: 14
	internal class ScriptGenerator
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00002356 File Offset: 0x00000556
		private static string NormalizeLineEndings(string text)
		{
			return text.Replace("\r\n", "\n").Replace("\r", "\n");
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000050E8 File Offset: 0x000032E8
		public static void GenerateScripts()
		{
			string scriptFilePath = "下载Linux运行环境install_mono.sh";
			string scriptFilePath2 = "Linux启动TerminalEntry.sh";
			string scriptContent = "\r\n#!/bin/bash\r\n\r\n# 获取系统类型\r\nif [ -f /etc/os-release ]; then\r\n    . /etc/os-release\r\n    OS=$ID\r\nelse\r\n    echo \"无法识别的 Linux 系统。请手动安装 Mono。\"\r\n    exit 1\r\nfi\r\n\r\nread -n 1 -s -r -p \"请确保您正在使用联网的 Linux 系统。按任意键继续…\"\r\necho\r\n\r\ninstall_mono_debian_ubuntu() {\r\n    sudo apt update\r\n    sudo apt install -y ca-certificates gnupg\r\n    sudo gpg --homedir /tmp --no-default-keyring --keyring /usr/share/keyrings/mono-official-archive-keyring.gpg \\\r\n        --keyserver hkp://keyserver.ubuntu.com:80 \\\r\n        --recv-keys 3FA7E0328081BFF6A14DA29AA6A19B38D3D831EF\r\n\r\n    echo \"deb [signed-by=/usr/share/keyrings/mono-official-archive-keyring.gpg] https://download.mono-project.com/repo/ubuntu stable-focal main\" | \\\r\n        sudo tee /etc/apt/sources.list.d/mono-official-stable.list\r\n\r\n    sudo apt update\r\n    sudo apt install -y mono-complete\r\n}\r\n\r\ninstall_mono_fedora() {\r\n    sudo dnf install -y mono-complete || sudo yum install -y mono-complete\r\n}\r\n\r\ninstall_mono_arch() {\r\n    sudo pacman -Sy --noconfirm mono\r\n}\r\n\r\ncase \"$OS\" in\r\n    ubuntu|debian)\r\n        install_mono_debian_ubuntu\r\n        ;;\r\n    fedora|centos|rhel)\r\n        install_mono_fedora\r\n        ;;\r\n    arch)\r\n        install_mono_arch\r\n        ;;\r\n    *)\r\n        echo \"不支持的系统（$OS）。请手动安装 Mono。\"\r\n        exit 1\r\n        ;;\r\nesac\r\n\r\nread -n 1 -s -r -p \"安装完成。按任意键继续…\"\r\necho\r\n\r\n";
			string scriptContent2 = "\r\n#!/bin/bash\r\n\r\n# 获取当前脚本所在目录\r\nDIR=$(realpath \"$(dirname \"$0\")\")\r\necho \"$(basename \"$0\") 在目录: $DIR\"\r\n\r\nread -n 1 -s -r -p \"请确保 Mono 已安装。按任意键继续…\"\r\necho\r\n\r\n# 检查 mono 是否已安装\r\nif ! command -v mono &> /dev/null; then\r\n    echo \"未检测到 mono，请先运行安装脚本或手动安装。\"\r\n    exit 1\r\nfi\r\n\r\n# 启动程序\r\nmono \"$DIR/LinuxTerminalEntry.exe\"\r\n\r\n";
			string scriptFilePath3 = "写入AutorunWorldDirectory.sh";
			string scriptContent3 = "\r\n#!/bin/bash\r\n\r\n# 获取脚本所在目录\r\nDIR=$(realpath \"$(dirname \"$0\")\")\r\n\r\n# 写入内容\r\necho \"app:/Worlds/World\" > \"$DIR/AutorunWorldDirectory.txt\"\r\necho \"已写入 AutorunWorldDirectory.txt 到 $DIR\"\r\n";
			try
			{
				File.WriteAllText(scriptFilePath, ScriptGenerator.NormalizeLineEndings(scriptContent), new UTF8Encoding(false));
				Console.WriteLine("第一个脚本文件已生成: " + scriptFilePath);
				Console.WriteLine("请在 Linux 上运行: chmod +x \"" + scriptFilePath + "\"");
			}
			catch (Exception ex)
			{
				Console.WriteLine("生成第一个脚本文件时出错: " + ex.Message);
			}
			try
			{
				File.WriteAllText(scriptFilePath2, ScriptGenerator.NormalizeLineEndings(scriptContent2), new UTF8Encoding(false));
				Console.WriteLine("第二个脚本文件已生成: " + scriptFilePath2);
				Console.WriteLine("请在 Linux 上运行: chmod +x \"" + scriptFilePath2 + "\"");
			}
			catch (Exception ex2)
			{
				Console.WriteLine("生成第二个脚本文件时出错: " + ex2.Message);
			}
			try
			{
				File.WriteAllText(scriptFilePath3, ScriptGenerator.NormalizeLineEndings(scriptContent3), new UTF8Encoding(false));
				Console.WriteLine("第三个脚本文件已生成: " + scriptFilePath3);
				Console.WriteLine("请在 Linux 上运行: chmod +x \"" + scriptFilePath3 + "\"");
			}
			catch (Exception ex3)
			{
				Console.WriteLine("生成第三个脚本文件时出错: " + ex3.Message);
			}
		}
	}
}
