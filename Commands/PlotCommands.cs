// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;
using System.Collections.Generic;
using System.IO;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using C3DReportEngine.Plotting;

[assembly: CommandClass(typeof(C3DReportEngine.Commands.PlotCommands))]

namespace C3DReportEngine.Commands
{
    /// <summary>
    /// Command class for plotting layouts to PDF with various options
    /// </summary>
    public class PlotCommands
    {
        /// <summary>
        /// Plots current layout to PDF with custom settings
        /// Usage: C3DRE_PlotToPDF
        /// </summary>
        [CommandMethod("C3DRE_PlotToPDF")]
        public void PlotToPdfCommand()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                Application.ShowAlertDialog("No active document");
                return;
            }

            try
            {
                var plotHelper = new PlotHelper(doc);

                // Get available layouts
                var layoutNames = plotHelper.GetAllLayoutNames();
                if (layoutNames.Count == 0)
                {
                    doc.Editor.WriteMessage("\nNo layouts found in drawing");
                    return;
                }

                doc.Editor.WriteMessage($"\nAvailable layouts: {string.Join(", ", layoutNames)}");

                // Create output directory
                string outputDir = Path.Combine(
                    Path.GetDirectoryName(doc.Database.OriginalFileName) ?? "",
                    "Plots");

                Directory.CreateDirectory(outputDir);

                // Use first layout (can be enhanced to prompt user)
                string layoutName = layoutNames.Count > 1 ? layoutNames[1] : layoutNames[0]; // Skip Model space
                if (layoutName == "Model")
                    layoutName = layoutNames.Count > 1 ? layoutNames[1] : "Layout1";

                string outputFile = Path.Combine(outputDir,
                    $"{Path.GetFileNameWithoutExtension(doc.Name)}_{layoutName}.pdf");

                var config = new PlotConfiguration
                {
                    PaperSize = "Letter",
                    Orientation = PlotOrientation.Landscape,
                    PlotScale = 1.0,
                    PlotArea = "Layout",
                    PlotStyleTable = "monochrome.ctb",
                    OutputPath = outputFile,
                    FitToPage = true,
                    CenterPlot = true,
                    EnableStamp = true,
                    StampText = $"Plotted: {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
                    StampPosition = StampPosition.BottomRight
                };

                if (plotHelper.PlotLayoutToPdf(layoutName, config))
                {
                    doc.Editor.WriteMessage($"\n--- PLOT SUCCESSFUL ---");
                    doc.Editor.WriteMessage($"\nLayout: {layoutName}");
                    doc.Editor.WriteMessage($"Output: {outputFile}");
                }
                else
                {
                    doc.Editor.WriteMessage("\nPlot operation failed. Check messages above.");
                }
            }
            catch (Exception ex)
            {
                doc.Editor.WriteMessage($"\nError plotting to PDF: {ex.Message}");
            }
        }

        /// <summary>
        /// Batch plots all layouts in drawing to individual PDF files
        /// Usage: C3DRE_BatchPlotToPDF
        /// </summary>
        [CommandMethod("C3DRE_BatchPlotToPDF")]
        public void BatchPlotToPdfCommand()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                Application.ShowAlertDialog("No active document");
                return;
            }

            try
            {
                var plotHelper = new PlotHelper(doc);

                // Get available layouts
                var layoutNames = plotHelper.GetAllLayoutNames();
                if (layoutNames.Count == 0)
                {
                    doc.Editor.WriteMessage("\nNo layouts found in drawing");
                    return;
                }

                doc.Editor.WriteMessage($"\nFound {layoutNames.Count} layout(s)");

                // Create output directory
                string outputDir = Path.Combine(
                    Path.GetDirectoryName(doc.Database.OriginalFileName) ?? "",
                    "Plots");

                var config = new PlotConfiguration
                {
                    PaperSize = "Letter",
                    Orientation = PlotOrientation.Landscape,
                    PlotScale = 1.0,
                    PlotArea = "Layout",
                    PlotStyleTable = "monochrome.ctb",
                    FitToPage = true,
                    CenterPlot = true,
                    EnableStamp = true,
                    StampText = $"Plotted: {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
                    StampPosition = StampPosition.BottomRight
                };

                doc.Editor.WriteMessage("\n--- BATCH PLOT STARTED ---");
                int successCount = plotHelper.BatchPlotAllLayoutsToPdf(outputDir, config);

                doc.Editor.WriteMessage($"\n--- BATCH PLOT COMPLETE ---");
                doc.Editor.WriteMessage($"\nSuccessfully plotted: {successCount}/{layoutNames.Count} layouts");
                doc.Editor.WriteMessage($"Output directory: {outputDir}");
            }
            catch (Exception ex)
            {
                doc.Editor.WriteMessage($"\nError during batch plotting: {ex.Message}");
            }
        }

        /// <summary>
        /// Plots all layouts to a single multi-page PDF
        /// Usage: C3DRE_PlotPlanSet
        /// </summary>
        [CommandMethod("C3DRE_PlotPlanSet")]
        public void PlotPlanSetCommand()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                Application.ShowAlertDialog("No active document");
                return;
            }

            try
            {
                var plotHelper = new PlotHelper(doc);

                // Get available layouts (exclude Model space)
                var allLayoutNames = plotHelper.GetAllLayoutNames();
                var layoutNames = new List<string>();

                foreach (var layoutName in allLayoutNames)
                {
                    if (layoutName != "Model")
                        layoutNames.Add(layoutName);
                }

                if (layoutNames.Count == 0)
                {
                    doc.Editor.WriteMessage("\nNo paper space layouts found in drawing");
                    return;
                }

                doc.Editor.WriteMessage($"\nFound {layoutNames.Count} paper space layout(s)");

                // Create output directory
                string outputDir = Path.Combine(
                    Path.GetDirectoryName(doc.Database.OriginalFileName) ?? "",
                    "Plots");

                Directory.CreateDirectory(outputDir);

                string outputFile = Path.Combine(outputDir,
                    $"{Path.GetFileNameWithoutExtension(doc.Name)}_PlanSet.pdf");

                var config = new PlotConfiguration
                {
                    PaperSize = "Letter",
                    Orientation = PlotOrientation.Landscape,
                    PlotScale = 1.0,
                    PlotArea = "Layout",
                    PlotStyleTable = "monochrome.ctb",
                    OutputPath = outputFile,
                    FitToPage = true,
                    CenterPlot = true,
                    EnableStamp = true,
                    StampText = $"Plotted: {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
                    StampPosition = StampPosition.BottomRight
                };

                doc.Editor.WriteMessage("\n--- PLAN SET PLOT STARTED ---");

                if (plotHelper.PlotMultipleLayoutsToPdf(layoutNames, config))
                {
                    doc.Editor.WriteMessage($"\n--- PLAN SET PLOT COMPLETE ---");
                    doc.Editor.WriteMessage($"\nPages included: {layoutNames.Count}");
                    doc.Editor.WriteMessage($"Output: {outputFile}");
                }
                else
                {
                    doc.Editor.WriteMessage("\nPlan set plotting failed. Check messages above.");
                }
            }
            catch (Exception ex)
            {
                doc.Editor.WriteMessage($"\nError plotting plan set: {ex.Message}");
            }
        }

        /// <summary>
        /// Plots to PDF with automatic date/revision stamp
        /// Usage: C3DRE_PlotWithStamp
        /// </summary>
        [CommandMethod("C3DRE_PlotWithStamp")]
        public void PlotWithStampCommand()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                Application.ShowAlertDialog("No active document");
                return;
            }

            try
            {
                var plotHelper = new PlotHelper(doc);

                // Get available layouts
                var layoutNames = plotHelper.GetAllLayoutNames();
                if (layoutNames.Count == 0)
                {
                    doc.Editor.WriteMessage("\nNo layouts found in drawing");
                    return;
                }

                // Use first non-Model layout
                string layoutName = layoutNames.Count > 1 ? layoutNames[1] : layoutNames[0];
                if (layoutName == "Model" && layoutNames.Count > 1)
                    layoutName = layoutNames[1];

                // Create output directory
                string outputDir = Path.Combine(
                    Path.GetDirectoryName(doc.Database.OriginalFileName) ?? "",
                    "Plots");

                Directory.CreateDirectory(outputDir);

                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string revisionStamp = $"REVISION: 1.0 | Date: {timestamp} | Plotted by: {Environment.UserName}";

                string outputFile = Path.Combine(outputDir,
                    $"{Path.GetFileNameWithoutExtension(doc.Name)}_{layoutName}_Stamped.pdf");

                var config = new PlotConfiguration
                {
                    PaperSize = "Letter",
                    Orientation = PlotOrientation.Landscape,
                    PlotScale = 1.0,
                    PlotArea = "Layout",
                    PlotStyleTable = "monochrome.ctb",
                    OutputPath = outputFile,
                    FitToPage = true,
                    CenterPlot = true,
                    EnableStamp = true,
                    StampText = revisionStamp,
                    StampPosition = StampPosition.BottomRight
                };

                if (plotHelper.PlotLayoutToPdf(layoutName, config))
                {
                    doc.Editor.WriteMessage($"\n--- STAMPED PLOT COMPLETE ---");
                    doc.Editor.WriteMessage($"\nLayout: {layoutName}");
                    doc.Editor.WriteMessage($"Stamp: {revisionStamp}");
                    doc.Editor.WriteMessage($"Output: {outputFile}");
                }
                else
                {
                    doc.Editor.WriteMessage("\nStamped plot operation failed. Check messages above.");
                }
            }
            catch (Exception ex)
            {
                doc.Editor.WriteMessage($"\nError plotting with stamp: {ex.Message}");
            }
        }
    }
}
