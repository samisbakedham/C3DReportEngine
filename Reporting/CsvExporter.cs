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
    /// Exports report data to properly formatted CSV files
    /// </summary>
    public class CsvExporter
    {
        /// <summary>
        /// Exports alignment report to CSV format
        /// </summary>
        /// <param name="reportData">Alignment report data to export</param>
        /// <param name="outputPath">Full file path for CSV output</param>
        /// <returns>True if export was successful</returns>
        public static bool ExportAlignmentReport(AlignmentReportData reportData, string outputPath)
        {
            try
            {
                using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    // Header section
                    writer.WriteLine("ALIGNMENT REPORT");
                    writer.WriteLine($"Name,{EscapeCsv(reportData.Name)}");
                    writer.WriteLine($"Description,{EscapeCsv(reportData.Description)}");
                    writer.WriteLine($"Start Station,{reportData.StartStation:F2}");
                    writer.WriteLine($"End Station,{reportData.EndStation:F2}");
                    writer.WriteLine($"Total Length,{reportData.TotalLength:F2}");
                    writer.WriteLine($"Generated,{reportData.GeneratedAt:yyyy-MM-dd HH:mm:ss}");
                    writer.WriteLine();

                    // Tangents section
                    if (reportData.Tangents.Count > 0)
                    {
                        writer.WriteLine("TANGENT ELEMENTS");
                        writer.WriteLine("Station,Bearing (deg),Length,Northing,Easting");
                        foreach (var tangent in reportData.Tangents)
                        {
                            writer.WriteLine($"{tangent.StartStation},{tangent.Bearing:F4},{tangent.Length:F2},{tangent.StartNorthing:F2},{tangent.StartEasting:F2}");
                        }
                        writer.WriteLine();
                    }

                    // Curves section
                    if (reportData.HorizontalCurves.Count > 0)
                    {
                        writer.WriteLine("HORIZONTAL CURVES");
                        writer.WriteLine("POC Station,POT Station,PRC Station,Radius,Arc Length,Delta Angle (deg),Tangent Length,Chord Length,External,Direction");
                        foreach (var curve in reportData.HorizontalCurves)
                        {
                            writer.WriteLine($"{curve.PocStation},{curve.PotStation},{EscapeCsv(curve.PrcStation ?? "")},{curve.Radius:F2},{curve.ArcLength:F2},{curve.DeltaAngle:F4},{curve.TangentLength:F2},{curve.ChordLength:F2},{curve.External:F2},{curve.Direction}");
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting alignment report: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Exports profile report to CSV format
        /// </summary>
        /// <param name="reportData">Profile report data to export</param>
        /// <param name="outputPath">Full file path for CSV output</param>
        /// <returns>True if export was successful</returns>
        public static bool ExportProfileReport(ProfileReportData reportData, string outputPath)
        {
            try
            {
                using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    // Header section
                    writer.WriteLine("PROFILE REPORT");
                    writer.WriteLine($"Name,{EscapeCsv(reportData.Name)}");
                    writer.WriteLine($"Description,{EscapeCsv(reportData.Description)}");
                    writer.WriteLine($"Alignment,{EscapeCsv(reportData.AlignmentName)}");
                    writer.WriteLine($"Start Station,{reportData.StartStation:F2}");
                    writer.WriteLine($"End Station,{reportData.EndStation:F2}");
                    writer.WriteLine($"Start Elevation,{reportData.StartElevation:F2}");
                    writer.WriteLine($"End Elevation,{reportData.EndElevation:F2}");
                    writer.WriteLine($"Generated,{reportData.GeneratedAt:yyyy-MM-dd HH:mm:ss}");
                    writer.WriteLine();

                    // PVI section
                    if (reportData.ProfileViewIntersections.Count > 0)
                    {
                        writer.WriteLine("PROFILE VIEW INTERSECTIONS (PVI)");
                        writer.WriteLine("Station,Elevation,Incoming Grade (%),Outgoing Grade (%)");
                        foreach (var pvi in reportData.ProfileViewIntersections)
                        {
                            writer.WriteLine($"{pvi.Station},{pvi.Elevation:F2},{pvi.IncomingGrade:F3},{pvi.OutgoingGrade:F3}");
                        }
                        writer.WriteLine();
                    }

                    // Vertical curves section
                    if (reportData.VerticalCurves.Count > 0)
                    {
                        writer.WriteLine("VERTICAL CURVES");
                        writer.WriteLine("SVC Station,LP/HP Station,EVC Station,Start Elev,LP/HP Elev,End Elev,In Grade (%),Out Grade (%),Curve Length,K-Value,Type");
                        foreach (var curve in reportData.VerticalCurves)
                        {
                            writer.WriteLine($"{curve.SvcStation},{curve.LpHpStation},{curve.EvcStation},{curve.StartElevation:F2},{curve.LpHpElevation:F2},{curve.EndElevation:F2},{curve.IncomingGrade:F3},{curve.OutgoingGrade:F3},{curve.CurveLength:F2},{curve.KValue:F2},{curve.CurveType}");
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting profile report: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Exports surface report to CSV format
        /// </summary>
        /// <param name="reportData">Surface report data to export</param>
        /// <param name="outputPath">Full file path for CSV output</param>
        /// <returns>True if export was successful</returns>
        public static bool ExportSurfaceReport(SurfaceReportData reportData, string outputPath)
        {
            try
            {
                using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    // Header section
                    writer.WriteLine("SURFACE ANALYSIS REPORT");
                    writer.WriteLine($"Name,{EscapeCsv(reportData.Name)}");
                    writer.WriteLine($"Description,{EscapeCsv(reportData.Description)}");
                    writer.WriteLine($"Type,{reportData.SurfaceType}");
                    writer.WriteLine($"Minimum Elevation,{reportData.MinimumElevation:F2}");
                    writer.WriteLine($"Maximum Elevation,{reportData.MaximumElevation:F2}");
                    writer.WriteLine($"Elevation Range,{reportData.ElevationRange:F2}");
                    writer.WriteLine($"Triangle Count,{reportData.TriangleCount}");
                    writer.WriteLine($"Vertex Count,{reportData.VertexCount}");
                    writer.WriteLine($"Breakline Count,{reportData.BreaklineCount}");
                    writer.WriteLine($"Surface Area,{reportData.SurfaceArea:F2}");
                    writer.WriteLine($"Generated,{reportData.GeneratedAt:yyyy-MM-dd HH:mm:ss}");
                    writer.WriteLine();

                    // Slope analysis section
                    if (reportData.SlopeAnalyses.Count > 0)
                    {
                        writer.WriteLine("SLOPE ANALYSIS");
                        writer.WriteLine("Category,Min Slope,Max Slope,Area in Range,% of Total,Triangle Count");
                        foreach (var analysis in reportData.SlopeAnalyses)
                        {
                            writer.WriteLine($"{analysis.SlopeCategory},{analysis.MinSlope:F2},{analysis.MaxSlope:F2},{analysis.AreaInRange:F2},{analysis.PercentageOfTotal:F2},{analysis.TriangleCount}");
                        }
                        writer.WriteLine();
                    }

                    // Volume comparison section
                    if (reportData.VolumeComparison != null)
                    {
                        writer.WriteLine("VOLUME COMPARISON");
                        writer.WriteLine($"Base Surface,{EscapeCsv(reportData.VolumeComparison.BaseSurfaceName)}");
                        writer.WriteLine($"Comparison Surface,{EscapeCsv(reportData.VolumeComparison.ComparisonSurfaceName)}");
                        writer.WriteLine($"Cut Volume,{reportData.VolumeComparison.CutVolume:F2}");
                        writer.WriteLine($"Fill Volume,{reportData.VolumeComparison.FillVolume:F2}");
                        writer.WriteLine($"Net Volume,{reportData.VolumeComparison.NetVolume:F2}");
                        writer.WriteLine($"Comparison Area,{reportData.VolumeComparison.ComparisonArea:F2}");
                        writer.WriteLine($"Average Cut Depth,{reportData.VolumeComparison.AverageCutDepth:F2}");
                        writer.WriteLine($"Average Fill Depth,{reportData.VolumeComparison.AverageFillDepth:F2}");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting surface report: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Exports pipe network report to CSV format
        /// </summary>
        /// <param name="reportData">Pipe network report data to export</param>
        /// <param name="outputPath">Full file path for CSV output</param>
        /// <returns>True if export was successful</returns>
        public static bool ExportPipeNetworkReport(PipeNetworkReportData reportData, string outputPath)
        {
            try
            {
                using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    // Header section
                    writer.WriteLine("PIPE NETWORK REPORT");
                    writer.WriteLine($"Name,{EscapeCsv(reportData.Name)}");
                    writer.WriteLine($"Description,{EscapeCsv(reportData.Description)}");
                    writer.WriteLine($"Structure Count,{reportData.StructureCount}");
                    writer.WriteLine($"Pipe Count,{reportData.PipeCount}");
                    writer.WriteLine($"Total Pipe Length,{reportData.TotalPipeLength:F2}");
                    writer.WriteLine($"Generated,{reportData.GeneratedAt:yyyy-MM-dd HH:mm:ss}");
                    writer.WriteLine();

                    // Structures section
                    if (reportData.Structures.Count > 0)
                    {
                        writer.WriteLine("STRUCTURES");
                        writer.WriteLine("Name,Type,Rim Elevation,Invert Elevation,Cover Depth,Northing,Easting");
                        foreach (var structure in reportData.Structures)
                        {
                            writer.WriteLine($"{EscapeCsv(structure.Name)},{structure.StructureType},{structure.RimElevation:F2},{structure.InvertElevation:F2},{structure.CoverDepth:F2},{structure.Northing:F2},{structure.Easting:F2}");
                        }
                        writer.WriteLine();
                    }

                    // Pipes section
                    if (reportData.Pipes.Count > 0)
                    {
                        writer.WriteLine("PIPES");
                        writer.WriteLine("Name,Shape,Primary Dim,Secondary Dim,Material,Upstream Struct,Downstream Struct,Upstream Invert,Downstream Invert,Length,Slope (%),Flow Direction");
                        foreach (var pipe in reportData.Pipes)
                        {
                            writer.WriteLine($"{EscapeCsv(pipe.Name)},{pipe.Shape},{pipe.PrimaryDimension:F2},{pipe.SecondaryDimension:F2},{pipe.Material},{EscapeCsv(pipe.UpstreamStructureName)},{EscapeCsv(pipe.DownstreamStructureName)},{pipe.UpstreamInvertElevation:F2},{pipe.DownstreamInvertElevation:F2},{pipe.Length:F2},{pipe.Slope:F3},{pipe.FlowDirection}");
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error exporting pipe network report: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Escapes special characters in CSV fields
        /// </summary>
        private static string EscapeCsv(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "\"\"";

            // If field contains comma, quote, or newline, wrap in quotes and escape internal quotes
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
            {
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            }

            return field;
        }
    }
}
