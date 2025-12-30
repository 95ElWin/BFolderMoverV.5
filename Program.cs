using System;
using System.IO;
using System.Diagnostics;
using System.Linq;

namespace ClientServerWatcher
{
    internal class Program
    {
        static string basePath = @"C:\Abak";
        static string loadsPath = Path.Combine(basePath, "Loads");
        static string mainClientServerPath = Path.Combine(basePath, "ClientServer");

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("ClientServer monitor işə düşdü...\n");

            try
            {
                bool processed = CheckAndProcess();
                Console.WriteLine(processed
                    ? "✅ ClientServer prosesi baş verdi."
                    : "ℹ Heç bir yeni ClientServer tapılmadı.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xəta baş verdi: " + ex.Message);
            }

            Console.WriteLine("Proses tamamlandı. Program bağlanır...");
        }

        static bool CheckAndProcess()
        {
            string incomingClientServer = Path.Combine(loadsPath, "ClientServer");

            if (Directory.Exists(incomingClientServer))
            {
                Console.WriteLine("\n✨ Yeni ClientServer tapıldı! Proseslər başlayır...");

                // Yalnız ClientServer içindəki exe-ləri bağla
                if (!CloseProcessesInSpecificFolder(mainClientServerPath))
                {
                    Console.WriteLine("⚠ Köhnə ClientServer içindəki proqramlar bağlanmadı, proses dayandırıldı.");
                    return false;
                }

                // Köhnə ClientServer varsa → tarixlə adlandır və Loads qovluğuna köçür
                if (Directory.Exists(mainClientServerPath))
                {
                    string newName = "ClientServer_" + DateTime.Now.ToString("dd.MM.yyyy_HH.mm.ss");
                    string newPath = Path.Combine(loadsPath, newName);
                    Directory.Move(mainClientServerPath, newPath);
                    Console.WriteLine($"Köhnə ClientServer tarixlə adlandırıldı və Loads qovluğuna köçürüldü: {newName}");
                }

                // Yeni ClientServer → əsas qovluğa köçür
                Directory.Move(incomingClientServer, mainClientServerPath);
                Console.WriteLine("Yeni ClientServer Abak qovluğuna əlavə edildi.");

                // Yalnız ServerQebul.exe işə sal
                string serverExe = Path.Combine(mainClientServerPath, "ServerQebul.exe");

                if (File.Exists(serverExe))
                {
                    Process.Start(serverExe);
                    Console.WriteLine("✅ ServerQebul.exe işə salındı!");
                }
                else
                {
                    Console.WriteLine("⚠ ServerQebul.exe tapılmadı!");
                }

                return true;
            }

            return false;
        }

        static bool CloseProcessesInSpecificFolder(string folder)
        {
            if (!Directory.Exists(folder))
                return true;

            var exeFiles = Directory.GetFiles(folder, "*.exe", SearchOption.AllDirectories)
                                    .Select(f => Path.GetFullPath(f).ToLower())
                                    .ToList();

            bool allClosed = true;

            foreach (Process process in Process.GetProcesses())
            {
                try
                {
                    if (process.HasExited) continue;

                    string procPath = "";
                    try
                    {
                        procPath = process.MainModule.FileName.ToLower();
                    }
                    catch
                    {
                        continue; // icazə yoxdur, keçirik
                    }

                    if (!exeFiles.Contains(procPath)) continue;

                    try
                    {
                        process.Kill();
                        process.WaitForExit();
                    }
                    catch
                    {
                        allClosed = false; // bağlanmadı
                    }
                }
                catch { }
            }

            return allClosed;
        }
    }
}
