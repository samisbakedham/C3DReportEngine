// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;
using System.Collections.Generic;

namespace C3DReportEngine.Models
{
    /// <summary>
    /// Represents alignment geometry data for reporting purposes
    /// </summary>
    public class AlignmentReportData
    {
        /// <summary>
        /// Alignment name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Alignment description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Starting station
        /// </summary>
        public double StartStation { get; set; }

        /// <summary>
        /// Ending station
        /// </summary>
        public double EndStation { get; set; }

        /// <summary>
        /// Total alignment length
        /// </summary>
        public double TotalLength { get; set; }

        /// <summary>
        /// Number of curves in alignment
        /// </summary>
        public int CurveCount { get; set; }

        /// <summary>
        /// List of tangent elements
        /// </summary>
        public List<TangentData> Tangents { get; set; }

        /// <summary>
        /// List of horizontal curves
        /// </summary>
        public List<CurveData> HorizontalCurves { get; set; }

        /// <summary>
        /// Report generation timestamp
        /// </summary>
        public DateTime GeneratedAt { get; set; }

        public AlignmentReportData()
        {
            Tangents = new List<TangentData>();
            HorizontalCurves = new List<CurveData>();
            GeneratedAt = DateTime.Now;
        }
    }

    /// <summary>
    /// Represents a tangent element of an alignment
    /// </summary>
    public class TangentData
    {
        /// <summary>
        /// Station at beginning of tangent (XX+XX.XX format)
        /// </summary>
        public string StartStation { get; set; }

        /// <summary>
        /// Bearing direction (degrees)
        /// </summary>
        public double Bearing { get; set; }

        /// <summary>
        /// Tangent length
        /// </summary>
        public double Length { get; set; }

        /// <summary>
        /// Northing coordinate at start
        /// </summary>
        public double StartNorthing { get; set; }

        /// <summary>
        /// Easting coordinate at start
        /// </summary>
        public double StartEasting { get; set; }
    }

    /// <summary>
    /// Represents a horizontal curve element
    /// </summary>
    public class CurveData
    {
        /// <summary>
        /// Point of Curvature (POC) station
        /// </summary>
        public string PocStation { get; set; }

        /// <summary>
        /// Point of Tangency (POT) station
        /// </summary>
        public string PotStation { get; set; }

        /// <summary>
        /// Point of Reverse Curvature (PRC) station, if applicable
        /// </summary>
        public string PrcStation { get; set; }

        /// <summary>
        /// Curve radius
        /// </summary>
        public double Radius { get; set; }

        /// <summary>
        /// Curve arc length
        /// </summary>
        public double ArcLength { get; set; }

        /// <summary>
        /// Delta angle (degrees)
        /// </summary>
        public double DeltaAngle { get; set; }

        /// <summary>
        /// Tangent length
        /// </summary>
        public double TangentLength { get; set; }

        /// <summary>
        /// Chord length
        /// </summary>
        public double ChordLength { get; set; }

        /// <summary>
        /// External distance
        /// </summary>
        public double External { get; set; }

        /// <summary>
        /// Direction (Left or Right)
        /// </summary>
        public string Direction { get; set; }
    }
}
