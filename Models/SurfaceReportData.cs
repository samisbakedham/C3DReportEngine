// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;
using System.Collections.Generic;

namespace C3DReportEngine.Models
{
    /// <summary>
    /// Represents TIN surface analysis data for reporting purposes
    /// </summary>
    public class SurfaceReportData
    {
        /// <summary>
        /// Surface name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Surface description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Surface type
        /// </summary>
        public string SurfaceType { get; set; }

        /// <summary>
        /// Minimum elevation in surface
        /// </summary>
        public double MinimumElevation { get; set; }

        /// <summary>
        /// Maximum elevation in surface
        /// </summary>
        public double MaximumElevation { get; set; }

        /// <summary>
        /// Elevation range (max - min)
        /// </summary>
        public double ElevationRange { get; set; }

        /// <summary>
        /// Number of triangles in TIN
        /// </summary>
        public int TriangleCount { get; set; }

        /// <summary>
        /// Number of vertices in TIN
        /// </summary>
        public int VertexCount { get; set; }

        /// <summary>
        /// Number of breaklines
        /// </summary>
        public int BreaklineCount { get; set; }

        /// <summary>
        /// Surface area
        /// </summary>
        public double SurfaceArea { get; set; }

        /// <summary>
        /// Slope analysis by category
        /// </summary>
        public List<SlopeAnalysis> SlopeAnalyses { get; set; }

        /// <summary>
        /// Volume comparison data (for comparing two surfaces)
        /// </summary>
        public VolumeComparison VolumeComparison { get; set; }

        /// <summary>
        /// Report generation timestamp
        /// </summary>
        public DateTime GeneratedAt { get; set; }

        public SurfaceReportData()
        {
            SlopeAnalyses = new List<SlopeAnalysis>();
            GeneratedAt = DateTime.Now;
        }
    }

    /// <summary>
    /// Represents slope analysis data
    /// </summary>
    public class SlopeAnalysis
    {
        /// <summary>
        /// Slope category (percentage or ratio)
        /// </summary>
        public string SlopeCategory { get; set; }

        /// <summary>
        /// Minimum slope value
        /// </summary>
        public double MinSlope { get; set; }

        /// <summary>
        /// Maximum slope value
        /// </summary>
        public double MaxSlope { get; set; }

        /// <summary>
        /// Area with this slope range
        /// </summary>
        public double AreaInRange { get; set; }

        /// <summary>
        /// Percentage of total surface area
        /// </summary>
        public double PercentageOfTotal { get; set; }

        /// <summary>
        /// Count of triangles in this slope range
        /// </summary>
        public int TriangleCount { get; set; }
    }

    /// <summary>
    /// Represents volume comparison between two surfaces
    /// </summary>
    public class VolumeComparison
    {
        /// <summary>
        /// Name of base/existing surface
        /// </summary>
        public string BaseSurfaceName { get; set; }

        /// <summary>
        /// Name of comparison/design surface
        /// </summary>
        public string ComparisonSurfaceName { get; set; }

        /// <summary>
        /// Cut volume (where comparison is lower than base)
        /// </summary>
        public double CutVolume { get; set; }

        /// <summary>
        /// Fill volume (where comparison is higher than base)
        /// </summary>
        public double FillVolume { get; set; }

        /// <summary>
        /// Net volume (fill - cut, positive is overall fill)
        /// </summary>
        public double NetVolume { get; set; }

        /// <summary>
        /// Area of comparison (square units)
        /// </summary>
        public double ComparisonArea { get; set; }

        /// <summary>
        /// Average cut depth
        /// </summary>
        public double AverageCutDepth { get; set; }

        /// <summary>
        /// Average fill depth
        /// </summary>
        public double AverageFillDepth { get; set; }
    }
}
