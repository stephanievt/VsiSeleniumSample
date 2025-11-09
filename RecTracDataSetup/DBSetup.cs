using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Threading;
using RecTracAutoHelpers;

namespace RecTracDataSetup
{
    public class DBSetup
    {
        /*Private members*/
        private static string SolutionPath;
        private static string ProjectName;

        private static string ProgressPath;
        private static string DatabasePath;
        private static string IDsPath;
        private static string StartupPF;
        private static string StartupPFContent;
        private static string InitialDatabase;
        private static string CleanupFiles;
        private static string AllTables;
        private static string TestSetup;
        private static string TestData;
        private static string OutputFile;

        private static string LoadProcedure;
        private static string LoadWithProdictProcedure;
        private static string DumpForExtractProcedure;
        private static string DumpForInitialProcedure;
        private static string CleanupProcedure;
        private static string ExtractTablesNameProcedure;
        private static string ExtractIDsProcedure;
        private static string RestoreProcedure;
        private static string ListTablesNameProcedure;
        private static string UpdateDynamicParametersProcedure;

        private static bool TryAnotherExecution;

        public DBSetup(string solutionPath, string projectName, string progressPath, string databasePath) 
        {
            SolutionPath = solutionPath;
            ProjectName = projectName;
            ProgressPath = progressPath;
            DatabasePath = databasePath;

            IDsPath = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\Database\\IDs";
            StartupPF = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\Startup.pf";
            InitialDatabase = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\Database";
            CleanupFiles = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\RemoveTestData\\Cleanup-TEMP";
            AllTables = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\AllTables.txt";
            TestSetup = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\TestSetup";
            TestData = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\TestData";
            OutputFile = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\Log.txt";

            LoadProcedure = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\LoadTestData\\LoadDatabase.p";
            LoadWithProdictProcedure = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\LoadTestData\\LoadWithProdict.p";
            DumpForExtractProcedure = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\ExtractTestSetup\\DumpDatabase.p";
            DumpForInitialProcedure = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\InitDB\\DumpInitDatabase.p";
            CleanupProcedure = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\RemoveTestData\\CleanupDatabase.p";
            ExtractTablesNameProcedure = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\InitDB\\ExtractAllTablesName.p";
            ExtractIDsProcedure = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\InitDB\\ExtractIDs.p";
            RestoreProcedure = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\RestoreDatabase\\Restore.p";
            ListTablesNameProcedure = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\InitDB\\ListTables.p";
            UpdateDynamicParametersProcedure = SolutionPath + "\\" + ProjectName + "\\DatabaseSetup\\InitDB\\UpdateDynamicParameters.p";

            StartupPFContent = "-db " + DatabasePath + " -U \"rectrac@vsi\" -P \"This0Password1Should2Never3Leave4VSI5Dev!\"";

            TryAnotherExecution = true;
        }


        public void RunBasicLoadTestData()
        {
            string Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + LoadProcedure
                             + " -param " + TestSetup + "," + OutputFile;

            File.WriteAllText(StartupPF, StartupPFContent);

            ExecuteCommand(Command,GenericConstantHelper.DbSetupExecuteTimeout);
            if (File.Exists(OutputFile))
            {
                string[] output = File.ReadAllLines(OutputFile);
                try
                {
                    if (output[output.Length - 1].Contains("ERROR"))
                    {
                        string message = "Error from \"" + LoadProcedure.Split('\\').Last() + "\" :" + output[0];
                        throw new ArgumentException(message);
                    }
                }
                catch (ArgumentException)
                {
                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                    throw;
                }

                File.Delete(OutputFile);

                Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + LoadWithProdictProcedure
                          + " -param " + TestSetup + "," + OutputFile;

                ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

                output = File.ReadAllLines(OutputFile);
                try
                {
                    if (output[output.Length - 1].Contains("ERROR"))
                    {
                        string message = "Error from \"" + LoadWithProdictProcedure.Split('\\').Last() + "\" :" + output[0];
                        throw new ArgumentException(message);
                    }
                }
                catch (ArgumentException)
                {
                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                    throw;
                }

                File.Delete(OutputFile);
                File.Delete(StartupPF);
            }
            else
            {
                throw new ApplicationException("Database is stopped");
            }
        }

        public void RunRestore(string Tables)
        {
            File.WriteAllText(StartupPF, StartupPFContent);

            string TablesToIgnore = "\"" + Tables + "\"";
            // Let this empty for a full restore,
            // but for example if we exclude table VSIFieldParam, the running time will decrease from 2 minutes to 30 seconds 
            // I implemented the procedure in this way to can be used also in other scopes

            string Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + RestoreProcedure
                + " -param " + AllTables + "," + InitialDatabase + "," + TablesToIgnore + "," + OutputFile;

            ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

            if (File.Exists(OutputFile))
            {
                string[] output = File.ReadAllLines(OutputFile);
                try
                {
                    if (output[output.Length - 1].Contains("ERROR"))
                    {
                        string message = "Error from \"" + RestoreProcedure.Split('\\').Last() + "\" :" + output[0];
                        throw new ArgumentException(message);
                    }
                }
                catch (ArgumentException)
                {
                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                    throw;
                }

                Thread.Sleep(GenericConstantHelper.MediumTimeout);
                Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + UpdateDynamicParametersProcedure
                           + " -param " + OutputFile;
                ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

                output = File.ReadAllLines(OutputFile);
                try
                {
                    if (output[output.Length - 1].Contains("ERROR"))
                    {
                        string message = "Error from \"" + UpdateDynamicParametersProcedure.Split('\\').Last() + "\" :" + output[0];
                        throw new ArgumentException(message);
                    }
                }
                catch (ArgumentException)
                {
                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                    throw;
                }

                File.Delete(OutputFile);
                File.Delete(StartupPF);
            }
            else
            {
                throw new ApplicationException("The database is stopped.");
            }

        }

        public void RunLoadTestData(string file)
        {
            // Adding a remove test data before. It is not entirely clear to me how a session could still be active from a previous test.
            // But remove test data will handle that
            RunRemoveTestData();
            string LoadFiles = TestData + "\\" + file;
            if (Directory.Exists(LoadFiles)) 
            {
                File.WriteAllText(StartupPF, StartupPFContent);
                string Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + LoadWithProdictProcedure
                      + " -param " + LoadFiles + "," + OutputFile;

                ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

                if (File.Exists(OutputFile))
                {
                    string[] output = File.ReadAllLines(OutputFile);
                    try
                    {
                        if (output[output.Length - 1].Contains("ERROR"))
                        {
                            string message = "Error from \"" + LoadWithProdictProcedure.Split('\\').Last() + "\" :" + output[0];
                            throw new ArgumentException(message);
                        }
                    }
                    catch (ArgumentException)
                    {
                        File.Delete(OutputFile);
                        File.Delete(StartupPF);
                        throw;
                    }

                    File.Delete(OutputFile);

                    Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + LoadProcedure
                          + " -param " + LoadFiles + "," + OutputFile;

                    ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

                    output = File.ReadAllLines(OutputFile);
                    try
                    {
                        if (output[output.Length - 1].Contains("ERROR"))
                        {
                            string message = "Error from \"" + LoadProcedure.Split('\\').Last() + "\" :" + output[0];
                            throw new ArgumentException(message);
                        }
                    }
                    catch (ArgumentException)
                    {
                        File.Delete(OutputFile);
                        File.Delete(StartupPF);
                        throw;
                    }

                    Thread.Sleep(GenericConstantHelper.MediumTimeout);
                    Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + UpdateDynamicParametersProcedure
                               + " -param " + OutputFile;
                    ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

                    output = File.ReadAllLines(OutputFile);
                    try
                    {
                        if (output[output.Length - 1].Contains("ERROR"))
                        {
                            string message = "Error from \"" + UpdateDynamicParametersProcedure.Split('\\').Last() + "\" :" + output[0];
                            throw new ArgumentException(message);
                        }
                    }
                    catch (ArgumentException)
                    {
                        File.Delete(OutputFile);
                        File.Delete(StartupPF);
                        throw;
                    }

                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                }
                else
                {
                    throw new ApplicationException("The database is stopped.");
                }
            }
            else
            {
                throw new ApplicationException("Destination for test data (folder) do not exist.");

            }
        }

        public void RunRemoveTestData()
        {
            string TablesPath = CleanupFiles + "\\Tables.txt";

            File.WriteAllText(StartupPF, StartupPFContent);
            DirectoryInfo DirCleanup = Directory.CreateDirectory(CleanupFiles);

            string Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + ExtractIDsProcedure
                             + " -param " + CleanupFiles + "," + AllTables + "," + OutputFile;
            ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

            if (File.Exists(OutputFile))
            {
                string[] output = File.ReadAllLines(OutputFile);
                try
                {
                    if (output[output.Length - 1].Contains("ERROR"))
                    {
                        string message = "Error from \"" + ExtractIDsProcedure.Split('\\').Last() + "\" :" + output[0];
                        throw new ArgumentException(message);
                    }
                }
                catch (ArgumentException)
                {
                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                    EmptyFolder(CleanupFiles);
                    DirCleanup.Delete();
                    throw;
                }

                File.Delete(OutputFile);

                FilterIDs(CleanupFiles, IDsPath, TablesPath);
                Thread.Sleep(GenericConstantHelper.MediumTimeout);
                Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + CleanupProcedure
                           + " -param " + CleanupFiles + "," + TablesPath + "," + OutputFile;

                try
                {
                    ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);
                }
                catch (Exception e) // RETRY ON FAIL
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine(e.StackTrace);
                    ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);
                }

                Thread.Sleep(GenericConstantHelper.MediumTimeout);
                Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + UpdateDynamicParametersProcedure
                           + " -param " + OutputFile;
                ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

                output = File.ReadAllLines(OutputFile);
                try
                {
                    if (output[output.Length - 1].Contains("ERROR"))
                    {
                        string message = "Error from \"" + UpdateDynamicParametersProcedure.Split('\\').Last() + "\" :" + output[0];
                        throw new ArgumentException(message);
                    }
                }
                catch (ArgumentException)
                {
                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                    EmptyFolder(CleanupFiles);
                    DirCleanup.Delete();
                    throw;
                }

                File.Delete(StartupPF);
                EmptyFolder(CleanupFiles);
                DirCleanup.Delete();

                File.Delete(OutputFile);
            }
            else
            {
                throw new ApplicationException("The database is stopped.");
            }
        }

        public void RunExtractTestSetup()
        {
            string TablesPath = TestSetup + "\\Tables.txt";
            File.WriteAllText(StartupPF, StartupPFContent);

            if (Directory.Exists(TestSetup))
            {
                EmptyFolder(TestSetup);
            }
            else
            {
                Directory.CreateDirectory(TestSetup);
            }
            string Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + DumpForExtractProcedure
                              + " -param " + TestSetup + "," + AllTables + "," + OutputFile;

            ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

            if (File.Exists(OutputFile))
            {
                string[] output = File.ReadAllLines(OutputFile);
                try
                {
                    if (output[output.Length - 1].Contains("ERROR"))
                    {
                        string message = "Error from \"" + DumpForExtractProcedure.Split('\\').Last() + "\" :" + output[0];
                        throw new ArgumentException(message);
                    }
                }
                catch (ArgumentException)
                {
                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                    throw;
                }

                File.Delete(OutputFile);
                File.Delete(StartupPF);

                FilterFiles(TestSetup, InitialDatabase, TablesPath, extract: true);
            }
            else
            {
                throw new ApplicationException("The database is stopped.");
            }
        }

        public void RunInitializationDatabaseFiles()
        {
            File.WriteAllText(StartupPF, StartupPFContent);

            string Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + ExtractTablesNameProcedure
                       + " -param " + AllTables + "," + ListTablesNameProcedure + "," + OutputFile;

            ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);
            if (File.Exists(OutputFile))
            {
                string[] output = File.ReadAllLines(OutputFile);
                try
                {
                    if (output[output.Length - 1].Contains("ERROR"))
                    {
                        string message = "Error from \"" + ExtractTablesNameProcedure.Split('\\').Last() + "\" :" + output[0];
                        throw new ArgumentException(message);
                    }
                }
                catch (ArgumentException)
                {
                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                    throw;
                }

                File.Delete(OutputFile);

                EmptyFolder(InitialDatabase);
                Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + DumpForInitialProcedure
                                 + " -param " + InitialDatabase + "," + AllTables + "," + OutputFile;

                ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

                output = File.ReadAllLines(OutputFile);
                try
                {
                    if (output[output.Length - 1].Contains("ERROR"))
                    {
                        string message = "Error from \"" + DumpForInitialProcedure.Split('\\').Last() + "\" :" + output[0];
                        throw new ArgumentException(message);
                    }
                }
                catch (ArgumentException)
                {
                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                    throw;
                }

                File.Delete(OutputFile);

                if (Directory.Exists(IDsPath))
                {
                    EmptyFolder(IDsPath);
                }
                else
                {
                    Directory.CreateDirectory(IDsPath);
                }
                Command = "START /MIN /WAIT " + ProgressPath + " -pf " + StartupPF + " -bpro " + ExtractIDsProcedure
                        + " -param " + IDsPath + "," + AllTables + "," + OutputFile;
                ExecuteCommand(Command, GenericConstantHelper.DbSetupExecuteTimeout);

                output = File.ReadAllLines(OutputFile);
                try
                {
                    if (output[output.Length - 1].Contains("ERROR"))
                    {
                        string message = "Error from \"" + ExtractIDsProcedure.Split('\\').Last() + "\" :" + output[0];
                        throw new ArgumentException(message);
                    }
                }
                catch (ArgumentException)
                {
                    File.Delete(OutputFile);
                    File.Delete(StartupPF);
                    throw;
                }

                File.Delete(OutputFile);
                File.Delete(StartupPF);
            }
            else
            {
                throw new ApplicationException("The database is stopped.");
            }
        }

        /*Private Functions*/

        private static void ExecuteCommand(string command, int avgTime)
        {
            ProcessStartInfo processInfo;
            Process process;
            processInfo = new ProcessStartInfo("cmd.exe", "/c " + command);
            processInfo.CreateNoWindow = true;
            processInfo.UseShellExecute = false;
            process = Process.Start(processInfo);
            if (!ManageProceess(process, avgTime))
            {
                if (TryAnotherExecution)
                {
                    TryAnotherExecution = false;
                    ExecuteCommand(command, avgTime);
                    return;
                }
                else 
                    throw new ApplicationException("An error occured with prevents execution of command.");
            }
            try
            {
                process.Close();
            }
            catch (ArgumentException)
            {
                // Process already exited.
            }
        }

        private static bool ManageProceess(Process p, int avgTime)
        {   //wait 'avgTime' milliseconds for process p to exit
            //if the process p doesn't exit and no action performed in 'avgTime' milliseconds for 3 times in a row, then it means that the process crashed (or idle) and must be killed
            bool exit = false; int count = 0;
            while (count < 3 && !exit)
            {
                TimeSpan begin_cpu_time = p.TotalProcessorTime;
                exit = p.WaitForExit(avgTime);
                if (!exit)
                {
                    p.Refresh();
                    TimeSpan end_cpu_time = p.TotalProcessorTime;
                    if (end_cpu_time - begin_cpu_time < TimeSpan.FromMilliseconds(10))
                        //The process is idle 'count' times in a row!
                        count++;    
                    else count = 0;
                }
            }
            if (count == 3) KillProcessAndChildrens(p.Id);
            p.Close();
            return exit;
        }

        private static void KillProcessAndChildrens(int pid)
        {
            ManagementObjectSearcher processSearcher = new ManagementObjectSearcher("Select * From Win32_Process Where ParentProcessID=" + pid);
            ManagementObjectCollection processCollection = processSearcher.Get();
            try
            {
                Process proc = Process.GetProcessById(pid);
                if (!proc.HasExited) proc.Kill();
            }
            catch (ArgumentException)
            {
                // Process already exited.
            }

            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            // no idea why Lavinia did this...
            if (processCollection != null)
            {
                foreach (var o in processCollection)
                {
                    var mo = (ManagementObject) o;
                    KillProcessAndChildrens(Convert.ToInt32(mo["ProcessID"])); //kill child processes(also kills childrens of childrens etc.)
                }
            }
        }

        private static void FilterFiles(string PathDump, string PathInit, string TablesPath, bool extract)
        {
            string[] InitFiles = Directory.GetFiles(PathInit, "*.d");
            string[] DumpFiles = Directory.GetFiles(PathDump, "*.d");
            string[] blbFilesDump = Directory.GetFiles(PathDump, "*.blb");
            List<string> exc = new List<string>();

            int index;
            string[] path;
            string fileName;
            List<string> TablesList = new List<string>();
            List<string> TablesListWithBlb = new List<string>();
            for (int i = 0; i < DumpFiles.Length; i++)
            {
                path = DumpFiles[i].Split('\\');
                fileName = path.Last();
                if (InitFiles.Contains(PathInit + "\\" + fileName))
                {
                    index = Array.IndexOf(InitFiles, PathInit + "\\" + fileName);
                    string[] excepts = new string[] { };
                    if (!KeepDifferences(InitFiles[index], DumpFiles[i], out excepts))
                    {
                        File.Delete(DumpFiles[i]);
                    }
                    else
                    {
                        if (excepts.Length > 0)
                        {
                            TablesListWithBlb.Add(Path.GetFileNameWithoutExtension(DumpFiles[i]));
                            for (int a = 0; a < excepts.Length; a++)
                                exc.Add(excepts[a]);
                        }
                        else
                            TablesList.Add(Path.GetFileNameWithoutExtension(DumpFiles[i]));

                    }
                }
            }
            if (TablesList.Count > 0 || TablesListWithBlb.Count > 0)
            {
                if (extract)
                {
                    //The ExcecptTables list contains the particular tables to be loaded with the LoadWithProdict.p procedure instead of LoadDatabase.p, even if they do not load .blb files
                    string[] ExceptTables = { "Raw1ac", "Raw3uc" }; 
                    foreach (var Table in ExceptTables)
                    {
                        if (TablesList.Contains(Table))
                        {
                            TablesListWithBlb.Add(Table);
                            TablesList.RemoveAt(TablesList.IndexOf(Table));
                        }
                    }

                    string[] Tables = new string[TablesList.Count + 1];
                    Tables[0] = Today();
                    for (int i = 1; i < Tables.Length; i++)
                    {
                        Tables[i] = TablesList[i - 1];
                    }
                    string TablesWithBlbPath = TestSetup + "\\TablesWithBlb.txt";
                    File.WriteAllLines(TablesWithBlbPath, TablesListWithBlb.ToArray());
                    File.WriteAllLines(TablesPath, Tables);
                }
                else
                {
                    string[] Tables = new string[TablesList.Count + TablesListWithBlb.Count];
                    for (int i = 0; i < TablesList.Count; i++)
                    {
                        Tables[i] = TablesList[i];
                    }
                    for (int i = 0; i < TablesListWithBlb.Count; i++)
                    {
                        Tables[TablesList.Count + i] = TablesListWithBlb[i];
                    }
                    File.WriteAllLines(TablesPath, Tables);
                }
            }
            DeleteBlbFiles(blbFilesDump, exc.ToArray());
        }

        private static string Today()
        {
            string date = "";

            date += (DateTime.Today.Month).ToString() + "/";
            date += (DateTime.Today.Day).ToString() + "/";
            date += (DateTime.Today.Year).ToString();

            return date;
        }

        private static void FilterIDs(string newFile, string initFile, string TablesPath)
        {
            string[] InitFiles = Directory.GetFiles(initFile, "*.txt");
            string[] NewFiles = Directory.GetFiles(newFile, "*.txt");
            List<string> TablesList = new List<string>();

            int index;
            string[] path;
            string fileName;
            for (int i = 0; i < NewFiles.Length; i++)
            {
                path = NewFiles[i].Split('\\');
                fileName = path.Last();
                if (InitFiles.Contains(initFile + "\\" + fileName))
                {
                    index = Array.IndexOf(InitFiles, initFile + "\\" + fileName);
                    var NewFileLines = File.ReadLines(NewFiles[i]);
                    var InitFileLines = File.ReadLines(InitFiles[index]);

                    IEnumerable<String> diff = NewFileLines.Except(InitFileLines);
                    IEnumerable<string> enumerable = diff as string[] ?? diff.ToArray();
                    if (enumerable.Count() > 0)
                    {
                        File.WriteAllLines(NewFiles[i], enumerable.ToArray());
                        TablesList.Add(Path.GetFileNameWithoutExtension(NewFiles[i]));
                    }
                    else
                        File.Delete(NewFiles[i]);
                }
            }
            if (TablesList.Count > 0)
            {
                File.WriteAllLines(TablesPath, TablesList.ToArray());
            }
        }

        private static void DeleteBlbFiles(string[] files, string[] except)
        {
            //delete the *.blb files, except for the files we need
            for (int i = 0; i < files.Length; i++)
            {
                string[] path = files[i].Split('\\');
                string fileName = path.Last();
                if (!except.Contains(fileName))
                    File.Delete(files[i]);
            }
        }

        private static bool KeepDifferences(string InitFile, string DumpFile, out string[] excepts)
        {
            string[] File1 = File.ReadAllLines(InitFile);
            string[] File2 = File.ReadAllLines(DumpFile);


            if (File1.Length == File2.Length)
            {
                excepts = new string[] { };
                return false;
            }
            else if (File1.Length > 0 && File2.Length > 0)
            {
                //Remove the last 11 rows from .d file, that we don't need
                for (int k = 1; k < 11; k++)
                {
                    File2 = File2.Where(w => w != File2[File2.Length - 1]).ToArray();
                    File1 = File1.Where(w => w != File1[File1.Length - 1]).ToArray();
                }
                IEnumerable<String> NewFileEnum = File2.Except(File1);
                string[] NewFile = NewFileEnum.ToArray();

                //Ignore fields with *.blb path
                string[] BaseFileWithoutBLB = IgnoreBlbFields(File1, out string[] _);
                string[] NewFileWithoutBLB = IgnoreBlbFields(NewFile, out string[] exc);

                //Compare again ignoring fields with *.blb names
                int i = 0;
                int j = 0;
                while (j < NewFileWithoutBLB.Length)
                {
                    string current = NewFileWithoutBLB[j];
                    if (BaseFileWithoutBLB.Contains(current))
                    {
                        //delete the record
                        NewFile = NewFile.Where(w => w != NewFile[i]).ToArray();
                        //delete the blb file
                        exc = exc.Where(w => w != exc[i]).ToArray();
                    }
                    else i += 1;
                    j += 1;
                }
                if (NewFile.Length > 0)
                {
                    File.WriteAllLines(DumpFile, NewFile);
                    exc = exc.Where(w => w != "").ToArray();
                    excepts = exc.ToArray();
                    return true;
                }
            }
            excepts = new string[] { };
            return false;
        }

        private static string[] IgnoreBlbFields(string[] File, out string[] excepts)
        {
            string[] FileWithoutBLB = new string[File.Length];
            File.CopyTo(FileWithoutBLB, 0);
            List<string> exc = new List<string>();
            for (int k = 0; k < FileWithoutBLB.Length; k++)
            {
                if (FileWithoutBLB[k].Contains(".blb\""))
                {
                    int index = FileWithoutBLB[k].IndexOf(".blb\"");
                    bool find = false;
                    //I start counting from 3 because the index of ".blb" is the index of "." and there is more 3 characters "blb"
                    int count = 3;
                    while (index > 0 && !find)
                    {
                        index = index - 1;
                        count = count + 1;
                        char chr = FileWithoutBLB[k][index];
                        if (chr.Equals((char)34))
                            find = true;
                    }
                    if (find)
                    {
                        string blbfile = FileWithoutBLB[k].Substring(index + 1, count);
                        exc.Add(blbfile);
                        //remove from index + 1 because I want to let the quotes 
                        FileWithoutBLB[k] = FileWithoutBLB[k].Remove(index + 1, count);
                    }
                }
                else exc.Add("");
            }
            excepts = exc.ToArray();
            return FileWithoutBLB;
        }

        private static void EmptyFolder(string Path)
        {
            DirectoryInfo dir = new DirectoryInfo(Path);

            foreach (FileInfo file in dir.GetFiles())
            {
                const int NumberOfRetries = 3;
                const int DelayOnRetry = 1000;

                for (int i = 1; i <= NumberOfRetries; ++i)
                {
                    try
                    {
                        // Do stuff with file

                        file.Delete();
                        break; // When done we can break loop
                    }
                    catch (IOException) when (i <= NumberOfRetries)
                    {
                        // You may check error code to filter some exceptions, not every error
                        // can be recovered.
                        Thread.Sleep(DelayOnRetry);
                    }
                }
            }
            foreach (DirectoryInfo d in dir.GetDirectories())
            {
                const int NumberOfRetries = 3;
                const int DelayOnRetry = 1000;

                for (int i = 1; i <= NumberOfRetries; ++i)
                {
                    try
                    {
                        // Do stuff with file


                        d.Delete(true);
                        break; // When done we can break loop
                    }
                    catch (IOException) when (i <= NumberOfRetries)
                    {
                        // You may check error code to filter some exceptions, not every error
                        // can be recovered.
                        Thread.Sleep(DelayOnRetry);
                    }
                }
            }
        }

    }
}
