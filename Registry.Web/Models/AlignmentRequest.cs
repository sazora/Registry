using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Registry.Web.Models;

/// <summary>
/// Request model for aligning CAD/vector files to WGS84
/// </summary>
public class AlignmentRequest
{
    /// <summary>
    /// The transformed GeoJSON geometry (already in WGS84)
    /// </summary>
    [JsonPropertyName("geometry")]
    public GeoJsonObject Geometry { get; set; }

    /// <summary>
    /// Original file path being aligned
    /// </summary>
    [JsonPropertyName("originalPath")]
    public string OriginalPath { get; set; }

    /// <summary>
    /// Source coordinate system EPSG code (e.g., "EPSG:6543")
    /// </summary>
    [JsonPropertyName("sourceCrs")]
    public string SourceCrs { get; set; }

    /// <summary>
    /// Control points used for manual alignment (if any)
    /// </summary>
    [JsonPropertyName("controlPoints")]
    public List<ControlPoint> ControlPoints { get; set; }
}

/// <summary>
/// A control point for manual alignment
/// </summary>
public class ControlPoint
{
    /// <summary>
    /// Source coordinates in original CRS [x, y]
    /// </summary>
    [JsonPropertyName("source")]
    public double[] Source { get; set; }

    /// <summary>
    /// Target coordinates in WGS84 [lon, lat]
    /// </summary>
    [JsonPropertyName("target")]
    public double[] Target { get; set; }
}

/// <summary>
/// Response after alignment is saved
/// </summary>
public class AlignmentResponse
{
    /// <summary>
    /// Path to the aligned file
    /// </summary>
    [JsonPropertyName("alignedPath")]
    public string AlignedPath { get; set; }

    /// <summary>
    /// Whether the alignment was successful
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    /// <summary>
    /// Error message if alignment failed
    /// </summary>
    [JsonPropertyName("error")]
    public string Error { get; set; }

    /// <summary>
    /// URL to the aligned vector file
    /// </summary>
    [JsonPropertyName("vectorUrl")]
    public string VectorUrl { get; set; }
}

/// <summary>
/// Simple GeoJSON object representation
/// </summary>
public class GeoJsonObject
{
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("features")]
    public List<GeoJsonFeature> Features { get; set; }

    [JsonPropertyName("crs")]
    public GeoJsonCrs Crs { get; set; }
}

public class GeoJsonFeature
{
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("geometry")]
    public GeoJsonGeometry Geometry { get; set; }

    [JsonPropertyName("properties")]
    public Dictionary<string, object> Properties { get; set; }
}

public class GeoJsonGeometry
{
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("coordinates")]
    public object Coordinates { get; set; }
}

public class GeoJsonCrs
{
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("properties")]
    public Dictionary<string, string> Properties { get; set; }
}
