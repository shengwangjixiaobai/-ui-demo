
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        try { Console.CursorVisible = false; } catch { }
        try { Console.Clear(); } catch { }

        //启动时 Push 第一个面板
        UIMgr.Instance.Push<LoginPanel>();

        //主循环 = 渲染 + 输入 + 等待
        while (UIMgr.Instance.IsRunning)
        {
            UIMgr.Instance.Render();

            // 处理所有等待的按键
            try
            {
                while (!Console.IsInputRedirected && Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (!UIMgr.Instance.HandleKey(key))
                    {
                        // 面板没处理的按键可以在这里做全局处理
                        if (key.Key == ConsoleKey.Escape && UIMgr.Instance.PanelCount <= 1)
                            UIMgr.Instance.Quit();
                    }
                }
            }
            catch { }

            Thread.Sleep(50); // ~20 FPS
        }

        try { Console.CursorVisible = true; } catch { }
        try { Console.Clear(); } catch { }
        Console.WriteLine("UI Demo 已退出。");
    }
}