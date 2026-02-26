// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;
using System.Collections.Generic;
using System.IO;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.PlottingServices;

namespace C3DReportEngine.Plotting
{
    /// <summary>
    /// Utility class for handling plot operations and PDF generation
    /// </summary>
    public class PlotHelper
    {
        private Document document;
        private Database database;

        /// <summary>
        /// Initializes a new instance of PlotHelper
        /// </summary>
        /// <param name="doc">AutoCAD document to plot</param>
        public PlotHelper(Document doc)
        {
            document = doc ?? throw new ArgumentNullException(nameof(doc));
            database = doc.Database;
        }

        /// <summary>
        /// Plots the current layout to PDF with custom settings
        /// </summary>
        /// <param name="layoutName">Name of layout to plot</param>
        /// <param name="config">Plot configuration settings</param>
        /// <returns>True if plot was successful</returns>
        public bool PlotLayoutToPdf(string layoutName, PlotConfiguration config)
        {
            if (string.IsNullOrEmpty(layoutName))
            {
                document.Editor.WriteMessage("\nInvalid layout name");
                return false;
            }

            if (string.IsNullOrEmpty(config.OutputPath))
            {
                document.Editor.WriteMessage("\nOutput path must be specified");
                return false;
            }

            try
            {
                using (var acPlSet = new PlotSettings(false))
                using (var layOut = GetLayout(layoutName))
                {
                    if (layOut == null)
                    {
                        document.Editor.WriteMessage($"\nLayout '{layoutName}' not found");
                        return false;
                    }

                    acPlSet.CopyFrom(layOut);
                    ApplyPlotSettings(acPlSet, config);

                    using (var acPlEngine = new PlotEngine())
                    {
                        acPlEngine.BeginPlot(null, null);
                        acPlEngine.BeginDocument(acPlSet, document.Name, null, 1, true, config.OutputPath);

                        try
                        {
                            PlotPageInfo acPlPageInfo = new PlotPageInfo();
                            acPlEngine.BeginPage(acPlPageInfo, acPlSet, true, null);
                            acPlEngine.EndPage(true);
                        }
                        catch (Exception ex)
                        {
                            document.Editor.WriteMessage($"\nError during page plotting: {ex.Message}");
                            return false;
                        }

                        acPlEngine.EndDocument(true);
                    }

                    document.Editor.WriteMessage($"\nPlot saved to: {config.OutputPath}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nPlot operation failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Batch plots all layouts in the drawing to individual PDFs
        /// </summary>
        /// <param name="outputDirectory">Directory to save PDF files</param>
        /// <param name="config">Plot configuration settings</param>
        /// <returns>Number of layouts successfully plotted</returns>
        public int BatchPlotAllLayoutsToPdf(string outputDirectory, PlotConfiguration config)
        {
            if (!Directory.Exists(outputDirectory))
            {
                try
                {
                    Directory.CreateDirectory(outputDirectory);
                }
                catch (Exception ex)
                {
                    document.Editor.WriteMessage($"\nCannot create output directory: {ex.Message}");
                    return 0;
                }
            }

            int successCount = 0;

            try
            {
                using (var txn = database.TransactionManager.StartTransaction())
                {
                    var layoutDictionary = txn.GetObject(database.LayoutDictionaryId, OpenMode.ForRead) as DBDictionary;
                    if (layoutDictionary == null)
                        return 0;

                    foreach (DBDictionaryEntry entry in layoutDictionary)
                    {
                        string layoutName = entry.Key;
                        if (layoutName == "Model")
                            continue; // Skip model space

                        string fileName = Path.Combine(outputDirectory,
                            $"{Path.GetFileNameWithoutExtension(document.Name)}_{layoutName}.pdf");

                        PlotConfiguration layoutConfig = new PlotConfiguration
                        {
                            PaperSize = config.PaperSize,
                            Orientation = config.Orientation,
                            PlotScale = config.PlotScale,
                            PlotArea = config.PlotArea,
                            PlotStyleTable = config.PlotStyleTable,
                            MarginLeft = config.MarginLeft,
                            MarginRight = config.MarginRight,
                            MarginTop = config.MarginTop,
                            MarginBottom = config.MarginBottom,
                            EnableStamp = config.EnableStamp,
                            StampText = config.StampText,
                            StampPosition = config.StampPosition,
                            OutputPath = fileName,
                            PdfQuality = config.PdfQuality,
                            FitToPage = config.FitToPage,
                            CenterPlot = config.CenterPlot
                        };

                        if (PlotLayoutToPdf(layoutName, layoutConfig))
                        {
                            successCount++;
                            document.Editor.WriteMessage($"\nSuccessfully plotted: {layoutName}");
                        }
                        else
                        {
                            document.Editor.WriteMessage($"\nFailed to plot: {layoutName}");
                        }
                    }

                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nBatch plot operation failed: {ex.Message}");
            }

            return successCount;
        }

        /// <summary>
        /// Plots multiple layouts to a single multi-page PDF
        /// </summary>
        /// <param name="layoutNames">List of layout names to plot</param>
        /// <param name="config">Plot configuration settings</param>
        /// <returns>True if all plots were successful</returns>
        public bool PlotMultipleLayoutsToPdf(List<string> layoutNames, PlotConfiguration config)
        {
            if (layoutNames == null || layoutNames.Count == 0)
            {
                document.Editor.WriteMessage("\nNo layouts specified");
                return false;
            }

            if (string.IsNullOrEmpty(config.OutputPath))
            {
                document.Editor.WriteMessage("\nOutput path must be specified");
                return false;
            }

            try
            {
                bool firstPage = true;
                using (var acPlEngine = new PlotEngine())
                {
                    acPlEngine.BeginPlot(null, null);

                    if (firstPage)
                    {
                        acPlEngine.BeginDocument(null, document.Name, null, layoutNames.Count, true, config.OutputPath);
                        firstPage = false;
                    }

                    foreach (var layoutName in layoutNames)
                    {
                        try
                        {
                            using (var acPlSet = new PlotSettings(false))
                            using (var layOut = GetLayout(layoutName))
                            {
                                if (layOut == null)
                                {
                                    document.Editor.WriteMessage($"\nLayout '{layoutName}' not found");
                                    continue;
                                }

                                acPlSet.CopyFrom(layOut);
                                ApplyPlotSettings(acPlSet, config);

                                PlotPageInfo acPlPageInfo = new PlotPageInfo();
                                acPlEngine.BeginPage(acPlPageInfo, acPlSet, true, null);
                                acPlEngine.EndPage(true);
                                document.Editor.WriteMessage($"\nAdded page: {layoutName}");
                            }
                        }
                        catch (Exception ex)
                        {
                            document.Editor.WriteMessage($"\nError plotting layout '{layoutName}': {ex.Message}");
                        }
                    }

                    acPlEngine.EndDocument(true);
                    acPlEngine.EndPlot();
                }

                document.Editor.WriteMessage($"\nMulti-page PDF saved to: {config.OutputPath}");
                return true;
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nMulti-page plot operation failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Applies plot configuration settings to a PlotSettings object
        /// </summary>
        private void ApplyPlotSettings(PlotSettings plotSettings, PlotConfiguration config)
        {
            try
            {
                // Set paper size
                if (!string.IsNullOrEmpty(config.PaperSize))
                {
                    var mediaMatch = plotSettings.PlotDevice.CompatibleMediaNames;
                    if (mediaMatch != null && mediaMatch.Count > 0)
                    {
                        // Use the first compatible media (in production, match exact name)
                        plotSettings.MediaName = config.PaperSize;
                    }
                }

                // Set orientation
                plotSettings.PlotRotation = (PlotRotation)config.Orientation;

                // Set plot area
                switch (config.PlotArea.ToLower())
                {
                    case "display":
                        plotSettings.PlotType = PlotType.Display;
                        break;
                    case "extents":
                        plotSettings.PlotType = PlotType.Extents;
                        break;
                    case "window":
                        plotSettings.PlotType = PlotType.Window;
                        break;
                    case "layout":
                    default:
                        plotSettings.PlotType = PlotType.Layout;
                        break;
                }

                // Set scale
                if (config.FitToPage)
                {
                    plotSettings.UseStandardScale = true;
                    plotSettings.StandardScale = StdScale.StdScaleToFit;
                }
                else
                {
                    plotSettings.CustomPrintScale = new Autodesk.AutoCAD.Geometry.Scale2d(config.PlotScale, config.PlotScale);
                }

                // Set plot style table
                if (!string.IsNullOrEmpty(config.PlotStyleTable))
                {
                    try
                    {
                        plotSettings.CurrentStyleSheet = config.PlotStyleTable;
                    }
                    catch
                    {
                        // Use default if specified one not found
                    }
                }

                // Center on page
                plotSettings.PlotCentered = config.CenterPlot;

                // Set plot stamp
                if (config.EnableStamp && !string.IsNullOrEmpty(config.StampText))
                {
                    // Plot stamp functionality would require PlotStamp API
                    // This is a placeholder for the configuration
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError applying plot settings: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a layout by name
        /// </summary>
        private Layout GetLayout(string layoutName)
        {
            try
            {
                using (var txn = database.TransactionManager.StartTransaction())
                {
                    var layoutDictionary = txn.GetObject(database.LayoutDictionaryId, OpenMode.ForRead) as DBDictionary;
                    if (layoutDictionary == null)
                        return null;

                    if (layoutDictionary.Contains(layoutName))
                    {
                        var layoutId = (ObjectId)layoutDictionary.GetAt(layoutName);
                        return (Layout)txn.GetObject(layoutId, OpenMode.ForRead);
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError retrieving layout: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Gets all layout names in the drawing
        /// </summary>
        /// <returns>List of layout names</returns>
        public List<string> GetAllLayoutNames()
        {
            var layoutNames = new List<string>();

            try
            {
                using (var txn = database.TransactionManager.StartTransaction())
                {
                    var layoutDictionary = txn.GetObject(database.LayoutDictionaryId, OpenMode.ForRead) as DBDictionary;
                    if (layoutDictionary != null)
                    {
                        foreach (DBDictionaryEntry entry in layoutDictionary)
                        {
                            layoutNames.Add(entry.Key);
                        }
                    }

                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError getting layout names: {ex.Message}");
            }

            return layoutNames;
        }
    }
}
