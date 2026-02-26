// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using C3DReportEngine.Models;

namespace C3DReportEngine.Reporting
{
    /// <summary>
    /// Generates styled HTML reports with embedded CSS and auto-generated table of contents
    /// </summary>
    public class HtmlExporter
    {
        private const string CssStyles = @"
<style>
    * {
        margin: 0;
        padding: 0;
        box-sizing: border-box;
    }
    body {
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        background-color: #f5f5f5;
        color: #333;
        line-height: 1.6;
    }
    .container {
        max-width: 1000px;
        margin: 20px auto;
        background-color: white;
        padding: 40px;
        box-shadow: 0 0 10px rgba(0,0,0,0.1);
    }
    h1 {
        color: #1a5490;
        border-bottom: 3px solid #1a5490;
        padding-bottom: 10px;
        margin-bottom: 30px;
        font-size: 32px;
    }
    h2 {
        color: #2a5fa0;
        margin-top: 40px;
        margin-bottom: 20px;
        font-size: 24px;
        border-left: 4px solid #1a5490;
        padding-left: 15px;
    }
    h3 {
        color: #3a6fb0;
        margin-top: 20px;
        margin-bottom: 15px;
        font-size: 18px;
    }
    .metadata {
        background-color: #f9f9f9;
        border: 1px solid #ddd;
        padding: 15px;
        margin-bottom: 30px;
        border-radius: 4px;
    }
    .metadata-row {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 20px;
        margin-bottom: 10px;
    }
    .metadata-item {
        display: flex;
        justify-content: space-between;
    }
    .metadata-label {
        font-weight: bold;
        color: #555;
    }
    .metadata-value {
        color: #666;
    }
    table {
        width: 100%;
        border-collapse: collapse;
        margin-bottom: 30px;
        box-shadow: 0 1px 3px rgba(0,0,0,0.1);
    }
    th {
        background-color: #1a5490;
        color: white;
        padding: 12px;
        text-align: left;
        font-weight: 600;
        border: 1px solid #0d2a4a;
    }
    td {
        padding: 10px 12px;
        border: 1px solid #ddd;
    }
    tr:nth-child(even) {
        background-color: #f9f9f9;
    }
    tr:hover {
        background-color: #f0f0f0;
    }
    tr:nth-child(even):hover {
        background-color: #e8e8e8;
    }
    .summary-section {
        background-color: #e8f0f8;
        border-left: 4px solid #1a5490;
        padding: 20px;
        margin-bottom: 30px;
        border-radius: 4px;
    }
    .summary-section h3 {
        color: #1a5490;
        margin-top: 0;
    }
    .toc {
        background-color: #f5f5f5;
        border: 1px solid #ddd;
        padding: 20px;
        margin-bottom: 30px;
        border-radius: 4px;
    }
    .toc h3 {
        margin-top: 0;
        color: #1a5490;
    }
    .toc ul {
        list-style-position: inside;
        margin-left: 20px;
    }
    .toc li {
        margin-bottom: 8px;
    }
    .toc a {
        color: #1a5490;
        text-decoration: none;
    }
    .toc a:hover {
        text-decoration: underline;
    }
    .footer {
        border-top: 1px solid #ddd;
        margin-top: 40px;
        padding-top: 20px;
        text-align: center;
        color: #999;
        font-size: 12px;
    }
    .stat-grid {
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
        gap: 20px;
        margin-bottom: 30px;
    }
    .stat-card {
        background: linear-gradient(135deg, #1a5490 0%, #2a5fa0 100%);
        color: white;
        padding: 20px;
        border-radius: 4px;
        text-align: center;
    }
    .stat-card-value {
        font-size: 28px;
        font-weight: bold;
        margin-bottom: 5px;
    }
    .stat-card-label {
        font-size: 12px;
        opacity: 0.9;
    }
    .page-break {
        page-break-before: always;
        margin: 40px 0;
        padding-top: 20px;
    }
</style>";

        /// <summary>
        /// Exports alignment report to styled HTML
        /// </summary>
        public static bool ExportAlignmentReport(AlignmentReportData reportData, string outputPath)
        {
            try
            {
                using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    writer.WriteLine("<!DOCTYPE html>");
                    writer.WriteLine("<html>");
                    writer.WriteLine("<head>");
                    writer.WriteLine("<meta charset='utf-8'>");
                    writer.WriteLine("<meta name='viewport' content='width=device-width, initial-scale=1.0'>");
                    writer.WriteLine("<title>Alignment Report - " + HtmlEncode(reportData.Name) + "</title>");
                    writer.WriteLine(CssStyles);
                    writer.WriteLine("</head>");
                    writer.WriteLine("<body>");
                    writer.WriteLine("<div class='container'>");

                    // Title
                    writer.WriteLine("<h1>Alignment Report</h1>");

                    // Table of Contents
                    writer.WriteLine("<div class='toc'>");
                    writer.WriteLine("<h3>Table of Contents</h3>");
                    writer.WriteLine("<ul>");
                    writer.WriteLine("<li><a href='#overview'>Overview</a></li>");
                    if (reportData.Tangents.Count > 0)
                        writer.WriteLine("<li><a href='#tangents'>Tangent Elements</a></li>");
                    if (reportData.HorizontalCurves.Count > 0)
                        writer.WriteLine("<li><a href='#curves'>Horizontal Curves</a></li>");
                    writer.WriteLine("</ul>");
                    writer.WriteLine("</div>");

                    // Overview section
                    writer.WriteLine("<h2 id='overview'>Overview</h2>");
                    writer.WriteLine("<div class='metadata'>");
                    writer.WriteLine("<div class='metadata-row'>");
                    writer.WriteLine("<div class='metadata-item'><span class='metadata-label'>Alignment Name:</span><span class='metadata-value'>" + HtmlEncode(reportData.Name) + "</span></div>");
                    writer.WriteLine("<div class='metadata-item'><span class='metadata-label'>Description:</span><span class='metadata-value'>" + HtmlEncode(reportData.Description) + "</span></div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("<div class='metadata-row'>");
                    writer.WriteLine("<div class='metadata-item'><span class='metadata-label'>Start Station:</span><span class='metadata-value'>" + reportData.StartStation.ToString("F2") + "</span></div>");
                    writer.WriteLine("<div class='metadata-item'><span class='metadata-label'>End Station:</span><span class='metadata-value'>" + reportData.EndStation.ToString("F2") + "</span></div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("<div class='metadata-row'>");
                    writer.WriteLine("<div class='metadata-item'><span class='metadata-label'>Total Length:</span><span class='metadata-value'>" + reportData.TotalLength.ToString("F2") + "</span></div>");
                    writer.WriteLine("<div class='metadata-item'><span class='metadata-label'>Generated:</span><span class='metadata-value'>" + reportData.GeneratedAt.ToString("yyyy-MM-dd HH:mm:ss") + "</span></div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</div>");

                    // Summary statistics
                    writer.WriteLine("<div class='stat-grid'>");
                    writer.WriteLine("<div class='stat-card'>");
                    writer.WriteLine("<div class='stat-card-value'>" + reportData.Tangents.Count + "</div>");
                    writer.WriteLine("<div class='stat-card-label'>Tangent Elements</div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("<div class='stat-card'>");
                    writer.WriteLine("<div class='stat-card-value'>" + reportData.CurveCount + "</div>");
                    writer.WriteLine("<div class='stat-card-label'>Horizontal Curves</div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</div>");

                    // Tangents section
                    if (reportData.Tangents.Count > 0)
                    {
                        writer.WriteLine("<h2 id='tangents'>Tangent Elements</h2>");
                        writer.WriteLine("<table>");
                        writer.WriteLine("<thead><tr><th>Station</th><th>Bearing (deg)</th><th>Length</th><th>Northing</th><th>Easting</th></tr></thead>");
                        writer.WriteLine("<tbody>");
                        foreach (var tangent in reportData.Tangents)
                        {
                            writer.WriteLine("<tr>");
                            writer.WriteLine("<td>" + HtmlEncode(tangent.StartStation) + "</td>");
                            writer.WriteLine("<td>" + tangent.Bearing.ToString("F4") + "</td>");
                            writer.WriteLine("<td>" + tangent.Length.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + tangent.StartNorthing.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + tangent.StartEasting.ToString("F2") + "</td>");
                            writer.WriteLine("</tr>");
                        }
                        writer.WriteLine("</tbody>");
                        writer.WriteLine("</table>");
                    }

                    // Curves section
                    if (reportData.HorizontalCurves.Count > 0)
                    {
                        writer.WriteLine("<h2 id='curves'>Horizontal Curves</h2>");
                        writer.WriteLine("<table>");
                        writer.WriteLine("<thead><tr><th>POC Station</th><th>POT Station</th><th>Radius</th><th>Arc Length</th><th>Delta (deg)</th><th>Direction</th></tr></thead>");
                        writer.WriteLine("<tbody>");
                        foreach (var curve in reportData.HorizontalCurves)
                        {
                            writer.WriteLine("<tr>");
                            writer.WriteLine("<td>" + HtmlEncode(curve.PocStation) + "</td>");
                            writer.WriteLine("<td>" + HtmlEncode(curve.PotStation) + "</td>");
                            writer.WriteLine("<td>" + curve.Radius.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + curve.ArcLength.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + curve.DeltaAngle.ToString("F4") + "</td>");
                            writer.WriteLine("<td>" + HtmlEncode(curve.Direction) + "</td>");
                            writer.WriteLine("</tr>");
                        }
                        writer.WriteLine("</tbody>");
                        writer.WriteLine("</table>");
                    }

                    writer.WriteLine("<div class='footer'><p>Report generated on " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " by C3DReportEngine</p></div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</body>");
                    writer.WriteLine("</html>");
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting alignment HTML report: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Exports profile report to styled HTML
        /// </summary>
        public static bool ExportProfileReport(ProfileReportData reportData, string outputPath)
        {
            try
            {
                using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    writer.WriteLine("<!DOCTYPE html>");
                    writer.WriteLine("<html>");
                    writer.WriteLine("<head>");
                    writer.WriteLine("<meta charset='utf-8'>");
                    writer.WriteLine("<meta name='viewport' content='width=device-width, initial-scale=1.0'>");
                    writer.WriteLine("<title>Profile Report - " + HtmlEncode(reportData.Name) + "</title>");
                    writer.WriteLine(CssStyles);
                    writer.WriteLine("</head>");
                    writer.WriteLine("<body>");
                    writer.WriteLine("<div class='container'>");

                    // Title
                    writer.WriteLine("<h1>Profile Report</h1>");

                    // Metadata
                    writer.WriteLine("<div class='metadata'>");
                    writer.WriteLine("<div class='metadata-row'>");
                    writer.WriteLine("<div class='metadata-item'><span class='metadata-label'>Profile Name:</span><span class='metadata-value'>" + HtmlEncode(reportData.Name) + "</span></div>");
                    writer.WriteLine("<div class='metadata-item'><span class='metadata-label'>Alignment:</span><span class='metadata-value'>" + HtmlEncode(reportData.AlignmentName) + "</span></div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</div>");

                    // Summary statistics
                    writer.WriteLine("<div class='stat-grid'>");
                    writer.WriteLine("<div class='stat-card'>");
                    writer.WriteLine("<div class='stat-card-value'>" + reportData.ProfileViewIntersections.Count + "</div>");
                    writer.WriteLine("<div class='stat-card-label'>PVIs</div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("<div class='stat-card'>");
                    writer.WriteLine("<div class='stat-card-value'>" + reportData.VerticalCurves.Count + "</div>");
                    writer.WriteLine("<div class='stat-card-label'>Vertical Curves</div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</div>");

                    // PVIs section
                    if (reportData.ProfileViewIntersections.Count > 0)
                    {
                        writer.WriteLine("<h2>Profile View Intersections (PVI)</h2>");
                        writer.WriteLine("<table>");
                        writer.WriteLine("<thead><tr><th>Station</th><th>Elevation</th><th>Incoming Grade (%)</th><th>Outgoing Grade (%)</th></tr></thead>");
                        writer.WriteLine("<tbody>");
                        foreach (var pvi in reportData.ProfileViewIntersections)
                        {
                            writer.WriteLine("<tr>");
                            writer.WriteLine("<td>" + HtmlEncode(pvi.Station) + "</td>");
                            writer.WriteLine("<td>" + pvi.Elevation.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + pvi.IncomingGrade.ToString("F3") + "</td>");
                            writer.WriteLine("<td>" + pvi.OutgoingGrade.ToString("F3") + "</td>");
                            writer.WriteLine("</tr>");
                        }
                        writer.WriteLine("</tbody>");
                        writer.WriteLine("</table>");
                    }

                    // Vertical curves section
                    if (reportData.VerticalCurves.Count > 0)
                    {
                        writer.WriteLine("<h2>Vertical Curves</h2>");
                        writer.WriteLine("<table>");
                        writer.WriteLine("<thead><tr><th>SVC</th><th>LP/HP</th><th>EVC</th><th>K-Value</th><th>Type</th></tr></thead>");
                        writer.WriteLine("<tbody>");
                        foreach (var curve in reportData.VerticalCurves)
                        {
                            writer.WriteLine("<tr>");
                            writer.WriteLine("<td>" + HtmlEncode(curve.SvcStation) + "</td>");
                            writer.WriteLine("<td>" + HtmlEncode(curve.LpHpStation) + "</td>");
                            writer.WriteLine("<td>" + HtmlEncode(curve.EvcStation) + "</td>");
                            writer.WriteLine("<td>" + curve.KValue.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + HtmlEncode(curve.CurveType) + "</td>");
                            writer.WriteLine("</tr>");
                        }
                        writer.WriteLine("</tbody>");
                        writer.WriteLine("</table>");
                    }

                    writer.WriteLine("<div class='footer'><p>Report generated on " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " by C3DReportEngine</p></div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</body>");
                    writer.WriteLine("</html>");
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting profile HTML report: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Exports surface report to styled HTML
        /// </summary>
        public static bool ExportSurfaceReport(SurfaceReportData reportData, string outputPath)
        {
            try
            {
                using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    writer.WriteLine("<!DOCTYPE html>");
                    writer.WriteLine("<html>");
                    writer.WriteLine("<head>");
                    writer.WriteLine("<meta charset='utf-8'>");
                    writer.WriteLine("<meta name='viewport' content='width=device-width, initial-scale=1.0'>");
                    writer.WriteLine("<title>Surface Report - " + HtmlEncode(reportData.Name) + "</title>");
                    writer.WriteLine(CssStyles);
                    writer.WriteLine("</head>");
                    writer.WriteLine("<body>");
                    writer.WriteLine("<div class='container'>");

                    // Title
                    writer.WriteLine("<h1>Surface Analysis Report</h1>");

                    // Metadata
                    writer.WriteLine("<div class='metadata'>");
                    writer.WriteLine("<div class='metadata-row'>");
                    writer.WriteLine("<div class='metadata-item'><span class='metadata-label'>Surface Name:</span><span class='metadata-value'>" + HtmlEncode(reportData.Name) + "</span></div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</div>");

                    // Summary statistics
                    writer.WriteLine("<div class='stat-grid'>");
                    writer.WriteLine("<div class='stat-card'>");
                    writer.WriteLine("<div class='stat-card-value'>" + reportData.TriangleCount + "</div>");
                    writer.WriteLine("<div class='stat-card-label'>Triangles</div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("<div class='stat-card'>");
                    writer.WriteLine("<div class='stat-card-value'>" + reportData.VertexCount + "</div>");
                    writer.WriteLine("<div class='stat-card-label'>Vertices</div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</div>");

                    // Elevation section
                    writer.WriteLine("<h2>Elevation Analysis</h2>");
                    writer.WriteLine("<div class='summary-section'>");
                    writer.WriteLine("<h3>Elevation Statistics</h3>");
                    writer.WriteLine("<p><strong>Minimum Elevation:</strong> " + reportData.MinimumElevation.ToString("F2") + "</p>");
                    writer.WriteLine("<p><strong>Maximum Elevation:</strong> " + reportData.MaximumElevation.ToString("F2") + "</p>");
                    writer.WriteLine("<p><strong>Elevation Range:</strong> " + reportData.ElevationRange.ToString("F2") + "</p>");
                    writer.WriteLine("</div>");

                    // Slope analysis section
                    if (reportData.SlopeAnalyses.Count > 0)
                    {
                        writer.WriteLine("<h2>Slope Analysis</h2>");
                        writer.WriteLine("<table>");
                        writer.WriteLine("<thead><tr><th>Category</th><th>Min Slope</th><th>Max Slope</th><th>Area</th><th>% of Total</th><th>Triangles</th></tr></thead>");
                        writer.WriteLine("<tbody>");
                        foreach (var analysis in reportData.SlopeAnalyses)
                        {
                            writer.WriteLine("<tr>");
                            writer.WriteLine("<td>" + HtmlEncode(analysis.SlopeCategory) + "</td>");
                            writer.WriteLine("<td>" + analysis.MinSlope.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + analysis.MaxSlope.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + analysis.AreaInRange.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + analysis.PercentageOfTotal.ToString("F2") + "%</td>");
                            writer.WriteLine("<td>" + analysis.TriangleCount + "</td>");
                            writer.WriteLine("</tr>");
                        }
                        writer.WriteLine("</tbody>");
                        writer.WriteLine("</table>");
                    }

                    writer.WriteLine("<div class='footer'><p>Report generated on " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " by C3DReportEngine</p></div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</body>");
                    writer.WriteLine("</html>");
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting surface HTML report: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Exports pipe network report to styled HTML
        /// </summary>
        public static bool ExportPipeNetworkReport(PipeNetworkReportData reportData, string outputPath)
        {
            try
            {
                using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    writer.WriteLine("<!DOCTYPE html>");
                    writer.WriteLine("<html>");
                    writer.WriteLine("<head>");
                    writer.WriteLine("<meta charset='utf-8'>");
                    writer.WriteLine("<meta name='viewport' content='width=device-width, initial-scale=1.0'>");
                    writer.WriteLine("<title>Pipe Network Report - " + HtmlEncode(reportData.Name) + "</title>");
                    writer.WriteLine(CssStyles);
                    writer.WriteLine("</head>");
                    writer.WriteLine("<body>");
                    writer.WriteLine("<div class='container'>");

                    // Title
                    writer.WriteLine("<h1>Pipe Network Report</h1>");

                    // Summary statistics
                    writer.WriteLine("<div class='stat-grid'>");
                    writer.WriteLine("<div class='stat-card'>");
                    writer.WriteLine("<div class='stat-card-value'>" + reportData.StructureCount + "</div>");
                    writer.WriteLine("<div class='stat-card-label'>Structures</div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("<div class='stat-card'>");
                    writer.WriteLine("<div class='stat-card-value'>" + reportData.PipeCount + "</div>");
                    writer.WriteLine("<div class='stat-card-label'>Pipes</div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</div>");

                    // Structures section
                    if (reportData.Structures.Count > 0)
                    {
                        writer.WriteLine("<h2>Structures</h2>");
                        writer.WriteLine("<table>");
                        writer.WriteLine("<thead><tr><th>Name</th><th>Type</th><th>Rim Elevation</th><th>Invert</th><th>Cover Depth</th></tr></thead>");
                        writer.WriteLine("<tbody>");
                        foreach (var structure in reportData.Structures)
                        {
                            writer.WriteLine("<tr>");
                            writer.WriteLine("<td>" + HtmlEncode(structure.Name) + "</td>");
                            writer.WriteLine("<td>" + HtmlEncode(structure.StructureType) + "</td>");
                            writer.WriteLine("<td>" + structure.RimElevation.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + structure.InvertElevation.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + structure.CoverDepth.ToString("F2") + "</td>");
                            writer.WriteLine("</tr>");
                        }
                        writer.WriteLine("</tbody>");
                        writer.WriteLine("</table>");
                    }

                    // Pipes section
                    if (reportData.Pipes.Count > 0)
                    {
                        writer.WriteLine("<h2>Pipes</h2>");
                        writer.WriteLine("<table>");
                        writer.WriteLine("<thead><tr><th>Name</th><th>Shape</th><th>Size</th><th>Material</th><th>Length</th><th>Slope (%)</th></tr></thead>");
                        writer.WriteLine("<tbody>");
                        foreach (var pipe in reportData.Pipes)
                        {
                            string size = pipe.SecondaryDimension > 0 ?
                                $"{pipe.PrimaryDimension:F2}\" x {pipe.SecondaryDimension:F2}\"" :
                                $"{pipe.PrimaryDimension:F2}\"";
                            writer.WriteLine("<tr>");
                            writer.WriteLine("<td>" + HtmlEncode(pipe.Name) + "</td>");
                            writer.WriteLine("<td>" + HtmlEncode(pipe.Shape) + "</td>");
                            writer.WriteLine("<td>" + size + "</td>");
                            writer.WriteLine("<td>" + HtmlEncode(pipe.Material) + "</td>");
                            writer.WriteLine("<td>" + pipe.Length.ToString("F2") + "</td>");
                            writer.WriteLine("<td>" + pipe.Slope.ToString("F3") + "</td>");
                            writer.WriteLine("</tr>");
                        }
                        writer.WriteLine("</tbody>");
                        writer.WriteLine("</table>");
                    }

                    writer.WriteLine("<div class='footer'><p>Report generated on " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " by C3DReportEngine</p></div>");
                    writer.WriteLine("</div>");
                    writer.WriteLine("</body>");
                    writer.WriteLine("</html>");
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting pipe network HTML report: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// HTML-encodes a string to prevent injection attacks
        /// </summary>
        private static string HtmlEncode(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            return System.Net.WebUtility.HtmlEncode(text);
        }
    }
}
