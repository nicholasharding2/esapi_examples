using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using VMS.TPS.Common.Model.API;
using VMS.TPS.Common.Model.Types;
using System.Diagnostics;

[assembly: AssemblyVersion("1.0.0.1")]

namespace VMS.TPS
{
    public class Script
    {
        public Script()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Execute(ScriptContext context /*, System.Windows.Window window, ScriptEnvironment environment*/)
        {
            // This is an example script to show a few of the capabilities (and more of the limitations) of the single file ESAPI plug in

            // advantage one - it is just a .cs file so very portable!

            // The following are just some variables to turn the examples on and off as required.
            bool example1 = false;
            bool example2 = false;
            bool example3 = true;

            // can access the patient etc. directly from context
            // NB you can't not have a patient open
            Patient patient = context.Patient;
            string patientId = patient.Id;
            

            // Example 1 : accessing simple demographics from context and return via a message box
            if (example1)
            {
                

                // note you can causes problems if you don't handle errors well for example if you don't have a structure set loaded
                StructureSet structureSet = context.StructureSet;
                try
                {
                    string structureSetId = structureSet.Id;
                    string message = string.Format("Patient Id {0} has Structure Set ID {1}", patientId, structureSetId);
                    //string message = $"Patient ID {patientId} has Structure Set ID {structureSetId}";
                    MessageBox.Show(message);
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                }

                
            }

            // limitation 1: if you make any changes to your code you have to exit Eclipse before building

            // limitation 2 : if you have WARNINGS in your build, Eclipse will not run the code
            // string dummy_variable = "I am never used again and so I make a warning.";

            // limitation 3: no automation

            // in all honesty, single file plug ins are fairly limited in what they can do.

            // however there are some good litle things you can do in single file plug ins

            if (example2)
            {
                // MessageBox.Show("Example 2");
                // for example you could start a browser that connects to some indpendent MU software
                string url_string = "https://<insert address here>/";
                System.Diagnostics.Process.Start(url_string);
            }

            if (example3)
            {
                // MessageBox.Show("Example 3");
                // open a python exe (or an ESAPI exe) that does something
                // use the ESAPI script to get some useful data first
                Course course = context.Course;
                string courseId = course.Id;
                PlanSetup planSetup = context.PlanSetup;
                string planId = planSetup.Id;
                // make a string which will passed in as command line arguments
                string cmdArgs = string.Format("\"{0};{1};{2}\"",
                    patientId,
                    courseId,
                    planId);

                // in this example we are just going to hard code a path (not necessarily best practice)
                string appPath = @"\\xxx.xx.xxx.xxx\<insert path here>\dummy_app.exe";
                Process.Start(appPath, cmdArgs);

            }




        }
    }
}
