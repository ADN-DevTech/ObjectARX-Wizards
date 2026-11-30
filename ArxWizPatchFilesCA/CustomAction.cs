using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Deployment.WindowsInstaller;
using System.IO;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;

//Custom Action changed by Madhukar Moogala ADN Devtech

namespace ArxWizPatchFiles
{

    public class CustomActions
    {

        /// <summary>
        /// The Objective of this custom action is, we will replace [TARGETDIRECTORY] which is retrieved at time of Installation session in to
        /// several *.vsz file.
        /// We will not replace Wizversion, as every year MSVS comes with some new directory change, fix the [WIZVERSION] on several *.vsz files is becoming complex.
        /// We will change the WIZVERSION to hardcode value start copying.
        /// </summary>
        /// <param name="session"></param>
        /// <returns></returns>
        [CustomAction]
        public static ActionResult PatchVSFiles(Session session)
        {
#if DEBUG
            System.Diagnostics.Debugger.Launch();
#endif
            session.Log("Begin PatchVSFiles");
            string TARGETDIR = session["TARGETDIR"];
            //This gives us the right folder where the wizard files are sitting.
            string vcFolder = session["D_VS2022VCFOLDER"];

            char[] delimiterChars = { ' ', ',', ';', ':', '\t' };

            //ArxAppWiz;ArxAppWiz18_2;ArxAtlWizComWrapper;ArxAtlWizDynProp;ArxWizCustomObject;ArxWizJig;ArxWizMFCSupport;ArxWizNETWrapper;ArxWizReactors
            string pArxWizList = session["ArxWizList"];
            session.Log(" >> PatchVSFiles: ArxWizList = " + pArxWizList);

            string[] ArxWizList = pArxWizList.Split(delimiterChars);
            List<string> lArxWizList = ArxWizList.ToList();

            session.Log(" >> PatchVSFiles:   Processing = " + vcFolder);
            DirectoryInfo di = new DirectoryInfo(vcFolder);
            FileInfo[] files = di.GetFiles("*.vsz", SearchOption.AllDirectories)
                                 .Where(p => lArxWizList.Contains(Path.GetFileNameWithoutExtension(p.Name))).ToArray();
            session.Log(" >> PatchVSFiles:   DirectoryInfo = " + files.Length.ToString());
            foreach (FileInfo file in files)
            {
                try
                {
                    session.Log(" >> PatchVSFiles:   ArxWizList =>> " + file.FullName);
                    string szData = System.IO.File.ReadAllText(file.FullName);
                    szData = szData.Replace("[TARGETDIR]", TARGETDIR);
                    System.IO.File.WriteAllText(file.FullName, szData);
                    session.Log("\n" + szData);
                }
                catch (Exception ex)
                {
                    session.Log(ex.Message);
                }
            }
            session.Log("Ending PatchVSFiles");
            return (ActionResult.Success);
        }


        [CustomAction]
        public static ActionResult PatchHTMLWizFiles(Session session)
        {
#if DEBUG
            System.Diagnostics.Debugger.Launch();
#endif
            session.Log("Begin PatchHTMLWizFiles");
            string TARGETDIR = session["TARGETDIR"];
            string RDS = session["RDS"];
            session.Log(" >> PatchHTMLWizFiles: RDS = " + RDS + " / TARGETDIR = " + TARGETDIR);
            //C:\Program Files (x86)\Autodesk\ObjectARX 2026 Wizards\

            DirectoryInfo di = new DirectoryInfo(TARGETDIR);
            FileInfo[] files = di.GetFiles("default.htm", SearchOption.AllDirectories)
                             .Where(p => p.DirectoryName.Contains("AppWiz")).ToArray();
            session.Log(" >> PatchHTMLWizFiles:   DirectoryInfo = " + files.Length.ToString());
            foreach (FileInfo file in files)
            {
                try
                {
                    session.Log(" >> PatchHTMLWizFiles:   =>> " + file.FullName);
                    string szData = System.IO.File.ReadAllText(file.FullName);
                    szData = szData.Replace("<SYMBOL NAME='RDS_SYMB' TYPE='text' VALUE='asdk'></SYMBOL>", "<SYMBOL NAME='RDS_SYMB' TYPE='text' VALUE='" + RDS + "'></SYMBOL>");
                    System.IO.File.WriteAllText(file.FullName, szData);
                }
                catch (Exception ex)
                {
                    session.Log(ex.Message);
                }
            }

            session.Log("Ending PatchHTMLWizFiles");
            return (ActionResult.Success);
        }
        /// <summary>
        /// This custom action will update ArxSdkDir and ACAD Elements in Autodesk.arx-2020.props file post installation 
        /// </summary>
        /// <param name="session"></param>
        /// <returns>ActionResult</returns>

        [CustomAction]
        public static ActionResult PatchPropsWizFiles(Session session)
        {
#if DEBUG
            System.Diagnostics.Debugger.Launch();
#endif
            session.Log("Begin PatchPropsWizFiles");

            string TARGETDIR = session["TARGETDIR"];
            string ARXPATH = session["ARXPATH"];
            session.Log(" >> PatchPropsWizFiles: ARXPATH = " + ARXPATH + " / TARGETDIR = " + TARGETDIR);
            //C:\Program Files (x86)\Autodesk\ObjectARX 2026 Wizards\
            string ACAD = session["ACAD"];
            session.Log(" >> PatchPropsWizFiles: ACAD = " + ACAD);

            DirectoryInfo di = new DirectoryInfo(TARGETDIR);
            FileInfo[] files = di.GetFiles("*2026.props", SearchOption.AllDirectories).ToArray();
            session.Log(" >> PatchPropsWizFiles:   DirectoryInfo = " + files.Length.ToString());
            foreach (FileInfo file in files)
            {
                try
                {
                    session.Log(" >> PatchPropsWizFiles:   =>> " + file.FullName);
                    /*string szData = System.IO.File.ReadAllText(file.FullName);
                    szData = szData.Replace(@"<ArxSdkDir>C:\ObjectARX\</ArxSdkDir>", @"<ArxSdkDir>" + ARXPATH + "</ArxSdkDir>");
                    szData = szData.Replace(@"<AcadDir Condition=\"'$(Platform)' == 'x64'\">C:\Program Files\Autodesk\AutoCAD 2025\</AcadDir>", @"<AcadDir Condition=\"'$(Platform)' == 'x64'\">" + ACAD + "</AcadDir>");
                    System.IO.File.WriteAllText(file.FullName, szData);*/
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.Load(file.FullName);
                    // Update the AcadDir element
                    XmlNode acadDirNode = xmlDoc.SelectSingleNode("//AcadDir[@Condition=\"'$(Platform)'=='x64'\"]");
                    if (acadDirNode != null)
                    {
                        acadDirNode.InnerText = ACAD;
                    }
                    // Update the ArxSdkDir element
                    XmlNode arxSdkDirNode = xmlDoc.SelectSingleNode("//ArxSdkDir");
                    if (arxSdkDirNode != null)
                    {
                        arxSdkDirNode.InnerText = ARXPATH;
                    }
                    // Save the modified XML document
                    xmlDoc.Save(file.FullName);
                }
                catch (Exception ex)
                {
                    session.Log(ex.Message);
                }

            }
            session.Log("Ending PatchPropsWizFiles");
            return (ActionResult.Success);
        }

    }
}
