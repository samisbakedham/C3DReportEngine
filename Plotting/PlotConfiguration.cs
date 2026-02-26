// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;

namespace C3DReportEngine.Plotting
{
    /// <summary>
    /// Configuration settings for plot operations
    /// </summary>
    public class PlotConfiguration
    {
        /// <summary>
        /// Paper size (Letter, Tabloid, A4, A3, etc.)
        /// </summary>
        public string PaperSize { get; set; } = "Letter";

        /// <summary>
        /// Paper orientation (Portrait or Landscape)
        /// </summary>
        public PlotOrientation Orientation { get; set; } = PlotOrientation.Landscape;

        /// <summary>
        /// Plot scale (1.0 = 100%, 0.5 = 50%, etc.)
        /// </summary>
        public double PlotScale { get; set; } = 1.0;

        /// <summary>
        /// Plot area (Display, Extents, Window, Layout)
        /// </summary>
        public string PlotArea { get; set; } = "Layout";

        /// <summary>
        /// Plot style table file name
        /// </summary>
        public string PlotStyleTable { get; set; } = "monochrome.ctb";

        /// <summary>
        /// Left margin in inches
        /// </summary>
        public double MarginLeft { get; set; } = 0.5;

        /// <summary>
        /// Right margin in inches
        /// </summary>
        public double MarginRight { get; set; } = 0.5;

        /// <summary>
        /// Top margin in inches
        /// </summary>
        public double MarginTop { get; set; } = 0.5;

        /// <summary>
        /// Bottom margin in inches
        /// </summary>
        public double MarginBottom { get; set; } = 0.5;

        /// <summary>
        /// Enable plot stamp
        /// </summary>
        public bool EnableStamp { get; set; } = true;

        /// <summary>
        /// Stamp text to add to plot
        /// </summary>
        public string StampText { get; set; } = string.Empty;

        /// <summary>
        /// Stamp position (TopLeft, TopRight, BottomLeft, BottomRight)
        /// </summary>
        public StampPosition StampPosition { get; set; } = StampPosition.BottomRight;

        /// <summary>
        /// Output file path for PDF
        /// </summary>
        public string OutputPath { get; set; } = string.Empty;

        /// <summary>
        /// PDF quality (Standard or High)
        /// </summary>
        public PdfQuality PdfQuality { get; set; } = PdfQuality.Standard;

        /// <summary>
        /// Fit plot to page
        /// </summary>
        public bool FitToPage { get; set; } = true;

        /// <summary>
        /// Center plot on page
        /// </summary>
        public bool CenterPlot { get; set; } = true;
    }

    /// <summary>
    /// Paper orientation options
    /// </summary>
    public enum PlotOrientation
    {
        /// <summary>
        /// Portrait orientation (taller than wide)
        /// </summary>
        Portrait = 0,

        /// <summary>
        /// Landscape orientation (wider than tall)
        /// </summary>
        Landscape = 1
    }

    /// <summary>
    /// Stamp position options on plot
    /// </summary>
    public enum StampPosition
    {
        /// <summary>
        /// Top-left corner
        /// </summary>
        TopLeft = 0,

        /// <summary>
        /// Top-right corner
        /// </summary>
        TopRight = 1,

        /// <summary>
        /// Bottom-left corner
        /// </summary>
        BottomLeft = 2,

        /// <summary>
        /// Bottom-right corner
        /// </summary>
        BottomRight = 3
    }

    /// <summary>
    /// PDF quality options
    /// </summary>
    public enum PdfQuality
    {
        /// <summary>
        /// Standard quality (faster, smaller file size)
        /// </summary>
        Standard = 0,

        /// <summary>
        /// High quality (slower, larger file size)
        /// </summary>
        High = 1
    }
}
