// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;
using System.Collections.Generic;

namespace C3DReportEngine.Models
{
    /// <summary>
    /// Represents pipe network analysis data for reporting purposes
    /// </summary>
    public class PipeNetworkReportData
    {
        /// <summary>
        /// Pipe network name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Pipe network description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Total number of structures
        /// </summary>
        public int StructureCount { get; set; }

        /// <summary>
        /// Total number of pipes
        /// </summary>
        public int PipeCount { get; set; }

        /// <summary>
        /// Total length of all pipes
        /// </summary>
        public double TotalPipeLength { get; set; }

        /// <summary>
        /// List of structures in the network
        /// </summary>
        public List<StructureData> Structures { get; set; }

        /// <summary>
        /// List of pipes in the network
        /// </summary>
        public List<PipeData> Pipes { get; set; }

        /// <summary>
        /// Report generation timestamp
        /// </summary>
        public DateTime GeneratedAt { get; set; }

        public PipeNetworkReportData()
        {
            Structures = new List<StructureData>();
            Pipes = new List<PipeData>();
            GeneratedAt = DateTime.Now;
        }
    }

    /// <summary>
    /// Represents a pipe structure (manhole, catch basin, etc.)
    /// </summary>
    public class StructureData
    {
        /// <summary>
        /// Structure name/label
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Structure type (Manhole, Catch Basin, etc.)
        /// </summary>
        public string StructureType { get; set; }

        /// <summary>
        /// Rim elevation
        /// </summary>
        public double RimElevation { get; set; }

        /// <summary>
        /// Invert elevation (lowest point)
        /// </summary>
        public double InvertElevation { get; set; }

        /// <summary>
        /// Cover depth (rim - invert)
        /// </summary>
        public double CoverDepth { get; set; }

        /// <summary>
        /// Northing coordinate
        /// </summary>
        public double Northing { get; set; }

        /// <summary>
        /// Easting coordinate
        /// </summary>
        public double Easting { get; set; }

        /// <summary>
        /// Connected pipe connections
        /// </summary>
        public List<PipeConnectionData> Connections { get; set; }

        public StructureData()
        {
            Connections = new List<PipeConnectionData>();
        }
    }

    /// <summary>
    /// Represents a pipe segment
    /// </summary>
    public class PipeData
    {
        /// <summary>
        /// Pipe name/label
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Pipe shape (Circular, Rectangular, etc.)
        /// </summary>
        public string Shape { get; set; }

        /// <summary>
        /// Primary pipe diameter or width
        /// </summary>
        public double PrimaryDimension { get; set; }

        /// <summary>
        /// Secondary dimension (for non-circular pipes)
        /// </summary>
        public double SecondaryDimension { get; set; }

        /// <summary>
        /// Material type
        /// </summary>
        public string Material { get; set; }

        /// <summary>
        /// Upstream structure name
        /// </summary>
        public string UpstreamStructureName { get; set; }

        /// <summary>
        /// Downstream structure name
        /// </summary>
        public string DownstreamStructureName { get; set; }

        /// <summary>
        /// Invert elevation at upstream
        /// </summary>
        public double UpstreamInvertElevation { get; set; }

        /// <summary>
        /// Invert elevation at downstream
        /// </summary>
        public double DownstreamInvertElevation { get; set; }

        /// <summary>
        /// Pipe length
        /// </summary>
        public double Length { get; set; }

        /// <summary>
        /// Slope (percent)
        /// </summary>
        public double Slope { get; set; }

        /// <summary>
        /// Flow direction (computed)
        /// </summary>
        public string FlowDirection { get; set; }
    }

    /// <summary>
    /// Represents a connection between a pipe and structure
    /// </summary>
    public class PipeConnectionData
    {
        /// <summary>
        /// Connected pipe name
        /// </summary>
        public string PipeName { get; set; }

        /// <summary>
        /// Connection type (Inflow, Outflow)
        /// </summary>
        public string ConnectionType { get; set; }

        /// <summary>
        /// Invert elevation at connection point
        /// </summary>
        public double ConnectionInvertElevation { get; set; }
    }
}
