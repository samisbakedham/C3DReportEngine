// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;
using System.IO;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using C3DReportEngine.Helpers;
using C3DReportEngine.Reporting;

[assembly: CommandClass(typeof(C3DReportEngine.Commands.ReportCommands))]

namespace C3DReportEngine.Commands
{
    /// <summary>
    /// Command class for generating various Civil 3D reports
    /// </summary>
    public class ReportCommands
    {
        /// <summary>
        /// Generates a detailed alignment geometry report (horizontal curves, tangents, POC/POT/PRC stations)
        /// Usage: C3DRE_AlignmentReport
        /// </summary>
        [CommandMethod("C3DRE_AlignmentReport")]
        public void AlignmentReportCommand()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                Application.ShowAlertDialog("No active document");
                return;
            }

            try
            {
                // Get all alignments in drawing
                var alignmentIds = CivilObjectHelper.GetAllAlignments();
                if (alignmentIds.Count == 0)
                {
                    doc.Editor.WriteMessage("\nNo alignments found in drawing");
                    return;
                }

                doc.Editor.WriteMessage($"\nFound {alignmentIds.Count} alignment(s)");

                // Build report for first alignment
                var reportBuilder = new ReportBuilder(doc);
                var reportData = reportBuilder.BuildAlignmentReport(alignmentIds[0]);

                if (string.IsNullOrEmpty(reportData.Name))
                {
                    doc.Editor.WriteMessage("\nFailed to extract alignment data");
                    return;
                }

                // Generate output files
                string outputDir = Path.Combine(
                    Path.GetDirectoryName(doc.Database.OriginalFileName) ?? "",
                    "Reports");

                Directory.CreateDirectory(outputDir);

                string baseName = reportData.Name.Replace(" ", "_").Replace("/", "_");
                string csvPath = Path.Combine(outputDir, $"{baseName}_Alignment.csv");
                string htmlPath = Path.Combine(outputDir, $"{baseName}_Alignment.html");

                // Export to CSV
                if (CsvExporter.ExportAlignmentReport(reportData, csvPath))
                {
                    doc.Editor.WriteMessage($"\nCSV report saved to: {csvPath}");
                }

                // Export to HTML
                if (HtmlExporter.ExportAlignmentReport(reportData, htmlPath))
                {
                    doc.Editor.WriteMessage($"\nHTML report saved to: {htmlPath}");
                }

                // Display summary
                doc.Editor.WriteMessage($"\n--- ALIGNMENT REPORT SUMMARY ---");
                doc.Editor.WriteMessage($"\nAlignment: {reportData.Name}");
                doc.Editor.WriteMessage($"Total Length: {reportData.TotalLength:F2}");
                doc.Editor.WriteMessage($"Tangent Elements: {reportData.Tangents.Count}");
                doc.Editor.WriteMessage($"Horizontal Curves: {reportData.CurveCount}");
            }
            catch (Exception ex)
            {
                doc.Editor.WriteMessage($"\nError generating alignment report: {ex.Message}");
            }
        }

        /// <summary>
        /// Generates vertical profile report (PVIs, vertical curves, grades, K-values)
        /// Usage: C3DRE_ProfileReport
        /// </summary>
        [CommandMethod("C3DRE_ProfileReport")]
        public void ProfileReportCommand()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                Application.ShowAlertDialog("No active document");
                return;
            }

            try
            {
                using (var txn = doc.Database.TransactionManager.StartTransaction())
                {
                    var civdoc = CivilDocument.GetCivilDocument(doc.Database);
                    if (civdoc?.ProfileIds == null || civdoc.ProfileIds.Count == 0)
                    {
                        doc.Editor.WriteMessage("\nNo profiles found in drawing");
                        return;
                    }

                    doc.Editor.WriteMessage($"\nFound {civdoc.ProfileIds.Count} profile(s)");

                    // Build report for first profile
                    var reportBuilder = new ReportBuilder(doc);
                    var reportData = reportBuilder.BuildProfileReport(civdoc.ProfileIds[0], "");

                    if (string.IsNullOrEmpty(reportData.Name))
                    {
                        doc.Editor.WriteMessage("\nFailed to extract profile data");
                        return;
                    }

                    // Generate output files
                    string outputDir = Path.Combine(
                        Path.GetDirectoryName(doc.Database.OriginalFileName) ?? "",
                        "Reports");

                    Directory.CreateDirectory(outputDir);

                    string baseName = reportData.Name.Replace(" ", "_").Replace("/", "_");
                    string csvPath = Path.Combine(outputDir, $"{baseName}_Profile.csv");
                    string htmlPath = Path.Combine(outputDir, $"{baseName}_Profile.html");

                    // Export to CSV
                    if (CsvExporter.ExportProfileReport(reportData, csvPath))
                    {
                        doc.Editor.WriteMessage($"\nCSV report saved to: {csvPath}");
                    }

                    // Export to HTML
                    if (HtmlExporter.ExportProfileReport(reportData, htmlPath))
                    {
                        doc.Editor.WriteMessage($"\nHTML report saved to: {htmlPath}");
                    }

                    // Display summary
                    doc.Editor.WriteMessage($"\n--- PROFILE REPORT SUMMARY ---");
                    doc.Editor.WriteMessage($"\nProfile: {reportData.Name}");
                    doc.Editor.WriteMessage($"Station Range: {reportData.StartStation:F2} to {reportData.EndStation:F2}");
                    doc.Editor.WriteMessage($"PVIs: {reportData.ProfileViewIntersections.Count}");
                    doc.Editor.WriteMessage($"Vertical Curves: {reportData.VerticalCurves.Count}");

                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                doc.Editor.WriteMessage($"\nError generating profile report: {ex.Message}");
            }
        }

        /// <summary>
        /// Generates TIN surface analysis report (min/max elevation, slope analysis, volume comparison)
        /// Usage: C3DRE_SurfaceReport
        /// </summary>
        [CommandMethod("C3DRE_SurfaceReport")]
        public void SurfaceReportCommand()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                Application.ShowAlertDialog("No active document");
                return;
            }

            try
            {
                // Get all surfaces
                var surfaceIds = CivilObjectHelper.GetAllSurfaces();
                if (surfaceIds.Count == 0)
                {
                    doc.Editor.WriteMessage("\nNo surfaces found in drawing");
                    return;
                }

                doc.Editor.WriteMessage($"\nFound {surfaceIds.Count} surface(s)");

                // Build report for first surface
                var reportBuilder = new ReportBuilder(doc);
                var reportData = reportBuilder.BuildSurfaceReport(surfaceIds[0]);

                if (string.IsNullOrEmpty(reportData.Name))
                {
                    doc.Editor.WriteMessage("\nFailed to extract surface data");
                    return;
                }

                // Generate output files
                string outputDir = Path.Combine(
                    Path.GetDirectoryName(doc.Database.OriginalFileName) ?? "",
                    "Reports");

                Directory.CreateDirectory(outputDir);

                string baseName = reportData.Name.Replace(" ", "_").Replace("/", "_");
                string csvPath = Path.Combine(outputDir, $"{baseName}_Surface.csv");
                string htmlPath = Path.Combine(outputDir, $"{baseName}_Surface.html");

                // Export to CSV
                if (CsvExporter.ExportSurfaceReport(reportData, csvPath))
                {
                    doc.Editor.WriteMessage($"\nCSV report saved to: {csvPath}");
                }

                // Export to HTML
                if (HtmlExporter.ExportSurfaceReport(reportData, htmlPath))
                {
                    doc.Editor.WriteMessage($"\nHTML report saved to: {htmlPath}");
                }

                // Display summary
                doc.Editor.WriteMessage($"\n--- SURFACE REPORT SUMMARY ---");
                doc.Editor.WriteMessage($"\nSurface: {reportData.Name}");
                doc.Editor.WriteMessage($"Min Elevation: {reportData.MinimumElevation:F2}");
                doc.Editor.WriteMessage($"Max Elevation: {reportData.MaximumElevation:F2}");
                doc.Editor.WriteMessage($"Triangles: {reportData.TriangleCount}");
                doc.Editor.WriteMessage($"Vertices: {reportData.VertexCount}");
            }
            catch (Exception ex)
            {
                doc.Editor.WriteMessage($"\nError generating surface report: {ex.Message}");
            }
        }

        /// <summary>
        /// Generates pipe network report (structures, pipes, inverts, rim elevations, cover depths)
        /// Usage: C3DRE_PipeNetworkReport
        /// </summary>
        [CommandMethod("C3DRE_PipeNetworkReport")]
        public void PipeNetworkReportCommand()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                Application.ShowAlertDialog("No active document");
                return;
            }

            try
            {
                // Get all pipe networks
                var networkIds = CivilObjectHelper.GetAllPipeNetworks();
                if (networkIds.Count == 0)
                {
                    doc.Editor.WriteMessage("\nNo pipe networks found in drawing");
                    return;
                }

                doc.Editor.WriteMessage($"\nFound {networkIds.Count} pipe network(s)");

                // Build report for first network
                var reportBuilder = new ReportBuilder(doc);
                var reportData = reportBuilder.BuildPipeNetworkReport(networkIds[0]);

                if (string.IsNullOrEmpty(reportData.Name))
                {
                    doc.Editor.WriteMessage("\nFailed to extract pipe network data");
                    return;
                }

                // Generate output files
                string outputDir = Path.Combine(
                    Path.GetDirectoryName(doc.Database.OriginalFileName) ?? "",
                    "Reports");

                Directory.CreateDirectory(outputDir);

                string baseName = reportData.Name.Replace(" ", "_").Replace("/", "_");
                string csvPath = Path.Combine(outputDir, $"{baseName}_PipeNetwork.csv");
                string htmlPath = Path.Combine(outputDir, $"{baseName}_PipeNetwork.html");

                // Export to CSV
                if (CsvExporter.ExportPipeNetworkReport(reportData, csvPath))
                {
                    doc.Editor.WriteMessage($"\nCSV report saved to: {csvPath}");
                }

                // Export to HTML
                if (HtmlExporter.ExportPipeNetworkReport(reportData, htmlPath))
                {
                    doc.Editor.WriteMessage($"\nHTML report saved to: {htmlPath}");
                }

                // Display summary
                doc.Editor.WriteMessage($"\n--- PIPE NETWORK REPORT SUMMARY ---");
                doc.Editor.WriteMessage($"\nNetwork: {reportData.Name}");
                doc.Editor.WriteMessage($"Structures: {reportData.StructureCount}");
                doc.Editor.WriteMessage($"Pipes: {reportData.PipeCount}");
                doc.Editor.WriteMessage($"Total Pipe Length: {reportData.TotalPipeLength:F2}");
            }
            catch (Exception ex)
            {
                doc.Editor.WriteMessage($"\nError generating pipe network report: {ex.Message}");
            }
        }

        /// <summary>
        /// Generates all available reports for the drawing in one operation
        /// Usage: C3DRE_BatchReport
        /// </summary>
        [CommandMethod("C3DRE_BatchReport")]
        public void BatchReportCommand()
        {
            var doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                Application.ShowAlertDialog("No active document");
                return;
            }

            try
            {
                doc.Editor.WriteMessage("\n=== BATCH REPORT GENERATION ===");

                // Create reports directory
                string outputDir = Path.Combine(
                    Path.GetDirectoryName(doc.Database.OriginalFileName) ?? "",
                    "Reports");

                Directory.CreateDirectory(outputDir);
                doc.Editor.WriteMessage($"\nOutput directory: {outputDir}");

                var reportBuilder = new ReportBuilder(doc);
                int reportCount = 0;

                // Generate alignment reports
                var alignmentIds = CivilObjectHelper.GetAllAlignments();
                doc.Editor.WriteMessage($"\nProcessing {alignmentIds.Count} alignment(s)...");
                foreach (var alignId in alignmentIds)
                {
                    var reportData = reportBuilder.BuildAlignmentReport(alignId);
                    if (!string.IsNullOrEmpty(reportData.Name))
                    {
                        string baseName = reportData.Name.Replace(" ", "_");
                        string csvPath = Path.Combine(outputDir, $"{baseName}_Alignment.csv");
                        string htmlPath = Path.Combine(outputDir, $"{baseName}_Alignment.html");

                        CsvExporter.ExportAlignmentReport(reportData, csvPath);
                        HtmlExporter.ExportAlignmentReport(reportData, htmlPath);
                        reportCount++;
                        doc.Editor.WriteMessage($"  Completed: {reportData.Name}");
                    }
                }

                // Generate surface reports
                var surfaceIds = CivilObjectHelper.GetAllSurfaces();
                doc.Editor.WriteMessage($"\nProcessing {surfaceIds.Count} surface(s)...");
                foreach (var surfId in surfaceIds)
                {
                    var reportData = reportBuilder.BuildSurfaceReport(surfId);
                    if (!string.IsNullOrEmpty(reportData.Name))
                    {
                        string baseName = reportData.Name.Replace(" ", "_");
                        string csvPath = Path.Combine(outputDir, $"{baseName}_Surface.csv");
                        string htmlPath = Path.Combine(outputDir, $"{baseName}_Surface.html");

                        CsvExporter.ExportSurfaceReport(reportData, csvPath);
                        HtmlExporter.ExportSurfaceReport(reportData, htmlPath);
                        reportCount++;
                        doc.Editor.WriteMessage($"  Completed: {reportData.Name}");
                    }
                }

                // Generate pipe network reports
                var pipeNetworkIds = CivilObjectHelper.GetAllPipeNetworks();
                doc.Editor.WriteMessage($"\nProcessing {pipeNetworkIds.Count} pipe network(s)...");
                foreach (var networkId in pipeNetworkIds)
                {
                    var reportData = reportBuilder.BuildPipeNetworkReport(networkId);
                    if (!string.IsNullOrEmpty(reportData.Name))
                    {
                        string baseName = reportData.Name.Replace(" ", "_");
                        string csvPath = Path.Combine(outputDir, $"{baseName}_PipeNetwork.csv");
                        string htmlPath = Path.Combine(outputDir, $"{baseName}_PipeNetwork.html");

                        CsvExporter.ExportPipeNetworkReport(reportData, csvPath);
                        HtmlExporter.ExportPipeNetworkReport(reportData, htmlPath);
                        reportCount++;
                        doc.Editor.WriteMessage($"  Completed: {reportData.Name}");
                    }
                }

                doc.Editor.WriteMessage($"\n=== BATCH COMPLETE ===");
                doc.Editor.WriteMessage($"\nTotal reports generated: {reportCount}");
                doc.Editor.WriteMessage($"Output location: {outputDir}");
            }
            catch (Exception ex)
            {
                doc.Editor.WriteMessage($"\nError during batch report generation: {ex.Message}");
            }
        }
    }
}
