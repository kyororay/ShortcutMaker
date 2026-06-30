
using System;
using System.IO;
using System.Text;
using IniParser;
using IniParser.Model;

namespace FolderCustomizer
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length == 0)
                return;

            try
            {
                var directories = Directory.EnumerateDirectories(args[0], "*", SearchOption.AllDirectories);

                foreach (var directory in directories)
                {
                    Console.WriteLine(directory);

                    string ini_path = directory + "\\desktop.ini";
                    var parser = new FileIniDataParser();
                    IniData ini;

                    //desktop.iniの読み込み
                    if (!File.Exists(ini_path))
                        continue;

                    using (var sr = new StreamReader(ini_path, Encoding.GetEncoding("Shift_JIS")))
                    {
                        ini = parser.ReadData(sr);
                    }
                    ini.SectionKeySeparator = ',';
                    if (!ini.TryGetKey(".ShellClassInfo,InfoTip", out string comment))
                        continue;
                    if (string.IsNullOrWhiteSpace(comment))
                        continue;
                    Console.WriteLine("comment : {0}", comment);

                    var shortcut_path = args[0] + "\\shortcut";
                    if (!Directory.Exists(shortcut_path))
                        Directory.CreateDirectory(shortcut_path);

                    //ショートカットを作成
                    Type t = Type.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8"));
                    dynamic shell = Activator.CreateInstance(t);
                    var shortcut = shell.CreateShortcut(shortcut_path + "\\" + Path.GetFileName(directory) + ".lnk");
                    shortcut.TargetPath = directory;
                    shortcut.IconLocation = directory + ",0";
                    shortcut.Description = comment;

                    shortcut.Save();
                    System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shortcut);
                    System.Runtime.InteropServices.Marshal.FinalReleaseComObject(shell);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("<---------- Error message ---------->");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }

            Console.Write("\nPress <Enter> to exit... ");
            while (Console.ReadKey().Key != ConsoleKey.Enter) { }
        }
    }
}
