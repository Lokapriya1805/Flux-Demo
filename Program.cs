using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.Core.WindowsAPI;
using FlaUI.UIA3;
using NUnit.Framework;
using System;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;

namespace Flux {

    [TestFixture]
    public class FluxTests {
        public static readonly string WorkDir = Path.GetFullPath (Path.Combine (Path.GetDirectoryName 
            (Assembly.GetExecutingAssembly ().Location)!, @"..\..\.."));

        public static readonly string PartsDir = Path.Combine (WorkDir, "Parts");

        [Test]
        public void Open_NewJobDialog () {
            // 1. Open Flux
            var app = Application.Launch(@"C:\Program Files\Metamation\Flux\Bin\Flux.exe");
            var mainWindow = app.GetMainWindow (new UIA3Automation ());

            // 2. Click New job
            mainWindow?.FindFirstChild (a => a.ByAutomationId("CmdBar"))?.FindFirstChild (a => a.ByName ("new job"))?.Click ();
            var newjobdialog = mainWindow?.FindFirstChild (a => a.ByName ("NewJobDlg"));

            // 3. Checks Newjob dialog is opened or not
            Assert.IsNotNull (newjobdialog, "New job dialog is not found");
            Thread.Sleep (300);
            Keyboard.Type (VirtualKeyShort.ESC); // close the job dialog
            Wait.UntilInputIsProcessed (TimeSpan.FromMilliseconds (100));
            app.Close ();
        }

        [Test]
        public void Part_workflow () {
            // 1. Open Flux Application
            var app = Application.Launch (@"C:\Program Files\Metamation\Flux\Bin\Flux.exe");
            var mainWindow = app.GetMainWindow (new UIA3Automation ());

            // 2. Load the Part
            Keyboard.Type (VirtualKeyShort.KEY_O);
            Thread.Sleep (500);
            var btn = mainWindow?.FindFirstChild (a => a.ByName ("Open"))?.FindFirstDescendant (a => a.ByClassName ("Edit")).AsTextBox ();
            Wait.UntilResponsive (mainWindow!, TimeSpan.FromSeconds (1));
            btn?.Text = Path.Combine (PartsDir, "Test1.fx");
            Keyboard.Type (VirtualKeyShort.ENTER);

            // 3. Perform Laser tooling, Nesting and Generate NC
            Keyboard.Type (VirtualKeyShort.KEY_L); // laser tooling
            Thread.Sleep (500);
            Keyboard.Type (VirtualKeyShort.KEY_N); // nesting
            Keyboard.Type (VirtualKeyShort.KEY_C); // create NC

            // 4. Check whether NC code and Report are generated
            string ncFilePath = @"C:\ProgramData\Metamation\Flux\Output\Code\Test1.LST";
            string ncReport = @"C:\Flux\Output\Report\130167\Test1.html";
            Assert.IsTrue (File.Exists (ncFilePath), $"NC‑Code not found at {ncFilePath}");
            Assert.IsTrue (File.Exists (ncReport), $"NC report file not found at {ncReport}");
            Wait.UntilInputIsProcessed (TimeSpan.FromSeconds (1));
            app.Close ();
        }

        [Test]
        public void Job_workflow () {
            // 1. Open Flux Application
            var app = Application.Launch (@"C:\Program Files\Metamation\Flux\Bin\Flux.exe");
            var mainWindow = app.GetMainWindow (new UIA3Automation ());
            Thread.Sleep (300);

            // 2. Load the job file
            Keyboard.Type (VirtualKeyShort.KEY_O);
            Thread.Sleep (500);
            var btn = mainWindow?.FindFirstChild (a => a.ByName ("Open"))?.FindFirstDescendant (a => a.ByClassName ("Edit")).AsTextBox ();
            Wait.UntilResponsive (mainWindow!, TimeSpan.FromSeconds (1));
            btn?.Text = Path.Combine (PartsDir, "Add.fxjob");
            Keyboard.Type (VirtualKeyShort.ENTER);
            Thread.Sleep (1000);

            // 3. Generate layouts
            /*var jobWin = mainWindow?.FindFirstChild (a => a.ByAutomationId ("NewJobWindow"));
            jobWin?.FindFirstDescendant (a => a.ByName ("layouts"))?.Click ();*/
            //GenerateLayouts (mainWindow!);
            Keyboard.Type (VirtualKeyShort.KEY_P);
            Keyboard.Type (VirtualKeyShort.KEY_L);
            Wait.UntilInputIsProcessed (TimeSpan.FromSeconds (15));
            mainWindow?.FindFirstChild (a => a.ByAutomationId ("NewJobWindow"))?.FindFirstDescendant (a => a.ByName ("Create N_C"))?.Click ();

            // 4. Check whether NC code and Report are generated
            string[] ncFilePaths ={@"C:\ProgramData\Metamation\Flux\Output\Code\Add_1.LST",
                @"C:\ProgramData\Metamation\Flux\Output\Code\Add_2.LST"};

            foreach (string ncFilePath in ncFilePaths) {
                Assert.IsTrue (File.Exists (ncFilePath), $"NC‑Code not found at {ncFilePath}");
            }

            string ncReport = @"C:\Flux\Output\Report\130166\Add.html";
            Assert.IsTrue (File.Exists (ncReport), $"NC report file not found at {ncReport}");
            Wait.UntilInputIsProcessed (TimeSpan.FromSeconds (1));
            app.Close();
        }

        public static void Main (string[] args) {
            var tests = new FluxTests ();
            if (args.Length > 0) {
                switch (args[0]) {
                    case "1":
                        tests.Open_NewJobDialog ();
                        break;
                    case "2":
                        tests.Part_workflow ();
                        break;
                    case "3":
                        tests.Job_workflow ();
                        break;
                    default:
                        Console.WriteLine ("Unknown test number");
                        break;
                }
            }
        }
        /*public static void GenerateLayouts (AutomationElement mainWindow) {
            Keyboard.Type (VirtualKeyShort.KEY_L);
            Thread.Sleep (1000);
            WaitForStopToFinish (mainWindow!);
        }*/
        //internal static void WaitWhileTrue (Func<bool> checkMethod, int wait = 10) => Retry.WhileTrue (checkMethod, TimeSpan.FromSeconds (wait), TimeSpan.FromSeconds (0.1));

         /*static void WaitForStopToFinish (AutomationElement mainWindow, int delay = 15) {
            var stopBtn = mainWindow.FindFirstDescendant (c => c.ByName ("Stop"));
            if (stopBtn != null) WaitWhileTrue (() => stopBtn != null, delay);*/
        }
    }






