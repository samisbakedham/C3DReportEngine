// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;
using System.Collections.Generic;

namespace C3DReportEngine.Models
{
    /// <summary>
    /// Represents vertical profile data for reporting purposes
    /// </summary>
    public class ProfileReportData
    {
        /// <summary>
        /// Profile name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Profile description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Associated alignment name
        /// </summary>
        public string AlignmentName { get; set; }

        /// <summary>
        /// Starting station
        /// </summary>
        public double StartStation { get; set; }

        /// <summary>
        /// Ending station
        /// </summary>
        public double EndStation { get; set; }

        /// <summary>
        /// Elevation at start
        /// </summary>
        public double StartElevation { get; set; }

        /// <summary>
        /// Elevation at end
        /// </summary>
        public double EndElevation { get; set; }

        /// <summary>
        /// List of Profile View Intersection (PVI) entities
        /// </summary>
        public List<PviData> ProfileViewIntersections { get; set; }

        /// <summary>
        /// List of vertical curves
        /// </summary>
        public List<VerticalCurveData> VerticalCurves { get; set; }

        /// <summary>
        /// Report generation timestamp
        /// </summary>
        public DateTime GeneratedAt { get; set; }

        public ProfileReportData()
        {
            ProfileViewIntersections = new List<PviData>();
            VerticalCurves = new List<VerticalCurveData>();
            GeneratedAt = DateTime.Now;
        }
    }

    /// <summary>
    /// Represents a Profile View Intersection (PVI) point
    /// </summary>
    public class PviData
    {
        /// <summary>
        /// Station of PVI (XX+XX.XX format)
        /// </summary>
        public string Station { get; set; }

        /// <summary>
        /// Elevation at PVI
        /// </summary>
        public double Elevation { get; set; }

        /// <summary>
        /// Grade into PVI (percent)
        /// </summary>
        public double IncomingGrade { get; set; }

        /// <summary>
        /// Grade out of PVI (percent)
        /// </summary>
        public double OutgoingGrade { get; set; }
    }

    /// <summary>
    /// Represents a vertical curve element
    /// </summary>
    public class VerticalCurveData
    {
        /// <summary>
        /// Start of Vertical Curve (SVC) station
        /// </summary>
        public string SvcStation { get; set; }

        /// <summary>
        /// Low Point or High Point (LP/HP) station
        /// </summary>
        public string LpHpStation { get; set; }

        /// <summary>
        /// End of Vertical Curve (EVC) station
        /// </summary>
        public string EvcStation { get; set; }

        /// <summary>
        /// Elevation at start of curve
        /// </summary>
        public double StartElevation { get; set; }

        /// <summary>
        /// Elevation at low/high point
        /// </summary>
        public double LpHpElevation { get; set; }

        /// <summary>
        /// Elevation at end of curve
        /// </summary>
        public double EndElevation { get; set; }

        /// <summary>
        /// Incoming grade (percent)
        /// </summary>
        public double IncomingGrade { get; set; }

        /// <summary>
        /// Outgoing grade (percent)
        /// </summary>
        public double OutgoingGrade { get; set; }

        /// <summary>
        /// Curve length
        /// </summary>
        public double CurveLength { get; set; }

        /// <summary>
        /// K-value (length per percent grade change)
        /// </summary>
        public double KValue { get; set; }

        /// <summary>
        /// Curve type (Sag or Crest)
        /// </summary>
        public string CurveType { get; set; }
    }
}
