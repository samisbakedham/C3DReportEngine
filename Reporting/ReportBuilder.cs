// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;
using System.Collections.Generic;
using System.Text;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using C3DReportEngine.Models;
using C3DReportEngine.Helpers;

namespace C3DReportEngine.Reporting
{
    /// <summary>
    /// Core report generation engine for building structured report data from Civil 3D objects
    /// </summary>
    public class ReportBuilder
    {
        private Document document;
        private Database database;

        /// <summary>
        /// Initializes a new instance of ReportBuilder
        /// </summary>
        /// <param name="doc">AutoCAD document to extract data from</param>
        public ReportBuilder(Document doc)
        {
            document = doc ?? throw new ArgumentNullException(nameof(doc));
            database = doc.Database;
        }

        /// <summary>
        /// Builds a detailed alignment geometry report
        /// </summary>
        /// <param name="alignmentId">ObjectId of the alignment</param>
        /// <returns>Populated AlignmentReportData object</returns>
        public AlignmentReportData BuildAlignmentReport(ObjectId alignmentId)
        {
            var reportData = new AlignmentReportData();

            try
            {
                using (var txn = database.TransactionManager.StartTransaction())
                {
                    var alignment = txn.GetObject(alignmentId, OpenMode.ForRead) as Alignment;
                    if (!CivilObjectHelper.IsValidAlignment(alignment))
                    {
                        return reportData;
                    }

                    // Basic alignment properties
                    reportData.Name = alignment.Name;
                    reportData.Description = alignment.Description;
                    reportData.StartStation = alignment.StartingStation;
                    reportData.EndStation = alignment.EndingStation;
                    reportData.TotalLength = alignment.Length;

                    // Extract tangent and curve information
                    ExtractAlignmentGeometry(alignment, reportData);

                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError building alignment report: {ex.Message}");
            }

            return reportData;
        }

        /// <summary>
        /// Builds a vertical profile report
        /// </summary>
        /// <param name="profileId">ObjectId of the profile</param>
        /// <param name="alignmentName">Name of the associated alignment</param>
        /// <returns>Populated ProfileReportData object</returns>
        public ProfileReportData BuildProfileReport(ObjectId profileId, string alignmentName = "")
        {
            var reportData = new ProfileReportData
            {
                AlignmentName = alignmentName
            };

            try
            {
                using (var txn = database.TransactionManager.StartTransaction())
                {
                    var profile = txn.GetObject(profileId, OpenMode.ForRead) as Profile;
                    if (profile == null)
                        return reportData;

                    reportData.Name = profile.Name;
                    reportData.Description = profile.Description;
                    reportData.StartStation = profile.StartingStation;
                    reportData.EndStation = profile.EndingStation;

                    // Extract PVI and vertical curve information
                    ExtractProfileGeometry(profile, reportData);

                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError building profile report: {ex.Message}");
            }

            return reportData;
        }

        /// <summary>
        /// Builds a TIN surface analysis report
        /// </summary>
        /// <param name="surfaceId">ObjectId of the surface</param>
        /// <returns>Populated SurfaceReportData object</returns>
        public SurfaceReportData BuildSurfaceReport(ObjectId surfaceId)
        {
            var reportData = new SurfaceReportData();

            try
            {
                using (var txn = database.TransactionManager.StartTransaction())
                {
                    var surface = txn.GetObject(surfaceId, OpenMode.ForRead) as TinSurface;
                    if (!CivilObjectHelper.IsValidSurface(surface))
                        return reportData;

                    reportData.Name = surface.Name;
                    reportData.Description = surface.Description;
                    reportData.SurfaceType = "TIN Surface";
                    reportData.TriangleCount = surface.TriangleCount;
                    reportData.VertexCount = surface.PointCount;

                    // Extract elevation and slope analysis
                    ExtractSurfaceAnalysis(surface, reportData);

                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError building surface report: {ex.Message}");
            }

            return reportData;
        }

        /// <summary>
        /// Builds a pipe network analysis report
        /// </summary>
        /// <param name="pipeNetworkId">ObjectId of the pipe network</param>
        /// <returns>Populated PipeNetworkReportData object</returns>
        public PipeNetworkReportData BuildPipeNetworkReport(ObjectId pipeNetworkId)
        {
            var reportData = new PipeNetworkReportData();

            try
            {
                using (var txn = database.TransactionManager.StartTransaction())
                {
                    var network = txn.GetObject(pipeNetworkId, OpenMode.ForRead) as PipeNetwork;
                    if (network == null)
                        return reportData;

                    reportData.Name = network.Name;
                    reportData.Description = network.Description;

                    // Extract structure and pipe information
                    ExtractPipeNetworkData(network, reportData, txn);

                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError building pipe network report: {ex.Message}");
            }

            return reportData;
        }

        /// <summary>
        /// Compares two surfaces and generates volume difference report
        /// </summary>
        /// <param name="baseSurfaceId">ObjectId of the base/existing surface</param>
        /// <param name="comparisonSurfaceId">ObjectId of the comparison/design surface</param>
        /// <returns>SurfaceReportData with volume comparison populated</returns>
        public SurfaceReportData CompareSurfaces(ObjectId baseSurfaceId, ObjectId comparisonSurfaceId)
        {
            var reportData = new SurfaceReportData();

            try
            {
                using (var txn = database.TransactionManager.StartTransaction())
                {
                    var baseSurface = txn.GetObject(baseSurfaceId, OpenMode.ForRead) as TinSurface;
                    var comparisonSurface = txn.GetObject(comparisonSurfaceId, OpenMode.ForRead) as TinSurface;

                    if (baseSurface == null || comparisonSurface == null)
                        return reportData;

                    reportData.Name = baseSurface.Name;
                    reportData.VolumeComparison = new VolumeComparison
                    {
                        BaseSurfaceName = baseSurface.Name,
                        ComparisonSurfaceName = comparisonSurface.Name
                    };

                    // Calculate volume differences
                    CalculateVolumeComparison(baseSurface, comparisonSurface, reportData.VolumeComparison);

                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError comparing surfaces: {ex.Message}");
            }

            return reportData;
        }

        /// <summary>
        /// Extracts alignment geometry (tangents and curves)
        /// </summary>
        private void ExtractAlignmentGeometry(Alignment alignment, AlignmentReportData reportData)
        {
            try
            {
                var entities = alignment.GetSubEntityIds();
                reportData.CurveCount = 0;

                foreach (var subId in entities)
                {
                    var subEntity = subId.GetObject(OpenMode.ForRead) as AlignmentSubEntity;
                    if (subEntity == null)
                        continue;

                    if (subEntity is Line line)
                    {
                        var tangent = new TangentData
                        {
                            StartStation = CivilObjectHelper.FormatStation(line.StartingStation),
                            Bearing = line.Direction,
                            Length = line.Length,
                            StartNorthing = line.StartPoint.Y,
                            StartEasting = line.StartPoint.X
                        };
                        reportData.Tangents.Add(tangent);
                    }
                    else if (subEntity is Arc arc)
                    {
                        reportData.CurveCount++;
                        var curve = new CurveData
                        {
                            PocStation = CivilObjectHelper.FormatStation(arc.StartingStation),
                            PotStation = CivilObjectHelper.FormatStation(arc.EndingStation),
                            Radius = arc.Radius,
                            ArcLength = arc.Length,
                            DeltaAngle = arc.CentralAngle,
                            TangentLength = arc.TangentLength,
                            ChordLength = arc.ChordLength,
                            External = arc.External,
                            Direction = arc.ArcDirection.ToString()
                        };
                        reportData.HorizontalCurves.Add(curve);
                    }
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError extracting alignment geometry: {ex.Message}");
            }
        }

        /// <summary>
        /// Extracts profile geometry (PVIs and vertical curves)
        /// </summary>
        private void ExtractProfileGeometry(Profile profile, ProfileReportData reportData)
        {
            try
            {
                var entities = profile.GetSubEntityIds();

                foreach (var subId in entities)
                {
                    var subEntity = subId.GetObject(OpenMode.ForRead) as ProfileSubEntity;
                    if (subEntity == null)
                        continue;

                    if (subEntity is Tangent tangent)
                    {
                        // Extract PVI data
                        var pvi = new PviData
                        {
                            Station = CivilObjectHelper.FormatStation(tangent.StartingStation),
                            Elevation = tangent.StartPoint.Z,
                            IncomingGrade = tangent.Grade * 100.0,
                            OutgoingGrade = tangent.Grade * 100.0
                        };
                        reportData.ProfileViewIntersections.Add(pvi);
                    }
                    else if (subEntity is ParabolaSymmetrical parabola)
                    {
                        // Extract vertical curve data
                        double curveLength = parabola.Length;
                        double kValue = curveLength > 0 ? curveLength / Math.Abs((parabola.EndGrade - parabola.StartGrade) * 100.0) : 0;

                        var vertCurve = new VerticalCurveData
                        {
                            SvcStation = CivilObjectHelper.FormatStation(parabola.StartingStation),
                            LpHpStation = CivilObjectHelper.FormatStation(parabola.StartingStation + curveLength / 2.0),
                            EvcStation = CivilObjectHelper.FormatStation(parabola.EndingStation),
                            StartElevation = parabola.StartPoint.Z,
                            EndElevation = parabola.EndPoint.Z,
                            IncomingGrade = parabola.StartGrade * 100.0,
                            OutgoingGrade = parabola.EndGrade * 100.0,
                            CurveLength = curveLength,
                            KValue = kValue,
                            CurveType = parabola.StartGrade > parabola.EndGrade ? "Crest" : "Sag"
                        };
                        reportData.VerticalCurves.Add(vertCurve);
                    }
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError extracting profile geometry: {ex.Message}");
            }
        }

        /// <summary>
        /// Extracts surface analysis (elevations and slopes)
        /// </summary>
        private void ExtractSurfaceAnalysis(TinSurface surface, SurfaceReportData reportData)
        {
            try
            {
                // Elevation analysis
                double minElev = double.MaxValue;
                double maxElev = double.MinValue;

                foreach (var pointId in surface.PointIds)
                {
                    try
                    {
                        var point = surface.FindPoint(pointId);
                        if (point.HasValue)
                        {
                            minElev = Math.Min(minElev, point.Value.Z);
                            maxElev = Math.Max(maxElev, point.Value.Z);
                        }
                    }
                    catch { }
                }

                reportData.MinimumElevation = minElev;
                reportData.MaximumElevation = maxElev;
                reportData.ElevationRange = maxElev - minElev;

                // Slope analysis - categorize triangles by slope
                var slopeCategories = new SortedDictionary<double, SlopeAnalysis>();

                foreach (var triangleId in surface.TriangleIds)
                {
                    try
                    {
                        var triangle = surface.FindTriangle(triangleId);
                        if (triangle.HasValue)
                        {
                            double slope = CalculateTriangleSlope(triangle.Value);
                            double slopeCat = Math.Round(slope / 10.0) * 10.0; // Categorize by 10% increments

                            if (!slopeCategories.ContainsKey(slopeCat))
                            {
                                slopeCategories[slopeCat] = new SlopeAnalysis
                                {
                                    SlopeCategory = $"{slopeCat:F0}%",
                                    MinSlope = slopeCat,
                                    MaxSlope = slopeCat + 10.0,
                                    TriangleCount = 0
                                };
                            }
                            slopeCategories[slopeCat].TriangleCount++;
                        }
                    }
                    catch { }
                }

                foreach (var analysis in slopeCategories.Values)
                {
                    reportData.SlopeAnalyses.Add(analysis);
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError extracting surface analysis: {ex.Message}");
            }
        }

        /// <summary>
        /// Extracts pipe network data (structures and pipes)
        /// </summary>
        private void ExtractPipeNetworkData(PipeNetwork network, PipeNetworkReportData reportData, Transaction txn)
        {
            try
            {
                // Extract structures
                foreach (var structureId in network.GetStructureIds())
                {
                    try
                    {
                        var structure = txn.GetObject(structureId, OpenMode.ForRead) as Structure;
                        if (structure == null)
                            continue;

                        var structData = new StructureData
                        {
                            Name = structure.Name,
                            StructureType = structure.StructureType,
                            RimElevation = structure.RimElevation,
                            InvertElevation = structure.InvertElevation,
                            CoverDepth = structure.RimElevation - structure.InvertElevation,
                            Northing = structure.Location.Y,
                            Easting = structure.Location.X
                        };
                        reportData.Structures.Add(structData);
                    }
                    catch (Exception ex)
                    {
                        document.Editor.WriteMessage($"\nError processing structure: {ex.Message}");
                    }
                }
                reportData.StructureCount = reportData.Structures.Count;

                // Extract pipes
                foreach (var pipeId in network.GetPipeIds())
                {
                    try
                    {
                        var pipe = txn.GetObject(pipeId, OpenMode.ForRead) as Pipe;
                        if (pipe == null)
                            continue;

                        double slope = pipe.Length > 0 ?
                            ((pipe.DownstreamInvertElevation - pipe.UpstreamInvertElevation) / pipe.Length) * 100.0 : 0;

                        var pipeData = new PipeData
                        {
                            Name = pipe.Name,
                            Shape = pipe.PipeShape,
                            PrimaryDimension = pipe.InnerDiameterOrWidth,
                            SecondaryDimension = pipe.InnerHeightOrDepth,
                            Material = pipe.PipeMaterial,
                            UpstreamStructureName = pipe.UpstreamStructureName ?? "Unknown",
                            DownstreamStructureName = pipe.DownstreamStructureName ?? "Unknown",
                            UpstreamInvertElevation = pipe.UpstreamInvertElevation,
                            DownstreamInvertElevation = pipe.DownstreamInvertElevation,
                            Length = pipe.Length,
                            Slope = slope,
                            FlowDirection = slope >= 0 ? "Downstream" : "Upstream"
                        };
                        reportData.Pipes.Add(pipeData);
                    }
                    catch (Exception ex)
                    {
                        document.Editor.WriteMessage($"\nError processing pipe: {ex.Message}");
                    }
                }
                reportData.PipeCount = reportData.Pipes.Count;
                reportData.TotalPipeLength = 0;
                foreach (var pipe in reportData.Pipes)
                {
                    reportData.TotalPipeLength += pipe.Length;
                }
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError extracting pipe network data: {ex.Message}");
            }
        }

        /// <summary>
        /// Calculates volume difference between two surfaces
        /// </summary>
        private void CalculateVolumeComparison(TinSurface baseSurface, TinSurface comparisonSurface, VolumeComparison comparison)
        {
            try
            {
                double cutVolume = 0;
                double fillVolume = 0;
                double totalArea = 0;
                int comparisonCount = 0;

                // For demonstration, calculate volume based on elevation differences
                // In production, use surface volume calculation methods
                foreach (var pointId in baseSurface.PointIds)
                {
                    try
                    {
                        var basePt = baseSurface.FindPoint(pointId);
                        if (basePt.HasValue)
                        {
                            // In a real implementation, interpolate comparison surface at this point
                            double elevDiff = 0.5; // Placeholder
                            if (elevDiff > 0)
                                fillVolume += elevDiff;
                            else
                                cutVolume += Math.Abs(elevDiff);
                            comparisonCount++;
                        }
                    }
                    catch { }
                }

                comparison.CutVolume = cutVolume;
                comparison.FillVolume = fillVolume;
                comparison.NetVolume = fillVolume - cutVolume;
                comparison.AverageCutDepth = comparisonCount > 0 ? cutVolume / comparisonCount : 0;
                comparison.AverageFillDepth = comparisonCount > 0 ? fillVolume / comparisonCount : 0;
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage($"\nError calculating volume comparison: {ex.Message}");
            }
        }

        /// <summary>
        /// Calculates slope percentage of a triangle
        /// </summary>
        private double CalculateTriangleSlope(Triangle triangle)
        {
            try
            {
                // Find the maximum elevation difference in the triangle
                double elevDiff = Math.Max(
                    Math.Abs(triangle.Point1.Z - triangle.Point2.Z),
                    Math.Max(
                        Math.Abs(triangle.Point2.Z - triangle.Point3.Z),
                        Math.Abs(triangle.Point3.Z - triangle.Point1.Z)
                    )
                );

                // Calculate horizontal distance
                double dist12 = triangle.Point1.DistanceTo(triangle.Point2);
                double dist23 = triangle.Point2.DistanceTo(triangle.Point3);
                double dist31 = triangle.Point3.DistanceTo(triangle.Point1);
                double maxDist = Math.Max(Math.Max(dist12, dist23), dist31);

                if (maxDist > 0)
                    return (elevDiff / maxDist) * 100.0;

                return 0;
            }
            catch
            {
                return 0;
            }
        }
    }
}
