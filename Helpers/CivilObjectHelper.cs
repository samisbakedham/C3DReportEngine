// Copyright (c) 2026 Samuel Safahi. All Rights Reserved.
// Proprietary and confidential. See LICENSE file for details.

using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;

namespace C3DReportEngine.Helpers
{
    /// <summary>
    /// Utility class for safely extracting data from Civil 3D objects
    /// </summary>
    public static class CivilObjectHelper
    {
        /// <summary>
        /// Converts a numeric station value to formatted string (XX+XX.XX format)
        /// </summary>
        /// <param name="station">Station value in raw units</param>
        /// <param name="precision">Decimal places for minor station (default 2)</param>
        /// <returns>Formatted station string</returns>
        public static string FormatStation(double station, int precision = 2)
        {
            try
            {
                if (double.IsNaN(station) || double.IsInfinity(station))
                    return "N/A";

                // Station is typically in the format: 1000.00 = 10+00.00
                // Divide by 100 to get major station
                double majorStation = Math.Floor(station / 100.0);
                double minorStation = station - (majorStation * 100.0);

                // Handle negative stations
                if (station < 0)
                {
                    majorStation = Math.Floor(station / 100.0);
                    minorStation = station - (majorStation * 100.0);
                }

                string format = "{0:F0}+{1:F" + precision.ToString() + "}";
                return string.Format(format, majorStation, minorStation);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error formatting station {station}: {ex.Message}");
                return station.ToString("F2");
            }
        }

        /// <summary>
        /// Safely retrieves property value from a Civil 3D object with null checking
        /// </summary>
        /// <typeparam name="T">Expected return type</typeparam>
        /// <param name="obj">Object to get property from</param>
        /// <param name="propertyName">Name of the property</param>
        /// <param name="defaultValue">Default value if property fails to retrieve</param>
        /// <returns>Property value or default value</returns>
        public static T GetPropertySafe<T>(object obj, string propertyName, T defaultValue = default(T))
        {
            try
            {
                if (obj == null)
                    return defaultValue;

                var type = obj.GetType();
                var property = type.GetProperty(propertyName);

                if (property == null)
                    return defaultValue;

                var value = property.GetValue(obj, null);
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting property {propertyName}: {ex.Message}");
                return defaultValue;
            }
        }

        /// <summary>
        /// Converts degrees to bearing notation (N xx°xx'xx" E format)
        /// </summary>
        /// <param name="degrees">Angle in decimal degrees</param>
        /// <returns>Bearing string in DMS format</returns>
        public static string ConvertDegreesToBearing(double degrees)
        {
            try
            {
                // Normalize to 0-360
                while (degrees < 0) degrees += 360;
                while (degrees >= 360) degrees -= 360;

                int wholeDegrees = (int)Math.Floor(degrees);
                double remaining = (degrees - wholeDegrees) * 60;
                int minutes = (int)Math.Floor(remaining);
                double seconds = (remaining - minutes) * 60;

                return string.Format("{0:D3}°{1:D2}'{2:F2}\"", wholeDegrees, minutes, seconds);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error converting degrees: {ex.Message}");
                return degrees.ToString("F2");
            }
        }

        /// <summary>
        /// Converts grade decimal to percentage string
        /// </summary>
        /// <param name="gradeDecimal">Grade as decimal (0.05 = 5%)</param>
        /// <param name="precision">Decimal places to display</param>
        /// <returns>Grade percentage string</returns>
        public static string FormatGrade(double gradeDecimal, int precision = 3)
        {
            try
            {
                double gradePercent = gradeDecimal * 100.0;
                return gradePercent.ToString("F" + precision.ToString()) + "%";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error formatting grade: {ex.Message}");
                return gradeDecimal.ToString("F3");
            }
        }

        /// <summary>
        /// Gets all alignments in the active document
        /// </summary>
        /// <returns>List of alignment ObjectIds</returns>
        public static List<ObjectId> GetAllAlignments()
        {
            var alignments = new List<ObjectId>();
            try
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                    return alignments;

                using (var txn = doc.TransactionManager.StartTransaction())
                {
                    var civdoc = CivilDocument.GetCivilDocument(doc.Database);
                    if (civdoc?.AlignmentIds != null)
                    {
                        foreach (var alignId in civdoc.AlignmentIds)
                        {
                            if (!alignId.IsNull)
                                alignments.Add(alignId);
                        }
                    }
                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting alignments: {ex.Message}");
            }
            return alignments;
        }

        /// <summary>
        /// Gets all TIN surfaces in the active document
        /// </summary>
        /// <returns>List of TinSurface ObjectIds</returns>
        public static List<ObjectId> GetAllSurfaces()
        {
            var surfaces = new List<ObjectId>();
            try
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                    return surfaces;

                using (var txn = doc.TransactionManager.StartTransaction())
                {
                    var civdoc = CivilDocument.GetCivilDocument(doc.Database);
                    if (civdoc?.SurfaceIds != null)
                    {
                        foreach (var surfId in civdoc.SurfaceIds)
                        {
                            if (!surfId.IsNull)
                                surfaces.Add(surfId);
                        }
                    }
                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting surfaces: {ex.Message}");
            }
            return surfaces;
        }

        /// <summary>
        /// Gets all pipe networks in the active document
        /// </summary>
        /// <returns>List of PipeNetwork ObjectIds</returns>
        public static List<ObjectId> GetAllPipeNetworks()
        {
            var networks = new List<ObjectId>();
            try
            {
                var doc = Application.DocumentManager.MdiActiveDocument;
                if (doc == null)
                    return networks;

                using (var txn = doc.TransactionManager.StartTransaction())
                {
                    var civdoc = CivilDocument.GetCivilDocument(doc.Database);
                    if (civdoc?.PipeNetworkIds != null)
                    {
                        foreach (var pipeNetworkId in civdoc.PipeNetworkIds)
                        {
                            if (!pipeNetworkId.IsNull)
                                networks.Add(pipeNetworkId);
                        }
                    }
                    txn.Commit();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting pipe networks: {ex.Message}");
            }
            return networks;
        }

        /// <summary>
        /// Safely opens a Civil 3D object for reading
        /// </summary>
        /// <typeparam name="T">Type of object to open</typeparam>
        /// <param name="id">ObjectId to open</param>
        /// <returns>Opened object or null if failed</returns>
        public static T OpenObject<T>(ObjectId id) where T : DBObject
        {
            try
            {
                if (id.IsNull)
                    return null;

                return (T)id.GetObject(OpenMode.ForRead);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error opening object {id}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Computes distance between two 3D points
        /// </summary>
        /// <param name="pt1">First point</param>
        /// <param name="pt2">Second point</param>
        /// <returns>Distance in model units</returns>
        public static double ComputeDistance(Point3d pt1, Point3d pt2)
        {
            try
            {
                return pt1.DistanceTo(pt2);
            }
            catch
            {
                return 0.0;
            }
        }

        /// <summary>
        /// Validates if alignment has valid geometry
        /// </summary>
        /// <param name="alignment">Alignment to validate</param>
        /// <returns>True if alignment has valid geometry</returns>
        public static bool IsValidAlignment(Alignment alignment)
        {
            try
            {
                if (alignment == null)
                    return false;

                return alignment.Length > 0 &&
                       alignment.StartingStation > 0 &&
                       alignment.EndingStation > alignment.StartingStation;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Validates if surface has valid triangles
        /// </summary>
        /// <param name="surface">Surface to validate</param>
        /// <returns>True if surface has valid triangles</returns>
        public static bool IsValidSurface(TinSurface surface)
        {
            try
            {
                if (surface == null)
                    return false;

                return surface.TriangleCount > 0 && surface.PointCount > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
