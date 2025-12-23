using EazFixer.Processors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EazFixer
{
    public static class EazFixerRunner
    {
        public static void Run(
            string inFile,
            string outFile,
            bool keepTypes,
            bool virtFix,
            Action<string>? log = null)
        {
            log ??= Console.WriteLine;

            Flags.InFile = inFile;
            Flags.OutFile = outFile;
            Flags.KeepTypes = keepTypes;
            Flags.VirtFix = virtFix;

            var ctx = new EazContext(
                Flags.InFile ?? throw new Exception("Filepath not defined!"),
                new ProcessorBase[]
                {
                    new StringFixer(),
                    new ResourceResolver(),
                    new AssemblyResolver()
                });

            log("Executing memory patches...");
            StacktracePatcher.Patch();

            log("Initializing modules...");
            foreach (var proc in ctx)
                proc.Initialize(ctx);

            log("Processing...");
            foreach (var proc in ctx.Where(a => a.Initialized))
                proc.Process();

            log("Cleanup...");
            foreach (var proc in ctx.Where(a => a.Processed))
                proc.Cleanup();

            log("");
            log("Applied patches:");
            foreach (var p in ctx)
            {
                if (p.CleanedUp)
                    log($"{p.GetType().Name}: Success");
                else
                    log($"{p.GetType().Name}: Failed ({p.ErrorMessage})");
            }

            log("");
            log("Writing new assembly...");
            ctx.Module.Write(Flags.OutFile);

            log("Done.");
        }
    }
}
